using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Veilward.Content.Projectiles;

namespace Veilward.Content.NPCs.Bosses
{
	public class BossSpectacleGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		// --- Explicit tuning parameters (9AD: documented for future balancing) ---
		public const int SignatureWindupTicks = 66;             // 1.1s readable telegraph before every signature move
		public const int SignatureRecoveryTicks = 45;           // 0.75s recovery before the next normal pattern
		public const float TransitionClearRadius = 1700f;       // hostile projectiles cleared on 60%/30% phase change
		public const int HostileProjectileSoftCap = 60;         // max nearby hostile projectiles before replacing adds
		public const float HostileProjectileCapRadius = 1500f;
		public const float CompressedBoltSpeed = 3.0f;
		public const float CompressedBoltDamageMultiplier = 1.5f;
		public const float CompressedBoltScale = 1.65f;
		public const int CompressedBoltHitbox = 26;
		public const float FinaleAttackIntervalMultiplier = 0.80f;   // -20% attack interval below 30% HP
		public const float FinaleSignatureCooldownMultiplier = 0.82f; // -18% signature cooldown below 30% HP
		public const int FinaleEdgeSignalTicks = 90;
		public const int PatternTelegraphTicks = 30;
		public const float PhaseVisualScaleBonus = 0.06f;
		public const float SignatureMaxLifeDamageFraction = 0.40f;

		// Learnable fixed cycles (9AE/9AF): each boss has its own deterministic pattern rotation,
		// inspired by vanilla fixed attack loops (Empress of Light) so players can memorise what comes next.
		// Pattern ids: 0 = spiral ring, 1 = homing fan, 2 = snake wave, 3 = thread mines.
		private static readonly byte[][] BossPatternCycles =
		{
			new byte[] { 0, 1, 0, 2 }, // 1 P1 Mothlight Matron
			new byte[] { 1, 0, 3, 0 }, // 2 P2 Needlefang
			new byte[] { 0, 2, 0, 1 }, // 3 P3 Loomwarden
			new byte[] { 1, 3, 0, 1 }, // 4 P4 Unraveling Hand
			new byte[] { 2, 1, 0, 3 }, // 5 H1 Spindle Wraith
			new byte[] { 0, 1, 3, 2 }, // 6 H2 Spoolwyrm
			new byte[] { 1, 2, 0, 3 }, // 7 H3 Frayed Choir
			new byte[] { 3, 0, 1, 2 }, // 8 H4 Stitchwork Colossus
			new byte[] { 2, 0, 1, 3 }, // 9 H5 Unraveling Herald
			new byte[] { 0, 1, 2, 3 }, // 10 PM1 Loomguard Ascendant
			new byte[] { 1, 0, 2, 3 }, // 11 PM2 Mothqueen Ascendant
			new byte[] { 2, 3, 0, 1 }, // 12 PM3 Spindle of Stars
			new byte[] { 3, 1, 0, 2 }, // 13 PM4 Frayed Oracle
			new byte[] { 0, 2, 3, 1 }, // 14 PM5 Echo of the Unraveler
			new byte[] { 1, 3, 2, 0 }, // 15 PM6 Unwoven King
			new byte[] { 3, 2, 1, 0 }  // 16 PM7 The Unraveler (space pressure, not faster attacks)
		};

		public int BossSlot;
		public float BaseScale = 1f;
		public int LastPhase;
		public int PatternTimer;
		public int PatternIndex;
		public int AuraTimer;
		public int SignatureState;
		public int SignatureTimer;
		public int TransitionTimer;
		public bool TransitionInvulnerable;

		private int _transitionAuraCounter;
		private int _lastVisualSignatureState;
		private int _finaleEdgeTimer;
		private int _lastTelegraphIndex = -1;

		public override GlobalNPC Clone(NPC from, NPC to)
		{
			return new BossSpectacleGlobalNPC
			{
				BossSlot = BossSlot,
				BaseScale = BaseScale,
				LastPhase = LastPhase,
				PatternTimer = PatternTimer,
				PatternIndex = PatternIndex,
				AuraTimer = AuraTimer,
				SignatureState = SignatureState,
				SignatureTimer = SignatureTimer,
				TransitionTimer = TransitionTimer,
				TransitionInvulnerable = TransitionInvulnerable,
				_finaleEdgeTimer = _finaleEdgeTimer
			};
		}

		public override void OnSpawn(NPC npc, IEntitySource source)
		{
			BossSlot = GetBossSlot(npc.type);
			if (BossSlot <= 0)
			{
				return;
			}

			// Visual scale and hitbox are deliberately separated:
			//   visual size = original NPC size * BaseScale * (1 + phase * 0.06)
			//   hitbox      = original NPC size * BaseScale * GetHitboxRatio(slot)
			// So the core hitbox is a hand-tuned 70%-80% of the visual body at spawn and
			// never changes when later phases only grow npc.scale.
			BaseScale = GetBaseVisualScale(BossSlot);
			npc.scale = BaseScale;

			float hitboxScale = BaseScale * GetHitboxRatio(BossSlot);
			int newWidth = (int)Math.Round(npc.width * hitboxScale);
			int newHeight = (int)Math.Round(npc.height * hitboxScale);
			npc.position.X -= (newWidth - npc.width) * 0.5f;
			npc.position.Y -= (newHeight - npc.height) * 0.5f;
			npc.width = Math.Max(12, newWidth);
			npc.height = Math.Max(12, newHeight);

			LastPhase = 0;
			PatternIndex = 0;
			PatternTimer = 170 + (BossSlot * 23) % 90;
			SignatureState = 0;
			SignatureTimer = HasSignature(BossSlot) ? 300 + (BossSlot * 17) % 120 : 0;
			TransitionTimer = 0;
			TransitionInvulnerable = false;
			_finaleEdgeTimer = 0;
		}

		public static float GetBaseVisualScale(int slot)
		{
			return 1.2f + (slot - 1) * 0.018f;
		}

		/// <summary>
		/// Core hitbox ratio relative to the visual body at spawn (all values 0.70-0.80).
		/// P1 / P3 / PM1 / PM7 are hand-tuned anchors; the rest keep the visual 20%-30% larger than the hitbox.
		/// </summary>
		public static float GetHitboxRatio(int slot)
		{
			return slot switch
			{
				1 => 0.80f,  // P1 hand-tuned core hitbox (-20% vs visual)
				2 => 0.74f,
				3 => 0.79f,  // P3 hand-tuned core hitbox (-21% vs visual)
				4 => 0.73f,
				5 => 0.74f,
				6 => 0.73f,
				7 => 0.75f,
				8 => 0.74f,
				9 => 0.74f,
				10 => 0.75f, // PM1 hand-tuned core hitbox (-25% vs visual)
				11 => 0.70f,
				12 => 0.72f,
				13 => 0.73f,
				14 => 0.70f,
				15 => 0.70f,
				16 => 0.72f, // PM7 hand-tuned core hitbox (-28% vs visual)
				_ => 0.75f
			};
		}

