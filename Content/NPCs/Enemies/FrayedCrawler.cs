using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Biomes;

namespace Veilward.Content.NPCs.Enemies
{
	public class FrayedCrawler : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			SpawnModBiomes = new[] { ModContent.GetInstance<UnwovenDepthsBiome>().Type };
		}

		public override void SetDefaults()
		{
			NPC.width = 32;
			NPC.height = 20;
			NPC.aiStyle = -1;
			NPC.damage = 30;
			NPC.defense = 10;
			NPC.lifeMax = 150;
			NPC.knockBackResist = 0.4f;
			NPC.value = Item.buyPrice(silver: 60);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!Main.hardMode || !spawnInfo.Player.InModBiome<UnwovenDepthsBiome>())
			{
				return 0f;
			}
			return 0.18f;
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
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, directionX * 2.7f, 0.08f);

			bool grounded = NPC.velocity.Y == 0f;
			if (grounded && NPC.ai[0]++ >= 120f && Vector2.Distance(NPC.Center, target.Center) < 420f)
			{
				NPC.ai[0] = 0f;
				NPC.velocity.X = directionX * 6.4f;
				NPC.velocity.Y = -5.2f;
				NPC.netUpdate = true;
			}

			NPC.spriteDirection = directionX > 0f ? 1 : -1;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedSilk>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Spoolstone>(), 2, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 4, 1, 1));
		}
	}
}
