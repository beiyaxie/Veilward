using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Bosses;
using Veilward.Systems.Biomes;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Minibosses
{
	public class GossamerStalker : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			SpawnModBiomes = new[] { ModContent.GetInstance<GossamerReachBiome>().Type };
		}

		public override void SetDefaults()
		{
			NPC.width = 40;
			NPC.height = 34;
			NPC.aiStyle = -1;
			NPC.damage = 16;
			NPC.defense = 4;
			NPC.lifeMax = 1000;
			NPC.knockBackResist = 0.25f;
			NPC.value = Item.buyPrice(silver: 60);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (Main.dayTime || !spawnInfo.Player.InModBiome<GossamerReachBiome>())
			{
				return 0f;
			}
			if (NPC.AnyNPCs(Type) || NPC.AnyNPCs(ModContent.NPCType<MothlightMatron>()))
			{
				return 0f;
			}
			return 0.06f;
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
			float dashTimer = NPC.ai[0];
			dashTimer++;
			if (dashTimer >= 180f)
			{
				dashTimer = 0f;
				NPC.velocity.X = directionX * 9f;
				NPC.velocity.Y = -3.5f;
				NPC.netUpdate = true;
			}
			else
			{
				NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, directionX * 3.3f, 0.08f);
				bool grounded = NPC.velocity.Y == 0f;
				if (grounded && (target.Center.Y < NPC.Center.Y - 36f || System.Math.Abs(target.Center.X - NPC.Center.X) < 150f) && Main.rand.NextBool(28))
				{
					NPC.velocity.Y = -7.4f;
				}
			}
			NPC.ai[0] = dashTimer;
			NPC.spriteDirection = directionX > 0f ? 1 : -1;
		}

		public override void OnKill()
		{
			ModContent.GetInstance<VeilwardWorld>().MarkGossamerStalkerDefeated();
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StalkersThread>(), 1, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GossamerSilk>(), 1, 2, 4));
		}
	}
}
