using System;
using System.Collections.Generic;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Items.Vanity;
using Veilward.Content.NPCs.Bosses;

namespace Veilward.Systems.Progression
{
	public static class BossChecklistIntegration
	{
		public static void Register(Mod mod)
		{
			if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
			{
				return;
			}

			try
			{
				Dictionary<string, object> matronData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<GossamerLure>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.MothlightMatron.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<MothlightMatronTrophy>(),
						ModContent.ItemType<MothlightMatronMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"MothlightMatron",
					1.5f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedMothlightMatron),
					ModContent.NPCType<MothlightMatron>(),
					matronData);

				Dictionary<string, object> needlefangData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<SerratedLure>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheNeedlefang.SpawnInfo")
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheNeedlefang",
					2.5f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedNeedlefang),
					ModContent.NPCType<TheNeedlefang>(),
					needlefangData);
			}
			catch (Exception exception)
			{
				mod.Logger.Warn("BossChecklist integration failed: " + exception.Message);
			}
		}
	}
}