		public static float GetHitboxScale(int slot)
		{
			// Legacy helper: absolute hitbox factor relative to the original unscaled NPC size.
			return GetBaseVisualScale(slot) * GetHitboxRatio(slot);
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			if (BossSlot <= 0)
			{
				return;
			}
			binaryWriter.Write((byte)BossSlot);
			binaryWriter.Write((byte)Math.Clamp(SignatureState, 0, 2));
			binaryWriter.Write((ushort)Math.Clamp(SignatureTimer, 0, ushort.MaxValue));
			binaryWriter.Write((byte)(TransitionInvulnerable ? 1 : 0));
			binaryWriter.Write((ushort)Math.Clamp(TransitionTimer, 0, ushort.MaxValue));
			binaryWriter.Write((byte)Math.Clamp(LastPhase, 0, 2));
			binaryWriter.Write((ushort)Math.Clamp(PatternTimer, 0, ushort.MaxValue));
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
		{
			int slot = binaryReader.ReadByte();
			if (slot <= 0)
			{
				return;
			}
			BossSlot = slot;
			if (BaseScale <= 1f)
			{
				BaseScale = 1.2f + (BossSlot - 1) * 0.018f;
			}
			SignatureState = binaryReader.ReadByte();
			SignatureTimer = binaryReader.ReadUInt16();
			TransitionInvulnerable = binaryReader.ReadByte() != 0;
			TransitionTimer = binaryReader.ReadUInt16();
			LastPhase = binaryReader.ReadByte();
			PatternTimer = binaryReader.ReadUInt16();
		}

		public override bool PreAI(NPC npc)
		{
			if (BossSlot <= 0)
			{
				return true;
			}

			if (TransitionTimer > 0)
			{
				TransitionTimer--;
				npc.velocity *= 0.72f;
				// Keep the invulnerability state visible on every side during the pause.
				npc.dontTakeDamage = TransitionInvulnerable;

				if (Main.netMode != NetmodeID.Server)
				{
					_transitionAuraCounter++;
					if (_transitionAuraCounter % 3 == 0)
					{
						int dustType = VeilBossPalette.GetDust(BossSlot);
						float radius = Math.Max(npc.width, npc.height) * 0.62f;
						for (int i = 0; i < 3; i++)
						{
							float angle = Main.rand.NextFloat(MathHelper.TwoPi);
							Vector2 offset = angle.ToRotationVector2() * Main.rand.NextFloat(radius * 0.55f, radius);
							Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.2f, 100, default, 1.3f);
							dust.noGravity = true;
						}
					}
				}

				if (TransitionTimer <= 0)
				{
					if (TransitionInvulnerable)
					{
						TransitionInvulnerable = false;
						npc.dontTakeDamage = false;
					}
					npc.netUpdate = true;
					// Phase 1 and phase 2 start with a short breather then immediately open
					// with the new attack pool; the final phase shortens that opening delay too.
					PatternTimer = LastPhase >= 2 ? (int)Math.Round(95f * GetFinaleAttackIntervalMultiplier(BossSlot)) : 95;
					if (Main.netMode != NetmodeID.MultiplayerClient)
					{
						FirePhaseOpening(npc, LastPhase);
					}
				}

				return false;
			}

			return true;
		}

		public override void PostAI(NPC npc)
		{
			if (BossSlot <= 0 || !npc.active)
			{
				return;
			}

			int phase = npc.life <= npc.lifeMax * 0.3f ? 2 : npc.life <= npc.lifeMax * 0.6f ? 1 : 0;
			// Only the visual scale grows with phases; npc.width/height (the core hitbox) stay fixed.
			float phaseScale = BaseScale + phase * PhaseVisualScaleBonus;
			npc.scale = phaseScale + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3.2f + BossSlot) * 0.015f;

			if (phase != LastPhase)
			{
				LastPhase = phase;
				OnPhaseChanged(npc, phase);
				return;
			}

			if (TransitionTimer > 0)
			{
				return;
			}

			if (Main.netMode != NetmodeID.Server)
			{
				UpdateFinaleEdgeSignal(npc, phase);
				AuraTimer++;
				int interval = phase == 2 ? 4 : phase == 1 ? 6 : 9;
				if (AuraTimer >= interval)
				{
					AuraTimer = 0;
					float radius = Math.Max(npc.width, npc.height) * 0.52f;
					Vector2 offset = Main.rand.NextVector2Unit() * Main.rand.NextFloat(radius * 0.55f, radius);
					Dust dust = Dust.NewDustPerfect(npc.Center + offset, VeilBossPalette.GetDust(BossSlot), offset.SafeNormalize(Vector2.Zero) * -0.9f, 120, default, phase == 2 ? 1.35f : 1.05f);
					dust.noGravity = true;
				}
				DrawSignatureTelegraph(npc);
				DrawPatternTelegraph(npc, phase);
			}

			bool hasSignature = HasSignature(BossSlot);
			bool hasFinaleSignature = !hasSignature && phase == 2 && HasFinaleSignature(BossSlot);
			bool anySignature = hasSignature || hasFinaleSignature;
			if (anySignature)
			{
				SignatureTimer--;
				if (SignatureTimer <= 0)
				{
					if (SignatureState == 0)
					{
						// Readable wind-up first (>= 0.5s) with sound + shrinking ring telegraph.
						SignatureState = 1;
						SignatureTimer = SignatureWindupTicks;
						if (Main.netMode != NetmodeID.MultiplayerClient)
						{
							npc.netUpdate = true;
						}
					}
					else if (SignatureState == 1)
					{
						if (Main.netMode != NetmodeID.MultiplayerClient)
						{
							ExecuteSignature(npc, phase);
						}
						SignatureState = 2;
						SignatureTimer = SignatureRecoveryTicks;
						if (Main.netMode != NetmodeID.MultiplayerClient)
						{
							npc.netUpdate = true;
						}
					}
					else
					{
						// Long cooldown after each recovery, so the same boss never chains a signature twice.
						SignatureState = 0;
						SignatureTimer = SignatureCooldown(BossSlot, phase);
						if (Main.netMode != NetmodeID.MultiplayerClient)
						{
							npc.netUpdate = true;
						}
					}
				}
			}

