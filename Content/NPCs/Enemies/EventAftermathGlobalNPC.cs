using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Configs;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Accessories;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Biomes;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Enemies
{
	/// <summary>
	/// Lightweight post-clear enemy impacts:
	/// - After Silkstorm first clear: extra Silkstorm Spool drops from Silkstorm enemies and night moths.
	/// - After H5 first kill: Unwoven Depths enemies deal slightly more contact damage (no extra spawns).
	/// Both are controlled by server config toggles and only change existing enemies.
	/// </summary>
	public class EventAftermathGlobalNPC : GlobalNPC
	{
		public const float SilkstormExtraSpoolChance = 0.25f;
		public const float NightMothExtraSpoolChance = 0.04f;
		public const float DepthsEnemyDamageMultiplier = 1.10f;

		public override void OnKill(NPC npc)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				return;
			}
			if (npc.HasBuff(ModContent.BuffType<HuntMarkBuff>()))
			{
				// Hunt school feedback: killing a marked enemy refreshes 5s of Hunt Momentum movement/crit boost.
				for (int i = 0; i < Main.maxPlayers; i++)
				{
					Player player = Main.player[i];
					if (player == null || !player.active || player.dead)
					{
						continue;
					}
					if (!player.GetModPlayer<AccessoryPolishPlayer>().HuntersSigil)
					{
						continue;
					}
					if (Vector2.DistanceSquared(player.Center, npc.Center) > 4000f * 4000f)
					{
						continue;
					}
					player.AddBuff(ModContent.BuffType<HuntMomentumBuff>(), 5 * 60);
					if (Main.netMode != NetmodeID.Server)
					{
						for (int d = 0; d < 14; d++)
						{
							float angle = MathHelper.TwoPi * d / 14f;
							Vector2 offset = angle.ToRotationVector2() * 30f;
							Dust dust = Dust.NewDustPerfect(player.Center + offset, DustID.PinkTorch, offset.SafeNormalize(Vector2.Zero) * -1.6f, 100, default, 1.1f);
							dust.noGravity = true;
						}
					}
				}
			}

			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (!config.EnableEventAftermath)
			{
				return;
			}
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			if (!world.SilkstormCleared)
			{
				return;
			}
			float chance = 0f;
			if (npc.type == ModContent.NPCType<SilkstormNeedlewing>())
			{
				chance = SilkstormExtraSpoolChance;
			}
			else if (!Main.dayTime && (npc.type == ModContent.NPCType<GossamerMoth>() || npc.type == ModContent.NPCType<LanternMoth>()))
			{
				chance = NightMothExtraSpoolChance;
			}
			if (chance > 0f && Main.rand.NextFloat() < chance)
			{
				Item.NewItem(npc.GetSource_Death(), npc.getRect(), ModContent.ItemType<SilkstormSpool>(), 1);
			}
		}

		public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
		{
			if (target == null || !target.active || !target.InModBiome<UnwovenDepthsBiome>())
			{
				return;
			}
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (!config.EnableWorldStateChanges)
			{
				return;
			}
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			if (!world.DownedUnravelingHerald || !IsDepthsFrayedEnemy(npc.type))
			{
				return;
			}
			modifiers.FinalDamage *= DepthsEnemyDamageMultiplier;
		}

		public override void PostAI(NPC npc)
		{
			if (Main.netMode == NetmodeID.Server || Main.dedServ || Main.gameMenu)
			{
				return;
			}
			if (!IsDepthsFrayedEnemy(npc.type))
			{
				return;
			}
			Player player = Main.LocalPlayer;
			if (player == null || !player.active || !player.InModBiome<UnwovenDepthsBiome>())
			{
				return;
			}
			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (!config.EnableWorldStateChanges)
			{
				return;
			}
			if (!ModContent.GetInstance<VeilwardWorld>().DownedUnravelingHerald)
			{
				return;
			}
			if (Main.rand.NextBool(12))
			{
				Dust dust = Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width * 0.4f, npc.height * 0.4f), DustID.PurpleTorch, new Vector2(0f, -0.6f), 130, default, 0.85f);
				dust.noGravity = true;
			}
		}

		private static bool IsDepthsFrayedEnemy(int type)
		{
			return type == ModContent.NPCType<FrayedCrawler>()
				|| type == ModContent.NPCType<TideFrayed>()
				|| type == ModContent.NPCType<TideSpool>()
				|| type == ModContent.NPCType<TideWeaver>();
		}
	}
}
