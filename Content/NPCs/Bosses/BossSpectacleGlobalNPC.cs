using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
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

		public override GlobalNPC Clone(NPC from, NPC to)
		{
			return new BossSpectacleGlobalNPC
			{
				BossSlot = BossSlot,
				BaseScale = BaseScale,
				LastPhase = LastPhase,
				PatternTimer = PatternTimer,
				PatternIndex = PatternIndex,
				AuraTimer = AuraTimer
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
			int newWidth = (int)Math.Round(npc.width * BaseScale);
			int newHeight = (int)Math.Round(npc.height * BaseScale);
			npc.position.X -= (newWidth - npc.width) * 0.5f;
			npc.position.Y -= (newHeight - npc.height) * 0.5f;
			npc.width = newWidth;
			npc.height = newHeight;
			PatternTimer = 150 + (BossSlot * 23) % 90;
			LastPhase = 0;
			PatternIndex = 0;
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
					Dust dust = Dust.NewDustPerfect(npc.Center + offset, GetAuraDust(BossSlot), offset.SafeNormalize(Vector2.Zero) * -0.9f, 120, default, phase == 2 ? 1.35f : 1.05f);
					dust.noGravity = true;
				}
			}

			if (Main.netMode == NetmodeID.MultiplayerClient)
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
			if (Main.netMode != NetmodeID.Server)
			{
				float radius = Math.Max(npc.width, npc.height) * 0.65f;
				int dustType = GetAuraDust(BossSlot);
				for (int i = 0; i < 36; i++)
				{
					float angle = MathHelper.TwoPi * i / 36f;
					Vector2 offset = angle.ToRotationVector2() * radius;
					Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.6f, 100, default, 1.4f);
					dust.noGravity = true;
				}
				SoundEngine.PlaySound(phase >= 2 ? SoundID.Roar : SoundID.Item4, npc.Center);
			}

			PatternTimer = Math.Min(PatternTimer, 65);
			if (phase >= 1)
			{
				int damage = GetBossDamage(BossSlot);
				int count = 6 + phase * 2;
				int type = ModContent.ProjectileType<VeilSpiralBolt>();
				float offsetAngle = Main.rand.NextFloat(MathHelper.TwoPi);
				for (int i = 0; i < count; i++)
				{
					float angle = offsetAngle + MathHelper.TwoPi * i / count;
					int index = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, angle.ToRotationVector2() * 2.3f, type, damage, 0f);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].ai[0] = (i % 2 == 0 ? 1f : -1f) * 0.03f;
					}
				}
			}
		}

		private void FirePattern(NPC npc, int phase)
		{
			Player target = FindTarget(npc);
			if (target == null)
			{
				return;
			}

			int damage = GetBossDamage(BossSlot);
			int pattern = (PatternIndex + BossSlot) % 4;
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

		private static void FireSpiralRing(NPC npc, int phase, int damage)
		{
			int count = 8 + phase * 3 + (npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot % 2);
			int type = ModContent.ProjectileType<VeilSpiralBolt>();
			float offset = Main.rand.NextFloat(MathHelper.TwoPi);
			float speed = 3.1f + phase * 0.45f;
			float spin = 0.028f + phase * 0.005f;
			for (int i = 0; i < count; i++)
			{
				float angle = offset + MathHelper.TwoPi * i / count;
				int index = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, angle.ToRotationVector2() * speed, type, damage, 0f);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].ai[0] = (i % 2 == 0 ? 1f : -1f) * spin;
				}
			}
		}

		private static void FireHomingFan(NPC npc, Player target, int phase, int damage)
		{
			int count = 2 + phase;
			int type = ModContent.ProjectileType<VeilHomingMote>();
			Vector2 baseDirection = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = baseDirection.ToRotation();
			for (int i = 0; i < count; i++)
			{
				float offset = (i - (count - 1) * 0.5f) * 0.38f;
				Vector2 velocity = (baseAngle + offset).ToRotationVector2() * (2.3f + phase * 0.15f);
				Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, velocity, type, damage, 0f);
			}
		}

		private static void FireSnakeWave(NPC npc, Player target, int phase, int damage)
		{
			int count = 5 + phase * 2 + (npc.GetGlobalNPC<BossSpectacleGlobalNPC>().BossSlot % 2);
			int type = ModContent.ProjectileType<VeilSnakeBolt>();
			Vector2 baseDirection = (target.Center - npc.Center).SafeNormalize(Vector2.UnitX * (target.Center.X >= npc.Center.X ? 1f : -1f));
			float baseAngle = baseDirection.ToRotation();
			float spread = 1.35f + phase * 0.2f;
			for (int i = 0; i < count; i++)
			{
				float t = count <= 1 ? 0.5f : (float)i / (count - 1);
				float angle = baseAngle + MathHelper.Lerp(-spread * 0.5f, spread * 0.5f, t);
				Vector2 velocity = angle.ToRotationVector2() * (3.8f + phase * 0.35f);
				Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, velocity, type, damage, 0f);
			}
		}

		private static void FireThreadMines(NPC npc, Player target, int phase, int damage)
		{
			int mineCount = 1 + phase;
			int mineType = ModContent.ProjectileType<VeilThreadMine>();
			int ringType = ModContent.ProjectileType<VeilSpiralBolt>();
			float baseAngle = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < mineCount; i++)
			{
				float angle = baseAngle + MathHelper.TwoPi * i / mineCount;
				Vector2 position = target.Center + angle.ToRotationVector2() * (170f + i * 30f);
				int index = Projectile.NewProjectile(npc.GetSource_FromAI(), position, Vector2.Zero, mineType, damage, 0f);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].ai[1] = 6 + phase * 2;
				}
			}

			for (int i = 0; i < 4; i++)
			{
				float angle = baseAngle + MathHelper.PiOver4 + MathHelper.TwoPi * i / 4f;
				int index = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, angle.ToRotationVector2() * 3.4f, ringType, damage, 0f);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].ai[0] = (i % 2 == 0 ? 1f : -1f) * 0.032f;
				}
			}
		}

		private static Player FindTarget(NPC npc)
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

		private static int GetAuraDust(int slot)
		{
			return slot switch
			{
				1 => DustID.GemTopaz,
				2 => DustID.GemDiamond,
				3 => DustID.GemSapphire,
				4 => DustID.GemRuby,
				5 => DustID.GemEmerald,
				6 => DustID.GoldCoin,
				7 => DustID.GemAmethyst,
				8 => DustID.Torch,
				9 => DustID.PinkTorch,
				10 => DustID.GemDiamond,
				11 => DustID.GemEmerald,
				12 => DustID.GemSapphire,
				13 => DustID.GemRuby,
				14 => DustID.GemAmethyst,
				15 => DustID.GoldCoin,
				_ => DustID.GemAmethyst
			};
		}
	}
}
