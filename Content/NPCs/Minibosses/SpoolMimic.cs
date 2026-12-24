using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Minibosses
{
	public class SpoolMimic : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
		}

		public override void SetDefaults()
		{
			NPC.width = 40;
			NPC.height = 36;
			NPC.aiStyle = -1;
			NPC.damage = 20;
			NPC.defense = 6;
			NPC.lifeMax = 800;
			NPC.knockBackResist = 0.3f;
			NPC.value = Item.buyPrice(silver: 80);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!spawnInfo.Player.ZoneRockLayerHeight || !ModContent.GetInstance<VeilwardWorld>().DownedMothlightMatron)
			{
				return 0f;
			}
			if (NPC.AnyNPCs(Type))
			{
				return 0f;
			}
			return 0.03f;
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
			bool grounded = NPC.velocity.Y == 0f;
			NPC.ai[0]++;

			if (grounded && NPC.ai[0] >= 120f && Vector2.Distance(NPC.Center, target.Center) < 560f)
			{
				NPC.ai[0] = 0f;
				NPC.velocity.X = directionX * 7.2f;
				NPC.velocity.Y = -7.5f;
				NPC.netUpdate = true;
			}
			else
			{
				NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, directionX * 2.4f, 0.08f);
				if (grounded && Main.rand.NextBool(90))
				{
					NPC.velocity.Y = -5.2f;
				}
			}

			NPC.spriteDirection = directionX > 0f ? 1 : -1;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Spoolstone>(), 1, 2, 4));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MimicSpool>(), 1, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GossamerSilk>(), 2, 1, 2));
		}
	}
}