			if (Main.netMode == NetmodeID.MultiplayerClient || (anySignature && SignatureState != 0))
			{
				return;
			}

			PatternTimer--;
			if (PatternTimer <= 0)
			{
				FirePattern(npc, phase);
				PatternIndex++;
				// Normal attack cadence: 205 / 162 / 162*0.80 (=129) ticks -> final phase is 20% tighter,
				// except PM7 whose final pressure comes from the shrinking Tapestry field instead.
				int baseDelay = phase == 0 ? 205 : phase == 1 ? 162 : (int)Math.Round(162f * GetFinaleAttackIntervalMultiplier(BossSlot));
				PatternTimer = Math.Max(90, baseDelay - BossSlot * 2);
			}
		}

		private void OnPhaseChanged(NPC npc, int phase)
		{
			// All 16 main bosses use the same 60% / 30% transition pause; phase 2 (finale) is slightly longer.
			TransitionTimer = phase >= 2 ? 92 : 78;
			TransitionInvulnerable = true;
			npc.dontTakeDamage = true;
			npc.velocity *= 0.35f;
			PatternTimer = 80;
			// Switch the generic supplemental pattern pool when the transition ends.
			PatternIndex = phase == 1 ? 1 : 0;
			SignatureState = 0;
			SignatureTimer = 0;
			npc.netUpdate = true;

			if (Main.netMode != NetmodeID.Server)
			{
				float radius = Math.Max(npc.width, npc.height) * (phase >= 2 ? 0.78f : 0.65f);
				int dustType = VeilBossPalette.GetDust(BossSlot);
				int dustCount = phase >= 2 ? 60 : 40;
				for (int i = 0; i < dustCount; i++)
				{
					float angle = MathHelper.TwoPi * i / dustCount;
					Vector2 offset = angle.ToRotationVector2() * radius;
					Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * (phase >= 2 ? -2.2f : -1.8f), 100, default, 1.45f);
					dust.noGravity = true;
				}
				SoundEngine.PlaySound(SoundID.Roar, npc.Center);
				if (phase >= 2)
				{
					// Finale signal: extra row of warning sound + screen-edge pulse + camera punch.
					SoundEngine.PlaySound(SoundID.Item14, npc.Center);
					_finaleEdgeTimer = FinaleEdgeSignalTicks;
				}
				Main.instance.CameraModifiers.Add(new PunchCameraModifier(npc.Center, new Vector2(0f, 1f), phase >= 2 ? 12f : 7f, 5.5f, 48, 2400f, "VeilwardPhase"));
			}

			if (Main.netMode != NetmodeID.MultiplayerClient)
			{
				ClearHostileProjectiles(npc.Center, TransitionClearRadius);
			}
		}

		private void UpdateFinaleEdgeSignal(NPC npc, int phase)
		{
			if (_finaleEdgeTimer <= 0)
			{
				return;
			}
			_finaleEdgeTimer--;
			if (phase < 2 || _finaleEdgeTimer % 3 != 0)
			{
				return;
			}
			Vector2 screenTopLeft = Main.screenPosition;
			float width = Main.screenWidth;
			float height = Main.screenHeight;
			int dustType = VeilBossPalette.GetDust(BossSlot);
			for (int i = 0; i < 2; i++)
			{
				Vector2 position;
				switch (Main.rand.Next(4))
				{
					case 0:
						position = screenTopLeft + new Vector2(Main.rand.NextFloat(width), 18f);
						break;
					case 1:
						position = screenTopLeft + new Vector2(Main.rand.NextFloat(width), height - 18f);
						break;
					case 2:
						position = screenTopLeft + new Vector2(18f, Main.rand.NextFloat(height));
						break;
					default:
						position = screenTopLeft + new Vector2(width - 18f, Main.rand.NextFloat(height));
						break;
				}
				Vector2 inward = (npc.Center - position).SafeNormalize(Vector2.UnitX) * 1.4f;
				Dust dust = Dust.NewDustPerfect(position, dustType, inward, 120, default, 1.25f);
				dust.noGravity = true;
			}
		}

		private static void ClearHostileProjectiles(Vector2 center, float radius)
		{
			float radiusSquared = radius * radius;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (projectile == null || !projectile.active || !projectile.hostile || projectile.friendly)
				{
					continue;
				}
				if (Vector2.DistanceSquared(projectile.Center, center) <= radiusSquared)
				{
					projectile.Kill();
				}
			}
		}

		private void FirePhaseOpening(NPC npc, int phase)
		{
			if (HasSignature(BossSlot) || (phase >= 2 && HasFinaleSignature(BossSlot)))
			{
				// Guaranteed signature opener on every phase change, including the final 30% phase.
				// Enter the same 1.1s wind-up state as normal casts so every signature is telegraphed
				// with a shrinking dust ring and sound before it fires.
				SignatureState = 1;
				SignatureTimer = SignatureWindupTicks;
				npc.netUpdate = true;
				return;
			}

			int damage = GetBossDamage(BossSlot);
			int count = 8 + phase * 2 + (BossSlot % 2);
			int type = ModContent.ProjectileType<VeilSpiralBolt>();
			int slotArg = VeilBossPalette.EncodeSlot(BossSlot, phase == 2);
			float offset = Main.rand.NextFloat(MathHelper.TwoPi);
			float speed = 2.8f + phase * 0.35f;
			for (int i = 0; i < count; i++)
			{
				float angle = offset + MathHelper.TwoPi * i / count;
				SpawnHostile(npc, type, npc.Center, angle.ToRotationVector2() * speed, damage, (i % 2 == 0 ? 1f : -1f) * 0.032f, 0f, slotArg);
			}
		}

		private void FirePattern(NPC npc, int phase)
		{
			Player target = FindNearestPlayer(npc);
			if (target == null)
			{
				return;
			}

			int damage = GetBossDamage(BossSlot);
			int slotArg = VeilBossPalette.EncodeSlot(BossSlot, phase == 2);
			if (CountHostileProjectiles(target.Center, HostileProjectileCapRadius) >= HostileProjectileSoftCap)
			{
				// Cap: stop adding a full pattern and release one readable high-contrast compressed bolt instead.
				FireCompressedBolt(npc, target, damage, slotArg);
				return;
			}

			int pattern = GetPatternForPhase(BossSlot, phase, PatternIndex);
			switch (pattern)
			{
				case 0:
					FireSpiralRing(npc, phase, damage, slotArg);
					break;
				case 1:
					FireHomingFan(npc, target, phase, damage, slotArg);
					break;
				case 2:
					FireSnakeWave(npc, target, phase, damage, slotArg);
					break;
				default:
					FireThreadMines(npc, target, phase, damage, slotArg);
					break;
			}
		}

		private static int CountHostileProjectiles(Vector2 center, float radius)
		{
			int count = 0;
			float radiusSquared = radius * radius;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (projectile != null && projectile.active && projectile.hostile && !projectile.friendly &&
					Vector2.DistanceSquared(projectile.Center, center) <= radiusSquared)
				{
					count++;
				}
			}
			return count;
		}

		private static void FireCompressedBolt(NPC npc, Player target, int damage, int slotArg)
		{
			int type = ModContent.ProjectileType<VeilHomingMote>();
			Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
			int boltDamage = Math.Max(1, (int)Math.Round(damage * CompressedBoltDamageMultiplier));
			int index = SpawnHostile(npc, type, npc.Center, direction * CompressedBoltSpeed, boltDamage, 0f, 0f, slotArg);
			if (index >= 0 && index < Main.maxProjectiles)
			{
				Main.projectile[index].scale = CompressedBoltScale;
				Main.projectile[index].width = CompressedBoltHitbox;
				Main.projectile[index].height = CompressedBoltHitbox;
			}
		}

		private static void FireSpiralRing(NPC npc, int phase, int damage, int slotArg)
		{
			int count = 8 + phase * 3 + (BossSlotFromArg(slotArg) % 2);
			int type = ModContent.ProjectileType<VeilSpiralBolt>();
			// Deterministic orientation from the pattern step so repeated cycles feel learnable.
			float offset = PatternStep(npc) * 0.47f + phase * 0.61f + BossSlotFromArg(slotArg) * 0.19f;
			float speed = 3.1f + phase * 0.45f;
			float spin = 0.028f + phase * 0.005f;
			for (int i = 0; i < count; i++)
			{
				float angle = offset + MathHelper.TwoPi * i / count;
				SpawnHostile(npc, type, npc.Center, angle.ToRotationVector2() * speed, damage, (i % 2 == 0 ? 1f : -1f) * spin, 0f, slotArg);
			}
		}

		private static void FireHomingFan(NPC npc, Player target, int phase, int damage, int slotArg)
		{
			int count = 2 + phase;
			int type = ModContent.ProjectileType<VeilHomingMote>();
			Vector2 baseDirection = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = baseDirection.ToRotation();
			for (int i = 0; i < count; i++)
			{
				float offset = (i - (count - 1) * 0.5f) * 0.38f;
				Vector2 velocity = (baseAngle + offset).ToRotationVector2() * (2.3f + phase * 0.15f);
				SpawnHostile(npc, type, npc.Center, velocity, damage, 0f, 0f, slotArg);
			}
		}

		private static void FireSnakeWave(NPC npc, Player target, int phase, int damage, int slotArg)
		{
			int count = 5 + phase * 2 + (BossSlotFromArg(slotArg) % 2);
			int type = ModContent.ProjectileType<VeilSnakeBolt>();
			Vector2 baseDirection = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = baseDirection.ToRotation();
			float spread = 1.35f + phase * 0.2f;
			for (int i = 0; i < count; i++)
			{
				float t = count <= 1 ? 0.5f : (float)i / (count - 1);
				float angle = baseAngle + MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, t);
				Vector2 velocity = angle.ToRotationVector2() * (3.8f + phase * 0.35f);
				SpawnHostile(npc, type, npc.Center, velocity, damage, 0f, 0f, slotArg);
			}
		}

		private static void FireThreadMines(NPC npc, Player target, int phase, int damage, int slotArg)
		{
			int mineCount = 1 + phase;
			int mineType = ModContent.ProjectileType<VeilThreadMine>();
			int ringType = ModContent.ProjectileType<VeilSpiralBolt>();
			float baseAngle = PatternStep(npc) * 0.61f + phase * 0.37f + BossSlotFromArg(slotArg) * 0.23f;
			for (int i = 0; i < mineCount; i++)
			{
				float angle = baseAngle + MathHelper.TwoPi * i / mineCount;
				Vector2 position = target.Center + angle.ToRotationVector2() * (170f + i * 30f);
				SpawnHostile(npc, mineType, position, Vector2.Zero, damage, 0f, 6 + phase * 2, slotArg);
			}

			for (int i = 0; i < 4; i++)
			{
				float angle = baseAngle + MathHelper.PiOver4 + MathHelper.TwoPi * i / 4f;
				SpawnHostile(npc, ringType, npc.Center, angle.ToRotationVector2() * 3.4f, damage, (i % 2 == 0 ? 1f : -1f) * 0.032f, 0f, slotArg);
			}
		}

		private static int BossSlotFromArg(int slotArg)
		{
			return VeilBossPalette.DecodeSlot(slotArg);
		}

		private void DrawSignatureTelegraph(NPC npc)
		{
			if (!HasSignature(BossSlot) && !HasFinaleSignature(BossSlot))
			{
				_lastVisualSignatureState = 0;
				return;
			}

			if (SignatureState == 1)
			{
				if (_lastVisualSignatureState != 1)
				{
					SoundEngine.PlaySound(SoundID.Item8, npc.Center);
				}
				Player target = FindNearestPlayer(npc);
				float progress = 1f - Math.Clamp(SignatureTimer / (float)SignatureWindupTicks, 0f, 1f);
				if (target != null && AuraTimer % 2 == 0)
				{
					int dustType = VeilBossPalette.GetDust(BossSlot);
					float radius = MathHelper.Lerp(230f, 95f, progress);
					for (int i = 0; i < 6; i++)
					{
						float angle = MathHelper.TwoPi * i / 6f + Main.GlobalTimeWrappedHourly * 2f;
						Vector2 offset = angle.ToRotationVector2() * radius;
						Dust dust = Dust.NewDustPerfect(target.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.5f, 100, default, 1.15f);
						dust.noGravity = true;
					}
				}
			}
			else if (SignatureState == 2 && _lastVisualSignatureState == 1)
			{
				SoundEngine.PlaySound(SoundID.Item14, npc.Center);
			}
			_lastVisualSignatureState = SignatureState;
		}

		private void ExecuteSignature(NPC npc, int phase)
		{
			Player target = FindNearestPlayer(npc);
			if (target == null)
			{
				return;
			}
			// Signature moves are meant to wound and push, never one-shot: cap at 40% of the target's max life.
			int damage = Math.Max(1, GetBossDamage(BossSlot) * 3 / 4);
			int maxLifeDamage = Math.Max(1, (int)Math.Round(target.statLifeMax2 * SignatureMaxLifeDamageFraction));
			damage = Math.Min(damage, maxLifeDamage);
			// Encode finale phase so any supplemental generic projectile spawned inside a signature deepens its colour.
			int slot = VeilBossPalette.EncodeSlot(BossSlot, phase == 2);
			switch (BossSlot)
			{
				case 1:
					FireMothfallStorm(npc, target, damage, slot);
					break;
				case 3:
					FireWarpLock(npc, target, damage, slot);
					break;
				case 9:
					FireTidalSunder(npc, target, damage, slot);
					break;
				case 10:
					FireAscendantVerdict(npc, target, damage, slot);
					break;
				case 13:
					FireMirrorCorridor(npc, target, damage, slot);
					break;
				case 16:
					FireTapestryClosing(npc, target, damage, slot);
					break;
				default:
					ExecuteFinaleSignature(npc, target, damage, slot);
					break;
			}
		}

		// 9AE/9AF finale signatures for the remaining 10 bosses: each has a unique geometry and safe lane,
		// while reusing the shared supplemental projectile types and that boss's palette.
		private static void ExecuteFinaleSignature(NPC npc, Player target, int damage, int slotArg)
		{
			int snapshot = npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot;
			int slot = snapshot;
			switch (slot)
			{
				case 2: // Needlefang — Needle Cross: horizontal snake rows with a wide central lane + slow homing motes.
				{
					int snake = ModContent.ProjectileType<VeilSnakeBolt>();
					int mote = ModContent.ProjectileType<VeilHomingMote>();
					foreach (float yOffset in new float[] { -210f, -95f, 95f, 210f })
					{
						SpawnHostile(npc, snake, target.Center + new Vector2(-430f, yOffset), new Vector2(4.4f, 0f), damage, 0f, 0f, slotArg);
						SpawnHostile(npc, snake, target.Center + new Vector2(430f, yOffset), new Vector2(-4.4f, 0f), damage, 0f, 0f, slotArg);
					}
					foreach (float angle in new float[] { -0.5f, 0.5f })
					{
						Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX).RotatedBy(angle);
						SpawnHostile(npc, mote, npc.Center, direction * 2.5f, damage, 0f, 0f, slotArg);
					}
					break;
				}
				case 4: // Unraveling Hand — Thread Mine Cage: cardinal mines around the player + diagonal pressure.
				{
					int mine = ModContent.ProjectileType<VeilThreadMine>();
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					for (int i = 0; i < 4; i++)
					{
						Vector2 offset = (MathHelper.PiOver4 + MathHelper.TwoPi * i / 4f).ToRotationVector2() * 185f;
						SpawnHostile(npc, mine, target.Center + offset, Vector2.Zero, damage, 0f, 5f, slotArg);
					}
					Vector2 aim = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
					foreach (float angle in new float[] { -0.85f, -0.3f, 0.3f, 0.85f })
					{
						SpawnHostile(npc, spiral, npc.Center, aim.RotatedBy(angle) * 3.3f, damage, (angle < 0 ? 1f : -1f) * 0.03f, 0f, slotArg);
					}
					break;
				}
				case 5: // Spindle Wraith — Phantom Pincer: vertical columns leave a central safe corridor.
				{
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					int mote = ModContent.ProjectileType<VeilHomingMote>();
					foreach (float xOffset in new float[] { -220f, -140f, 140f, 220f })
					{
						SpawnHostile(npc, spiral, target.Center + new Vector2(xOffset, -430f), new Vector2(0f, 4.2f), damage, (xOffset < 0 ? 1f : -1f) * 0.028f, 0f, slotArg);
						SpawnHostile(npc, spiral, target.Center + new Vector2(xOffset, 430f), new Vector2(0f, -4.2f), damage, (xOffset < 0 ? 1f : -1f) * 0.028f, 0f, slotArg);
					}
					SpawnHostile(npc, mote, npc.Center, (target.Center - npc.Center).SafeNormalize(Vector2.UnitX) * 2.6f, damage, 0f, 0f, slotArg);
					break;
				}
				case 6: // Spoolwyrm — Twin Fang Lanes: inward snake fangs with a narrow center corridor + spirals.
				{
					int snake = ModContent.ProjectileType<VeilSnakeBolt>();
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					foreach (float yOffset in new float[] { -72f, 72f })
					{
						SpawnHostile(npc, snake, target.Center + new Vector2(-430f, yOffset), new Vector2(4.6f, 0f), damage, 0f, 0f, slotArg);
						SpawnHostile(npc, snake, target.Center + new Vector2(430f, yOffset), new Vector2(-4.6f, 0f), damage, 0f, 0f, slotArg);
					}
					for (int i = 0; i < 4; i++)
					{
						float angle = MathHelper.PiOver4 + MathHelper.TwoPi * i / 4f;
						SpawnHostile(npc, spiral, npc.Center, angle.ToRotationVector2() * 3.0f, damage, (i % 2 == 0 ? 1f : -1f) * 0.03f, 0f, slotArg);
					}
					break;
				}
				case 7: // Frayed Choir — Dissonant Rings: two inward rings with rotated gaps.
				{
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					SpawnGapRing(npc, spiral, target.Center, 330f, 12, new[] { 0, 6 }, 2.4f, damage, slotArg, 0.012f);
					SpawnGapRing(npc, spiral, target.Center, 220f, 10, new[] { 2, 7 }, 2.0f, damage, slotArg, -0.012f);
					break;
				}
				case 8: // Stitchwork Colossus — Quake Mine Ring: heavy delayed mine ring and diagonal spirals.
				{
					int mine = ModContent.ProjectileType<VeilThreadMine>();
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					for (int i = 0; i < 6; i++)
					{
						Vector2 offset = (MathHelper.TwoPi * i / 6f).ToRotationVector2() * 255f;
						SpawnHostile(npc, mine, target.Center + offset, Vector2.Zero, damage, 0f, 4f, slotArg);
					}
					Vector2 aim = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
					for (int i = -2; i <= 2; i++)
					{
						if (i == 0)
						{
							continue;
						}
						SpawnHostile(npc, spiral, npc.Center, aim.RotatedBy(i * 0.34f) * 3.1f, damage, (i % 2 == 0 ? 1f : -1f) * 0.03f, 0f, slotArg);
					}
					break;
				}
				case 11: // Mothqueen Ascendant — Mothwing Storm: three-layered wing fans with center lane + orbs.
				{
					int scale = ModContent.ProjectileType<MothScaleProjectile>();
					int orb = ModContent.ProjectileType<HomingLightOrbProjectile>();
					Vector2 aim = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
					float baseAngle = aim.ToRotation();
					foreach (float speed in new float[] { 4.3f, 5.4f, 6.6f })
					{
						foreach (float offset in new float[] { -0.95f, -0.72f, -0.5f, 0.5f, 0.72f, 0.95f })
						{
							SpawnHostile(npc, scale, npc.Center, (baseAngle + offset).ToRotationVector2() * speed, damage, 0f, 0f, slotArg);
						}
					}
					foreach (float angle in new float[] { -0.45f, 0.45f })
					{
						SpawnHostile(npc, orb, npc.Center, (baseAngle + angle).ToRotationVector2() * 2.5f, damage, 0f, 0f, slotArg);
					}
					break;
				}
				case 12: // Spindle of Stars — Star Pinwheel: two counter-rotating six-arm spirals.
				{
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					float baseAngle = (target.Center - npc.Center).ToRotation();
					for (int i = 0; i < 6; i++)
					{
						float angle = baseAngle + MathHelper.TwoPi * i / 6f;
						SpawnHostile(npc, spiral, npc.Center, angle.ToRotationVector2() * 3.0f, damage, 0.03f, 0f, slotArg);
						SpawnHostile(npc, spiral, npc.Center, (angle + MathHelper.Pi / 6f).ToRotationVector2() * 3.8f, damage, -0.03f, 0f, slotArg);
					}
					break;
				}
				case 14: // Echo of the Unraveler — Echo Triad: three delayed echo mines + gapped fan.
				{
					int mine = ModContent.ProjectileType<VeilThreadMine>();
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					for (int i = 0; i < 3; i++)
					{
						Vector2 offset = (MathHelper.TwoPi * i / 3f).ToRotationVector2() * 200f;
						SpawnHostile(npc, mine, target.Center + offset, Vector2.Zero, damage, 0f, 5f, slotArg);
					}
					Vector2 aim = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
					foreach (float angle in new float[] { -0.9f, -0.55f, 0.55f, 0.9f })
					{
						SpawnHostile(npc, spiral, npc.Center, aim.RotatedBy(angle) * 3.2f, damage, (angle < 0 ? 1f : -1f) * 0.028f, 0f, slotArg);
					}
					break;
				}
				case 15: // Unwoven King — Unwoven Verdict: side beams with a central lane + gapped spiral ring.
				{
					int beam = ModContent.ProjectileType<HeraldBeamProjectile>();
					int spiral = ModContent.ProjectileType<VeilSpiralBolt>();
					foreach (float yOffset in new float[] { -150f, 150f })
					{
						SpawnHostile(npc, beam, target.Center + new Vector2(-480f, yOffset), new Vector2(9f, 0f), damage, 0f, 0f, slotArg);
						SpawnHostile(npc, beam, target.Center + new Vector2(480f, yOffset), new Vector2(-9f, 0f), damage, 0f, 0f, slotArg);
					}
					SpawnGapRing(npc, spiral, target.Center, 290f, 12, new[] { 3, 9 }, 2.3f, damage, slotArg, 0.02f);
					break;
				}
			}
		}

		private static void SpawnGapRing(NPC npc, int type, Vector2 center, float radius, int count, int[] skipIndices, float speed, int damage, int slotArg, float spin)
		{
			for (int i = 0; i < count; i++)
			{
				if (System.Array.IndexOf(skipIndices, i) >= 0)
				{
					continue;
				}
				float angle = MathHelper.TwoPi * i / count;
				Vector2 direction = angle.ToRotationVector2();
				SpawnHostile(npc, type, center + direction * radius, direction * -speed, damage, (i % 2 == 0 ? 1f : -1f) * spin, 0f, slotArg);
			}
		}

		private void DrawPatternTelegraph(NPC npc, int phase)
		{
			if (TransitionTimer > 0 || SignatureState != 0 || PatternTimer > PatternTelegraphTicks || PatternTimer <= 0)
			{
				if (PatternTimer > PatternTelegraphTicks)
				{
					_lastTelegraphIndex = -1;
				}
				return;
			}
			int index = PatternIndex;
			if (_lastTelegraphIndex != index)
			{
				_lastTelegraphIndex = index;
				SoundEngine.PlaySound(SoundID.Item8, npc.Center);
			}
			if (AuraTimer % 3 != 0)
			{
				return;
			}
			int pattern = GetPatternForPhase(BossSlot, phase, index);
			int dustType = VeilBossPalette.GetDust(BossSlot);
			Player target = FindNearestPlayer(npc);
			switch (pattern)
			{
				case 0:
				{
					float angle = Main.GlobalTimeWrappedHourly * 4f + AuraTimer * 0.05f;
					for (int i = 0; i < 4; i++)
					{
						Vector2 offset = (angle + MathHelper.TwoPi * i / 4f).ToRotationVector2() * 86f;
						Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.4f, 110, default, 1.05f);
						dust.noGravity = true;
					}
					break;
				}
				case 1:
				{
					if (target != null)
					{
						Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
						for (int i = -1; i <= 1; i++)
						{
							Vector2 position = npc.Center + direction.RotatedBy(i * 0.18f) * Main.rand.NextFloat(50f, 150f);
							Dust dust = Dust.NewDustPerfect(position, dustType, direction * 1.5f, 110, default, 1.05f);
							dust.noGravity = true;
						}
					}
					break;
				}
				case 2:
				{
					if (target != null)
					{
						Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
						Vector2 normal = direction.RotatedBy(MathHelper.PiOver2);
						float wave = (float)System.Math.Sin(AuraTimer * 0.5f) * 28f;
						for (int i = 0; i < 3; i++)
						{
							Vector2 position = npc.Center + direction * Main.rand.NextFloat(50f, 160f) + normal * (wave + (i - 1) * 18f);
							Dust dust = Dust.NewDustPerfect(position, dustType, direction * 1.2f, 110, default, 1.05f);
							dust.noGravity = true;
						}
					}
					break;
				}
				default:
				{
					if (target != null)
					{
						float baseAngle = Main.GlobalTimeWrappedHourly * 2f;
						for (int i = 0; i < 5; i++)
						{
							Vector2 offset = (baseAngle + MathHelper.TwoPi * i / 5f).ToRotationVector2() * 110f;
							Dust dust = Dust.NewDustPerfect(target.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.2f, 110, default, 1.0f);
							dust.noGravity = true;
						}
					}
					break;
				}
			}
		}

		// P1: layered scale fans aimed around the player with a visible center gap (±0.22 rad safe lane) + two slow homing orbs.
		private static void FireMothfallStorm(NPC npc, Player target, int damage, int slot)
		{
			int scaleType = ModContent.ProjectileType<MothScaleProjectile>();
			int orbType = ModContent.ProjectileType<HomingLightOrbProjectile>();
			Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = direction.ToRotation();
			// Deliberate safe gap: no scale is fired within ±0.22 rad of the aim line.
			float[] offsets = { -0.66f, -0.44f, -0.22f, 0.22f, 0.44f, 0.66f };
			float[] speeds = { 4.2f, 5.4f, 6.6f };
			foreach (float speed in speeds)
			{
				foreach (float offset in offsets)
				{
					SpawnHostile(npc, scaleType, npc.Center, (baseAngle + offset).ToRotationVector2() * speed, damage, 0f, 0f, slot);
				}
			}
			for (int i = -1; i <= 1; i += 2)
			{
				Vector2 velocity = (baseAngle + i * 0.7f).ToRotationVector2() * 2.8f;
				SpawnHostile(npc, orbType, npc.Center, velocity, damage, 0f, 0f, slot);
			}
		}

		// P3: four closing walls of warp spindles forming a shrinking box. Spindles are 12px and spaced 72px,
		// leaving wide safe lanes between them; the box closes slowly enough to walk through a gap.
		private static void FireWarpLock(NPC npc, Player target, int damage, int slot)
		{
			int type = ModContent.ProjectileType<LoomSpindleProjectile>();
			float radius = 280f;
			float speed = 3.1f;
			for (int i = -2; i <= 2; i++)
			{
				float offset = i * 72f;
				SpawnHostile(npc, type, target.Center + new Vector2(offset, -radius), new Vector2(0f, speed), damage, 0f, 0f, slot);
				SpawnHostile(npc, type, target.Center + new Vector2(offset, radius), new Vector2(0f, -speed), damage, 0f, 0f, slot);
				SpawnHostile(npc, type, target.Center + new Vector2(-radius, offset), new Vector2(speed, 0f), damage, 0f, 0f, slot);
				SpawnHostile(npc, type, target.Center + new Vector2(radius, offset), new Vector2(-speed, 0f), damage, 0f, 0f, slot);
			}
		}

		// H5: four tidal walls closing in plus an angled beam fan from the Herald.
		// Tidal projectiles are 48x56px; spacing them 112px apart leaves ~56px safe slots (player width is 20px)
		// and the walls start at 380px, giving ~2.2 seconds to step through a gap or dash out.
		private static void FireTidalSunder(NPC npc, Player target, int damage, int slot)
		{
			int tideType = ModContent.ProjectileType<HeraldTideProjectile>();
			int beamType = ModContent.ProjectileType<HeraldBeamProjectile>();
			float radius = 380f;
			float speed = 2.8f;
			for (int i = -1; i <= 1; i++)
			{
				float offset = i * 112f;
				SpawnHostile(npc, tideType, target.Center + new Vector2(-radius, offset), new Vector2(speed, 0f), damage, 0f, 0f, slot);
				SpawnHostile(npc, tideType, target.Center + new Vector2(radius, offset), new Vector2(-speed, 0f), damage, 0f, 0f, slot);
				SpawnHostile(npc, tideType, target.Center + new Vector2(offset, -radius), new Vector2(0f, speed), damage, 0f, 0f, slot);
				SpawnHostile(npc, tideType, target.Center + new Vector2(offset, radius), new Vector2(0f, -speed), damage, 0f, 0f, slot);
			}
			Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
			float baseAngle = direction.ToRotation();
			// Beam fan leaves the gap around the aim line (±0.2 rad / ~0.2 rad wide lanes) readable.
			foreach (float offset in new float[] { -0.42f, -0.2f, 0.2f, 0.42f })
			{
				SpawnHostile(npc, beamType, npc.Center, (baseAngle + offset).ToRotationVector2() * 9.5f, damage, 0f, 0f, slot);
			}
		}

		// PM1: two counter-rotating pinwheels of ascent orbs around a safe center pocket.
		// 14 orbs at radius 245px are ~110px apart (16px hitbox), so the center and the lanes between orbs are safe.
		private static void FireAscendantVerdict(NPC npc, Player target, int damage, int slot)
		{
			int orbType = ModContent.ProjectileType<AscendantOrbProjectile>();
			int count = 14;
			float radius = 245f;
			float baseAngle = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++)
			{
				float angle = baseAngle + MathHelper.TwoPi * i / count;
				Vector2 offset = angle.ToRotationVector2() * radius;
				Vector2 tangent = angle.ToRotationVector2().RotatedBy(MathHelper.PiOver2);
				if (i % 2 == 1)
				{
					tangent = -tangent;
				}
				SpawnHostile(npc, orbType, target.Center + offset, tangent * 2.8f, damage, i % 2 == 0 ? 1f : -1f, 0f, slot);
			}
		}

		// PM4: horizontal mirror beams from both sides plus a ring of inward oracle orbs.
		// The three beam rows are 115px apart, leaving two walkable safe corridors; the orb ring converges slowly.
		private static void FireMirrorCorridor(NPC npc, Player target, int damage, int slot)
		{
			int beamType = ModContent.ProjectileType<OracleBeamProjectile>();
			int orbType = ModContent.ProjectileType<OracleOrbProjectile>();
			float beamOffsetX = 430f;
			foreach (float yOffset in new float[] { -115f, 0f, 115f })
			{
				SpawnHostile(npc, beamType, target.Center + new Vector2(-beamOffsetX, yOffset), new Vector2(9f, 0f), damage, 0f, 0f, slot);
				SpawnHostile(npc, beamType, target.Center + new Vector2(beamOffsetX, yOffset), new Vector2(-9f, 0f), damage, 0f, 0f, slot);
			}
			int count = 8;
			float baseAngle = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++)
			{
				float angle = baseAngle + MathHelper.TwoPi * i / count;
				Vector2 offset = angle.ToRotationVector2() * 275f;
				SpawnHostile(npc, orbType, target.Center + offset, -offset.SafeNormalize(Vector2.UnitX) * 3.2f, damage, 0f, 0f, slot);
			}
		}

		// PM7: "Tapestry Closing" — two thread curtains closing in from the sides.
		// Echo projectiles are 18px on a 70px vertical grid (~52px gaps), so the player can slip between rows or dash through.
		private static void FireTapestryClosing(NPC npc, Player target, int damage, int slot)
		{
			int echoType = ModContent.ProjectileType<UnravelerEchoProjectile>();
			int spiralType = ModContent.ProjectileType<VeilSpiralBolt>();
			float distanceX = 360f;
			for (int i = -3; i <= 3; i++)
			{
				float yOffset = i * 70f;
				// ai[0] = 150 disables the echo homing so it forms a clean closing curtain.
				SpawnHostile(npc, echoType, target.Center + new Vector2(-distanceX, yOffset), new Vector2(3f, 0f), damage, 150f, 0f, slot);
				SpawnHostile(npc, echoType, target.Center + new Vector2(distanceX, yOffset), new Vector2(-3f, 0f), damage, 150f, 0f, slot);
			}
			for (int i = 0; i < 4; i++)
			{
				float angle = MathHelper.PiOver4 + MathHelper.TwoPi * i / 4f;
				SpawnHostile(npc, spiralType, npc.Center, angle.ToRotationVector2() * 3.2f, damage, (i % 2 == 0 ? 1f : -1f) * 0.03f, 0f, slot);
			}
		}

		private static int SpawnHostile(NPC npc, int type, Vector2 position, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f)
		{
			return Projectile.NewProjectile(npc.GetSource_FromAI(), position, velocity, type, damage, 0f, -1, ai0, ai1, ai2);
		}

		private static Player FindNearestPlayer(NPC npc)
		{
			Player closest = null;
			float best = float.MaxValue;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead)
				{
					continue;
				}
				float distance = Vector2.DistanceSquared(player.Center, npc.Center);
				if (distance < best)
				{
					best = distance;
					closest = player;
				}
			}
			return closest;
		}

		private static bool HasSignature(int slot)
		{
			return slot == 1 || slot == 3 || slot == 9 || slot == 10 || slot == 13 || slot == 16;
		}

		private static bool HasFinaleSignature(int slot)
		{
			return slot == 2 || slot == 4 || slot == 5 || slot == 6 || slot == 7 || slot == 8 || slot == 11 || slot == 12 || slot == 14 || slot == 15;
		}

		private static int SignatureCooldown(int slot, int phase)
		{
			if (phase == 2)
			{
				return (int)Math.Round(350f * GetFinaleSignatureCooldownMultiplier(slot));
			}
			return phase == 1 ? 350 : 410;
		}

		public static float GetFinaleAttackIntervalMultiplier(int slot)
		{
			// PM7's final phase keeps the phase-1 attack cadence: its pressure is the shrinking arena, not faster bullets.
			return slot == 16 ? 1f : FinaleAttackIntervalMultiplier;
		}

		public static float GetFinaleSignatureCooldownMultiplier(int slot)
		{
			return slot == 16 ? 1f : FinaleSignatureCooldownMultiplier;
		}

		public static int GetPatternForPhase(int slot, int phase, int index)
		{
			byte[] cycle = BossPatternCycles[Math.Clamp(slot, 1, 16) - 1];
			if (phase == 0)
			{
				return cycle[index % 2] % 2;
			}
			if (phase == 1)
			{
				return cycle[(index + 1) % cycle.Length];
			}
			return cycle[index % cycle.Length];
		}

		public static int GetBossPatternCycleLength(int slot)
		{
			return BossPatternCycles[Math.Clamp(slot, 1, 16) - 1].Length;
		}

		public static int GetBossPatternCycleEntry(int slot, int index)
		{
			byte[] cycle = BossPatternCycles[Math.Clamp(slot, 1, 16) - 1];
			return cycle[((index % cycle.Length) + cycle.Length) % cycle.Length];
		}

		private static int PatternStep(NPC npc)
		{
			return npc.GetGlobalNPC<BossSpectacleGlobalNPC>().PatternIndex;
		}

		public static int GetBossSlot(int npcType)
		{
			if (npcType == ModContent.NPCType<MothlightMatron>()) return 1;
			if (npcType == ModContent.NPCType<TheNeedlefang>()) return 2;
			if (npcType == ModContent.NPCType<Loomwarden>()) return 3;
			if (npcType == ModContent.NPCType<TheUnravelingHand>()) return 4;
			if (npcType == ModContent.NPCType<SpindleWraith>()) return 5;
			if (npcType == ModContent.NPCType<TheSpoolwyrm>()) return 6;
			if (npcType == ModContent.NPCType<TheFrayedChoir>()) return 7;
			if (npcType == ModContent.NPCType<StitchworkColossus>()) return 8;
			if (npcType == ModContent.NPCType<TheUnravelingHerald>()) return 9;
			if (npcType == ModContent.NPCType<LoomguardAscendant>()) return 10;
			if (npcType == ModContent.NPCType<MothqueenAscendant>()) return 11;
			if (npcType == ModContent.NPCType<TheSpindleOfStars>()) return 12;
			if (npcType == ModContent.NPCType<TheFrayedOracle>()) return 13;
			if (npcType == ModContent.NPCType<EchoOfTheUnraveler>()) return 14;
			if (npcType == ModContent.NPCType<TheUnwovenKing>()) return 15;
			if (npcType == ModContent.NPCType<TheUnraveler>()) return 16;
			return 0;
		}

		public static int GetBossNpcType(int slot)
		{
			return slot switch
			{
				1 => ModContent.NPCType<MothlightMatron>(),
				2 => ModContent.NPCType<TheNeedlefang>(),
				3 => ModContent.NPCType<Loomwarden>(),
				4 => ModContent.NPCType<TheUnravelingHand>(),
				5 => ModContent.NPCType<SpindleWraith>(),
				6 => ModContent.NPCType<TheSpoolwyrm>(),
				7 => ModContent.NPCType<TheFrayedChoir>(),
				8 => ModContent.NPCType<StitchworkColossus>(),
				9 => ModContent.NPCType<TheUnravelingHerald>(),
				10 => ModContent.NPCType<LoomguardAscendant>(),
				11 => ModContent.NPCType<MothqueenAscendant>(),
				12 => ModContent.NPCType<TheSpindleOfStars>(),
				13 => ModContent.NPCType<TheFrayedOracle>(),
				14 => ModContent.NPCType<EchoOfTheUnraveler>(),
				15 => ModContent.NPCType<TheUnwovenKing>(),
				16 => ModContent.NPCType<TheUnraveler>(),
				_ => 0
			};
		}

		private static int GetBossDamage(int slot)
		{
			int damage = 12 + slot * 2;
			if (Main.masterMode)
			{
				return damage * 3;
			}
			if (Main.expertMode)
			{
				return damage * 2;
			}
			return damage;
		}
	}
}
