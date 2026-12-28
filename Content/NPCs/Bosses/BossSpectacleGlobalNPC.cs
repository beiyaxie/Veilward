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
				TransitionInvulnerable = TransitionInvulnerable
			};
		}

		public override void OnSpawn(NPC npc, IEntitySource source)
		{
			BossSlot = GetBossSlot(npc.type);
			if (BossSlot <= 0)
			{
				return;
			}

			BaseScale = 1.2f + (BossSlot - 1) * 0.018f;
			npc.scale = BaseScale;

			// Visual scale grows with phases, but the hitbox uses a separate hand-tuned core size.
			float hitboxScale = GetHitboxScale(BossSlot);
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
		}

		public static float GetHitboxScale(int slot)
		{
			return slot switch
			{
				1 => 0.96f,  // P1 hand-tuned core hitbox
				2 => 0.88f,
				3 => 0.98f,  // P3 hand-tuned core hitbox
				4 => 0.90f,
				5 => 0.92f,
				6 => 0.94f,
				7 => 0.96f,
				8 => 0.98f,
				9 => 1.0f,
				10 => 1.02f, // PM1 hand-tuned core hitbox
				11 => 0.94f,
				12 => 1.0f,
				13 => 1.03f,
				14 => 0.98f,
				15 => 1.0f,
				16 => 1.06f, // PM7 hand-tuned core hitbox
				_ => 1f
			};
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
					PatternTimer = 95;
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
			float phaseScale = BaseScale + phase * 0.06f;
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
			}

			bool hasSignature = HasSignature(BossSlot);
			if (hasSignature)
			{
				SignatureTimer--;
				if (SignatureTimer <= 0)
				{
					if (SignatureState == 0)
					{
						SignatureState = 1;
						SignatureTimer = 66;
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
						SignatureTimer = 45;
						if (Main.netMode != NetmodeID.MultiplayerClient)
						{
							npc.netUpdate = true;
						}
					}
					else
					{
						SignatureState = 0;
						SignatureTimer = SignatureCooldown(phase);
						if (Main.netMode != NetmodeID.MultiplayerClient)
						{
							npc.netUpdate = true;
						}
					}
				}
			}

			if (Main.netMode == NetmodeID.MultiplayerClient || (hasSignature && SignatureState != 0))
			{
				return;
			}

			PatternTimer--;
			if (PatternTimer <= 0)
			{
				FirePattern(npc, phase);
				PatternIndex++;
				int baseDelay = phase == 0 ? 205 : phase == 1 ? 162 : 128;
				PatternTimer = Math.Max(90, baseDelay - BossSlot * 2);
			}
		}

		private void OnPhaseChanged(NPC npc, int phase)
		{
			TransitionTimer = phase >= 2 ? 92 : 78;
			TransitionInvulnerable = true;
			npc.dontTakeDamage = true;
			npc.velocity *= 0.35f;
			PatternTimer = 80;
			PatternIndex = phase == 1 ? 1 : 0;
			SignatureState = 0;
			SignatureTimer = 0;
			npc.netUpdate = true;

			if (Main.netMode != NetmodeID.Server)
			{
				float radius = Math.Max(npc.width, npc.height) * 0.65f;
				int dustType = VeilBossPalette.GetDust(BossSlot);
				for (int i = 0; i < 40; i++)
				{
					float angle = MathHelper.TwoPi * i / 40f;
					Vector2 offset = angle.ToRotationVector2() * radius;
					Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.8f, 100, default, 1.45f);
					dust.noGravity = true;
				}
				SoundEngine.PlaySound(SoundID.Roar, npc.Center);
				Main.instance.CameraModifiers.Add(new PunchCameraModifier(npc.Center, new Vector2(0f, 1f), phase >= 2 ? 10f : 7f, 5.5f, 48, 2400f, "VeilwardPhase"));
			}

			if (Main.netMode != NetmodeID.MultiplayerClient)
			{
				ClearHostileProjectiles(npc.Center, 1700f);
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
			if (HasSignature(BossSlot))
			{
				ExecuteSignature(npc, phase);
				SignatureState = 2;
				SignatureTimer = 45;
				npc.netUpdate = true;
				return;
			}

			int damage = GetBossDamage(BossSlot);
			int count = 8 + phase * 2 + (BossSlot % 2);
			int type = ModContent.ProjectileType<VeilSpiralBolt>();
			float offset = Main.rand.NextFloat(MathHelper.TwoPi);
			float speed = 2.8f + phase * 0.35f;
			for (int i = 0; i < count; i++)
			{
				float angle = offset + MathHelper.TwoPi * i / count;
				SpawnHostile(npc, type, npc.Center, angle.ToRotationVector2() * speed, damage, (i % 2 == 0 ? 1f : -1f) * 0.032f, 0f, BossSlot);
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
			if (CountHostileProjectiles(target.Center, 1500f) >= 60)
			{
				FireCompressedBolt(npc, target, damage);
				return;
			}

			int pattern;
			if (phase == 0)
			{
				pattern = (PatternIndex % 2 == 0) ? 0 : 1;
			}
			else if (phase == 1)
			{
				pattern = (PatternIndex % 2 == 0) ? 2 : 1;
			}
			else
			{
				pattern = PatternIndex % 4;
			}

			switch (pattern)
			{
				case 0:
					FireSpiralRing(npc, phase, damage);
					break;
				case 1:
					FireHomingFan(npc, target, phase, damage);
					break;
				case 2:
					FireSnakeWave(npc, target, phase, damage);
					break;
				default:
					FireThreadMines(npc, target, phase, damage);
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

		private static void FireCompressedBolt(NPC npc, Player target, int damage)
		{
			int slot = npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot;
			int type = ModContent.ProjectileType<VeilHomingMote>();
			Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
			int index = SpawnHostile(npc, type, npc.Center, direction * 2.4f, Math.Max(1, damage * 2), 0f, 0f, slot);
			if (index >= 0 && index < Main.maxProjectiles)
			{
				Main.projectile[index].scale = 1.65f;
				Main.projectile[index].width = 26;
				Main.projectile[index].height = 26;
			}
		}

		private static void FireSpiralRing(NPC npc, int phase, int damage)
		{
			int slot = npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot;
			int count = 8 + phase * 3 + (slot % 2);
			int type = ModContent.ProjectileType<VeilSpiralBolt>();
			float offset = Main.rand.NextFloat(MathHelper.TwoPi);
			float speed = 3.1f + phase * 0.45f;
			float spin = 0.028f + phase * 0.005f;
			for (int i = 0; i < count; i++)
			{
				float angle = offset + MathHelper.TwoPi * i / count;
				SpawnHostile(npc, type, npc.Center, angle.ToRotationVector2() * speed, damage, (i % 2 == 0 ? 1f : -1f) * spin, 0f, slot);
			}
		}

		private static void FireHomingFan(NPC npc, Player target, int phase, int damage)
		{
			int slot = npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot;
			int count = 2 + phase;
			int type = ModContent.ProjectileType<VeilHomingMote>();
			Vector2 baseDirection = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = baseDirection.ToRotation();
			for (int i = 0; i < count; i++)
			{
				float offset = (i - (count - 1) * 0.5f) * 0.38f;
				Vector2 velocity = (baseAngle + offset).ToRotationVector2() * (2.3f + phase * 0.15f);
				SpawnHostile(npc, type, npc.Center, velocity, damage, 0f, 0f, slot);
			}
		}

		private static void FireSnakeWave(NPC npc, Player target, int phase, int damage)
		{
			int slot = npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot;
			int count = 5 + phase * 2 + (slot % 2);
			int type = ModContent.ProjectileType<VeilSnakeBolt>();
			Vector2 baseDirection = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = baseDirection.ToRotation();
			float spread = 1.35f + phase * 0.2f;
			for (int i = 0; i < count; i++)
			{
				float t = count <= 1 ? 0.5f : (float)i / (count - 1);
				float angle = baseAngle + MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, t);
				Vector2 velocity = angle.ToRotationVector2() * (3.8f + phase * 0.35f);
				SpawnHostile(npc, type, npc.Center, velocity, damage, 0f, 0f, slot);
			}
		}

		private static void FireThreadMines(NPC npc, Player target, int phase, int damage)
		{
			int slot = npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot;
			int mineCount = 1 + phase;
			int mineType = ModContent.ProjectileType<VeilThreadMine>();
			int ringType = ModContent.ProjectileType<VeilSpiralBolt>();
			float baseAngle = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < mineCount; i++)
			{
				float angle = baseAngle + MathHelper.TwoPi * i / mineCount;
				Vector2 position = target.Center + angle.ToRotationVector2() * (170f + i * 30f);
				SpawnHostile(npc, mineType, position, Vector2.Zero, damage, 0f, 6 + phase * 2, slot);
			}

			for (int i = 0; i < 4; i++)
			{
				float angle = baseAngle + MathHelper.PiOver4 + MathHelper.TwoPi * i / 4f;
				SpawnHostile(npc, ringType, npc.Center, angle.ToRotationVector2() * 3.4f, damage, (i % 2 == 0 ? 1f : -1f) * 0.032f, 0f, slot);
			}
		}

		private void DrawSignatureTelegraph(NPC npc)
		{
			if (!HasSignature(BossSlot))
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
				float progress = 1f - Math.Clamp(SignatureTimer / 66f, 0f, 1f);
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
			int damage = Math.Max(1, GetBossDamage(BossSlot) * 3 / 4);
			int slot = BossSlot;
			switch (slot)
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
			}
		}

		// P1: layered scale fans with a safe gap aimed at the player + two homing light orbs.
		private static void FireMothfallStorm(NPC npc, Player target, int damage, int slot)
		{
			int scaleType = ModContent.ProjectileType<MothScaleProjectile>();
			int orbType = ModContent.ProjectileType<HomingLightOrbProjectile>();
			Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = direction.ToRotation();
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

		// P3: four closing walls of warp spindles forming a shrinking box.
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

		// H5: four tidal walls closing in plus an angled bubble fan from the Herald.
		private static void FireTidalSunder(NPC npc, Player target, int damage, int slot)
		{
			int tideType = ModContent.ProjectileType<HeraldTideProjectile>();
			int beamType = ModContent.ProjectileType<HeraldBeamProjectile>();
			float radius = 340f;
			float speed = 2.8f;
			for (int i = -1; i <= 1; i++)
			{
				float offset = i * 70f;
				SpawnHostile(npc, tideType, target.Center + new Vector2(-radius, offset), new Vector2(speed, 0f), damage, 0f, 0f, slot);
				SpawnHostile(npc, tideType, target.Center + new Vector2(radius, offset), new Vector2(-speed, 0f), damage, 0f, 0f, slot);
				SpawnHostile(npc, tideType, target.Center + new Vector2(offset, -radius), new Vector2(0f, speed), damage, 0f, 0f, slot);
				SpawnHostile(npc, tideType, target.Center + new Vector2(offset, radius), new Vector2(0f, -speed), damage, 0f, 0f, slot);
			}
			Vector2 direction = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX);
			float baseAngle = direction.ToRotation();
			foreach (float offset in new float[] { -0.42f, -0.2f, 0.2f, 0.42f })
			{
				SpawnHostile(npc, beamType, npc.Center, (baseAngle + offset).ToRotationVector2() * 9.5f, damage, 0f, 0f, slot);
			}
		}

		// PM1: two counter-rotating pinwheels of ascent orbs around the player.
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

		private static int SignatureCooldown(int phase)
		{
			return phase == 2 ? 290 : phase == 1 ? 350 : 410;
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
