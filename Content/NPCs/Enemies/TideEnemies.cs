using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Configs;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Biomes;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Enemies
{
	public class TideFrayed : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			SpawnModBiomes = new[] { ModContent.GetInstance<UnwovenDepthsBiome>().Type };
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			// Unraveling Tide first-clear aftermath: rare tide-touched variants appear naturally in the Depths.
			if (!Main.hardMode || !spawnInfo.Player.InModBiome<UnwovenDepthsBiome>())
			{
				return 0f;
			}
			if (!ModContent.GetInstance<VeilwardServerConfig>().EnableEventAftermath || !ModContent.GetInstance<VeilwardWorld>().UnravelingTideCleared)
			{
				return 0f;
			}
			if (ModContent.GetInstance<UnravelingTideSystem>().Active)
			{
				return 0f;
			}
			return 0.08f;
		}

		public override void SetDefaults()
		{
			NPC.width = 26;
			NPC.height = 24;
			NPC.aiStyle = -1;
			NPC.damage = 26;
			NPC.defense = 8;
			NPC.lifeMax = 260;
			NPC.knockBackResist = 0.35f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(silver: 2);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity *= 0.95f;
				return;
			}
			Vector2 desired = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 4.8f;
			desired.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI) * 1.2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.055f);
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedSilk>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 4, 1, 1));
		}
	}

	public class TideSpool : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			SpawnModBiomes = new[] { ModContent.GetInstance<UnwovenDepthsBiome>().Type };
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!Main.hardMode || !spawnInfo.Player.InModBiome<UnwovenDepthsBiome>())
			{
				return 0f;
			}
			if (!ModContent.GetInstance<VeilwardServerConfig>().EnableEventAftermath || !ModContent.GetInstance<VeilwardWorld>().UnravelingTideCleared)
			{
				return 0f;
			}
			if (ModContent.GetInstance<UnravelingTideSystem>().Active)
			{
				return 0f;
			}
			return 0.05f;
		}

		public override void SetDefaults()
		{
			NPC.width = 26;
			NPC.height = 26;
			NPC.aiStyle = -1;
			NPC.damage = 24;
			NPC.defense = 6;
			NPC.lifeMax = 220;
			NPC.knockBackResist = 0.3f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(silver: 2);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity *= 0.95f;
				return;
			}

			if (NPC.ai[1] > 0f)
			{
				NPC.ai[1]--;
				NPC.velocity *= 0.99f;
				NPC.ai[0] = 0f;
			}
			else
			{
				NPC.ai[0]++;
				Vector2 desired = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 3.8f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.05f);
				if (NPC.ai[0] >= 120f)
				{
					NPC.ai[0] = 0f;
					NPC.ai[1] = 24f;
					Vector2 dash = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 11f;
					NPC.velocity = dash;
					NPC.netUpdate = true;
				}
			}

			NPC.rotation += 0.12f;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedSilk>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Spoolstone>(), 2, 1, 2));
		}
	}

	public class TideWeaver : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 28;
			NPC.height = 30;
			NPC.aiStyle = -1;
			NPC.damage = 22;
			NPC.defense = 10;
			NPC.lifeMax = 300;
			NPC.knockBackResist = 0.25f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(silver: 3);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity *= 0.95f;
				return;
			}

			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 270f, -110f);
			Vector2 desiredVelocity = (desiredPosition - NPC.Center).SafeNormalize(Vector2.UnitX) * 4.2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.05f);

			NPC.ai[0]++;
			if (NPC.ai[0] >= 90f)
			{
				NPC.ai[0] = 0f;
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.TideBoltProjectile>();
					int damage = Main.masterMode ? 78 : (Main.expertMode ? 52 : 26);
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, direction * 7.5f, type, damage, 0f);
				}
			}
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedSilk>(), 1, 1, 2));
		}
	}

	public class TideHerald : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 54;
			NPC.height = 62;
			NPC.aiStyle = -1;
			NPC.damage = 38;
			NPC.defense = 18;
			NPC.lifeMax = 6500;
			NPC.knockBackResist = 0.15f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 2);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity *= 0.95f;
				return;
			}

			int state = (int)NPC.ai[0];
			switch (state)
			{
				case 0:
					float side = target.Center.X > NPC.Center.X ? -1f : 1f;
					float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f) * 18f;
					Vector2 desiredPosition = target.Center + new Vector2(side * 260f, -90f + bob);
					Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
					NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, 5.2f), 0.07f);
					NPC.ai[1]++;
					if (NPC.ai[1] >= 48f)
					{
						int step = (int)NPC.ai[3];
						NPC.ai[0] = step % 2 == 0 ? 1f : 2f;
						NPC.ai[1] = 0f;
						NPC.ai[3] = step + 1;
						NPC.netUpdate = true;
					}
					break;

				case 1:
					NPC.velocity *= 0.88f;
					NPC.ai[1]++;
					if (NPC.ai[1] >= 34f)
					{
						if (Main.netMode != NetmodeID.MultiplayerClient)
						{
							int type = ModContent.ProjectileType<Projectiles.TideBoltProjectile>();
							int damage = ScaleDamage(30);
							int count = NPC.life <= NPC.lifeMax / 2 ? 12 : 8;
							for (int i = 0; i < count; i++)
							{
								float angle = MathHelper.TwoPi * i / count;
								Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 7f, type, damage, 0f);
							}
						}
						ResetIdle();
					}
					break;

				case 2:
					NPC.velocity *= 0.86f;
					NPC.ai[1]++;
					if (NPC.ai[1] >= 30f)
					{
						NPC.velocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 12f;
						NPC.ai[0] = 3f;
						NPC.ai[1] = 0f;
						NPC.netUpdate = true;
					}
					break;

				case 3:
					NPC.ai[1]++;
					if (NPC.ai[1] >= 20f)
					{
						ResetIdle();
					}
					break;

				default:
					ResetIdle();
					break;
			}

			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		private void ResetIdle()
		{
			NPC.ai[0] = 0f;
			NPC.ai[1] = 0f;
			NPC.netUpdate = true;
		}

		private static Vector2 ClampMagnitude(Vector2 vector, float maxLength)
		{
			float lengthSquared = vector.LengthSquared();
			if (lengthSquared > maxLength * maxLength)
			{
				return vector * (maxLength / (float)Math.Sqrt(lengthSquared));
			}
			return vector;
		}

		private static int ScaleDamage(int baseDamage)
		{
			if (Main.masterMode)
			{
				return baseDamage * 3;
			}
			if (Main.expertMode)
			{
				return baseDamage * 2;
			}
			return baseDamage;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TideboundWeft>(), 1, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 1, 2, 4));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedSilk>(), 1, 4, 6));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Spoolstone>(), 1, 4, 6));
		}
	}
}
