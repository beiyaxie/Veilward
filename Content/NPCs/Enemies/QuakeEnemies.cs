using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Configs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;
using Veilward.Systems.Biomes;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Enemies
{
	public class QuakeShard : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 26;
			NPC.height = 26;
			NPC.aiStyle = -1;
			NPC.damage = 32;
			NPC.defense = 8;
			NPC.lifeMax = 280;
			NPC.knockBackResist = 0.4f;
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
			Vector2 desired = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 6.2f;
			desired.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f + NPC.whoAmI) * 2f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.055f);
			NPC.rotation += 0.1f;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TapestryThread>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<QuakeThread>(), 4, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 4, 1, 1));
		}
	}

	public class QuakeWraith : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 30;
			NPC.height = 36;
			NPC.aiStyle = -1;
			NPC.damage = 38;
			NPC.defense = 10;
			NPC.lifeMax = 450;
			NPC.knockBackResist = 0.25f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.alpha = 60;
			NPC.value = Item.buyPrice(silver: 4);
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
			Vector2 desired = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 8.2f;
			desired.Y += (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f + NPC.whoAmI) * 1.4f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.06f);
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TapestryThread>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<QuakeThread>(), 2, 1, 1));
		}
	}

	public class QuakeLoomEcho : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			SpawnModBiomes = new[] { ModContent.GetInstance<TapestryBiome>().Type };
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			// Loomquake first-clear aftermath: Loom Echo constructs start appearing naturally in The Tapestry.
			if (!NPC.downedMoonlord || !spawnInfo.Player.InModBiome<TapestryBiome>())
			{
				return 0f;
			}
			if (!ModContent.GetInstance<VeilwardServerConfig>().EnableEventAftermath || !ModContent.GetInstance<VeilwardWorld>().LoomquakeCleared)
			{
				return 0f;
			}
			if (ModContent.GetInstance<LoomquakeSystem>().Active)
			{
				return 0f;
			}
			return 0.05f;
		}

		public override void SetDefaults()
		{
			NPC.width = 44;
			NPC.height = 48;
			NPC.aiStyle = -1;
			NPC.damage = 30;
			NPC.defense = 18;
			NPC.lifeMax = 900;
			NPC.knockBackResist = 0.2f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(silver: 6);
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

			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 280f, -100f);
			Vector2 desiredVelocity = (desiredPosition - NPC.Center).SafeNormalize(Vector2.UnitX) * 4.5f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.05f);

			NPC.ai[0]++;
			if (NPC.ai[0] >= 100f)
			{
				NPC.ai[0] = 0f;
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<OracleBoltProjectile>();
					int damage = Main.masterMode ? 120 : (Main.expertMode ? 80 : 40);
					float baseAngle = (target.Center - NPC.Center).ToRotation();
					for (int i = -1; i <= 1; i++)
					{
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.2f).ToRotationVector2() * 8.5f, type, damage, 0f);
					}
				}
			}
			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<QuakeThread>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LoomCore>(), 4, 1, 1));
		}
	}
}
