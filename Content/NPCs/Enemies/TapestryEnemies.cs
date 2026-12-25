using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;
using Veilward.Systems.Biomes;

namespace Veilward.Content.NPCs.Enemies
{
	public class TapestryWisp : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			SpawnModBiomes = new[] { ModContent.GetInstance<TapestryBiome>().Type };
		}

		public override void SetDefaults()
		{
			NPC.width = 32;
			NPC.height = 32;
			NPC.aiStyle = -1;
			NPC.damage = 55;
			NPC.defense = 15;
			NPC.lifeMax = 900;
			NPC.knockBackResist = 0.2f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(silver: 5);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!NPC.downedMoonlord || !spawnInfo.Player.InModBiome<TapestryBiome>())
			{
				return 0f;
			}
			return 0.10f;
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
			Vector2 desired = target.Center + new Vector2(side * 260f, -90f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.5f + NPC.whoAmI) * 50f);
			Vector2 desiredVelocity = (desired - NPC.Center).SafeNormalize(Vector2.UnitX) * 4.8f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.04f);

			NPC.ai[0]++;
			if (NPC.ai[0] >= 140f)
			{
				NPC.ai[0] = 0f;
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
					int damage = Main.masterMode ? 100 : (Main.expertMode ? 70 : 40);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, direction * 7.5f, ModContent.ProjectileType<OracleBoltProjectile>(), damage, 0f);
				}
			}
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TapestryThread>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 2, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 2, 1, 2));
		}
	}

	public class TapestryMirrorMoth : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			SpawnModBiomes = new[] { ModContent.GetInstance<TapestryBiome>().Type };
		}

		public override void SetDefaults()
		{
			NPC.width = 40;
			NPC.height = 34;
			NPC.aiStyle = -1;
			NPC.damage = 60;
			NPC.defense = 20;
			NPC.lifeMax = 1100;
			NPC.knockBackResist = 0.25f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(silver: 6);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!NPC.downedMoonlord || !spawnInfo.Player.InModBiome<TapestryBiome>())
			{
				return 0f;
			}
			return 0.08f;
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

			NPC.ai[0]++;
			if (NPC.ai[0] < 75f)
			{
				float side = target.Center.X > NPC.Center.X ? -1f : 1f;
				Vector2 desired = target.Center + new Vector2(side * 300f, -130f + (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 30f);
				Vector2 desiredVelocity = (desired - NPC.Center).SafeNormalize(Vector2.UnitX) * 4.4f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.045f);
				NPC.rotation = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + NPC.whoAmI) * 0.12f;
				NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
				return;
			}

			if (NPC.ai[0] == 75f)
			{
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 10.5f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int damage = Main.masterMode ? 110 : (Main.expertMode ? 75 : 45);
					float baseAngle = direction.ToRotation();
					for (int i = -1; i <= 1; i += 2)
					{
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.18f).ToRotationVector2() * 8f, ModContent.ProjectileType<OracleBoltProjectile>(), damage, 0f);
					}
				}
			}

			NPC.velocity *= 0.992f;
			if (NPC.ai[0] >= 125f)
			{
				NPC.ai[0] = 0f;
			}
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TapestryThread>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 4, 1, 1));
		}
	}

	public class TapestryLoomSentinel : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			SpawnModBiomes = new[] { ModContent.GetInstance<TapestryBiome>().Type };
		}

		public override void SetDefaults()
		{
			NPC.width = 44;
			NPC.height = 48;
			NPC.aiStyle = -1;
			NPC.damage = 75;
			NPC.defense = 30;
			NPC.lifeMax = 1500;
			NPC.knockBackResist = 0.1f;
			NPC.value = Item.buyPrice(silver: 7);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!NPC.downedMoonlord || !spawnInfo.Player.InModBiome<TapestryBiome>())
			{
				return 0f;
			}
			return 0.12f;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity.X *= 0.9f;
				return;
			}

			float directionX = target.Center.X > NPC.Center.X ? 1f : -1f;
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, directionX * 2.2f, 0.08f);

			bool grounded = Math.Abs(NPC.velocity.Y) < 0.1f;
			NPC.ai[0]++;
			if (grounded && NPC.ai[0] >= 110f && Vector2.Distance(NPC.Center, target.Center) < 520f)
			{
				NPC.ai[0] = 0f;
				NPC.velocity.X = directionX * 6.5f;
				NPC.velocity.Y = -7.2f;
				NPC.netUpdate = true;
			}

			NPC.spriteDirection = directionX > 0f ? 1 : -1;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TapestryThread>(), 1, 1, 3));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LoomCore>(), 10, 1, 1));
		}
	}
}
