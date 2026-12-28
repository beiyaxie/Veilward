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
	public class GossamerMoth : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			SpawnModBiomes = new[] { ModContent.GetInstance<GossamerReachBiome>().Type };
		}

		public override void SetDefaults()
		{
			NPC.width = 22;
			NPC.height = 22;
			NPC.aiStyle = -1;
			NPC.damage = 10;
			NPC.defense = 0;
			NPC.lifeMax = 35;
			NPC.knockBackResist = 0.6f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(copper: 50);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!spawnInfo.Player.InModBiome<GossamerReachBiome>())
			{
				return 0f;
			}
			if (NPC.AnyNPCs(ModContent.NPCType<Bosses.MothlightMatron>()))
			{
				return 0f;
			}
			float chance = Main.dayTime ? 0.25f : 0.35f;
			if (!Main.dayTime && ModContent.GetInstance<VeilwardServerConfig>().EnableWorldStateChanges && ModContent.GetInstance<VeilwardWorld>().DownedUnravelingHand)
			{
				// P4 world shift: slightly more night moths in Gossamer Reach (visible world change).
				chance += 0.12f;
			}
			return chance;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			if (target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 520f)
			{
				Vector2 desiredVelocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 2.6f;
				desiredVelocity.Y += (float)System.Math.Sin((Main.GlobalTimeWrappedHourly + NPC.whoAmI) * 5f) * 1.2f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.04f);
			}
			else
			{
				NPC.velocity.X = (float)System.Math.Sin((Main.GlobalTimeWrappedHourly + NPC.whoAmI) * 0.8f) * 1.2f;
				NPC.velocity.Y = (float)System.Math.Cos((Main.GlobalTimeWrappedHourly + NPC.whoAmI) * 1.3f) * 0.8f;
			}

			NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GossamerSilk>(), 3, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothAmber>(), 10, 1, 1));
		}
	}

	public class LanternMoth : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			SpawnModBiomes = new[] { ModContent.GetInstance<GossamerReachBiome>().Type };
		}

		public override void SetDefaults()
		{
			NPC.width = 24;
			NPC.height = 24;
			NPC.aiStyle = -1;
			NPC.damage = 12;
			NPC.defense = 2;
			NPC.lifeMax = 60;
			NPC.knockBackResist = 0.5f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(silver: 1);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!spawnInfo.Player.InModBiome<GossamerReachBiome>())
			{
				return 0f;
			}
			if (NPC.AnyNPCs(ModContent.NPCType<Bosses.MothlightMatron>()))
			{
				return 0f;
			}
			if (ModContent.GetInstance<MothfallSystem>().Active)
			{
				return 0.6f;
			}
			if (!Main.dayTime && ModContent.GetInstance<VeilwardServerConfig>().EnableEventAftermath && ModContent.GetInstance<VeilwardWorld>().MothfallCleared)
			{
				// Mothfall first-clear aftermath: rare lantern moths remain in Gossamer Reach nights.
				return 0.05f;
			}
			return 0f;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			if (target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 600f)
			{
				Vector2 desiredVelocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 3.2f;
				NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.045f);
			}
			else
			{
				NPC.velocity.X = (float)System.Math.Sin((Main.GlobalTimeWrappedHourly + NPC.whoAmI) * 0.9f) * 1.5f;
				NPC.velocity.Y = (float)System.Math.Cos((Main.GlobalTimeWrappedHourly + NPC.whoAmI) * 1.4f) * 1f;
			}

			NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(NPC.Center, 0.75f, 0.65f, 0.3f);
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothAmber>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothfallWing>(), 2, 1, 1));
		}
	}
}
