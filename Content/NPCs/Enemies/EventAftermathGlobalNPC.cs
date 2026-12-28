using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Configs;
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
