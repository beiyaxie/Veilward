using System;
using System.Collections.Generic;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.Items.Vanity;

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
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheNeedlefang.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<NeedlefangTrophy>(),
						ModContent.ItemType<TheNeedlefangMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheNeedlefang",
					2.5f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedNeedlefang),
					ModContent.NPCType<TheNeedlefang>(),
					needlefangData);

				Dictionary<string, object> loomwardenData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<LoomSeal>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.Loomwarden.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<LoomwardenTrophy>(),
						ModContent.ItemType<LoomwardenMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"Loomwarden",
					3.5f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedLoomwarden),
					ModContent.NPCType<Loomwarden>(),
					loomwardenData);

				Dictionary<string, object> unravelingHandData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<FrayedOffering>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheUnravelingHand.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<UnravelingHandTrophy>(),
						ModContent.ItemType<UnravelingHandMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheUnravelingHand",
					4.5f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedUnravelingHand),
					ModContent.NPCType<TheUnravelingHand>(),
					unravelingHandData);

				Dictionary<string, object> spindleWraithData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<WraithSpindle>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.SpindleWraith.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<SpindleWraithTrophy>(),
						ModContent.ItemType<SpindleWraithBossMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"SpindleWraith",
					6.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedSpindleWraith),
					ModContent.NPCType<SpindleWraith>(),
					spindleWraithData);

				Dictionary<string, object> spoolwyrmData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<SpoolwyrmBait>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheSpoolwyrm.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<SpoolwyrmTrophy>(),
						ModContent.ItemType<SpoolwyrmMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheSpoolwyrm",
					7.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedSpoolwyrm),
					ModContent.NPCType<TheSpoolwyrm>(),
					spoolwyrmData);

				Dictionary<string, object> frayedChoirData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<HymnalOfFraying>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheFrayedChoir.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<FrayedChoirTrophy>(),
						ModContent.ItemType<FrayedChoirMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheFrayedChoir",
					8.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedFrayedChoir),
					ModContent.NPCType<TheFrayedChoir>(),
					frayedChoirData);

				Dictionary<string, object> stitchworkColossusData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<StitchworkIdol>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.StitchworkColossus.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<ColossusTrophy>(),
						ModContent.ItemType<ColossusMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"StitchworkColossus",
					9.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedStitchworkColossus),
					ModContent.NPCType<StitchworkColossus>(),
					stitchworkColossusData);

				Dictionary<string, object> unravelingHeraldData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<HeraldToken>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheUnravelingHerald.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<HeraldTrophy>(),
						ModContent.ItemType<HeraldMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheUnravelingHerald",
					10.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedUnravelingHerald),
					ModContent.NPCType<TheUnravelingHerald>(),
					unravelingHeraldData);

				Dictionary<string, object> loomguardAscendantData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<AscendantSigil>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.LoomguardAscendant.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<AscendantTrophy>(),
						ModContent.ItemType<AscendantMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"LoomguardAscendant",
					11.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedLoomguardAscendant),
					ModContent.NPCType<LoomguardAscendant>(),
					loomguardAscendantData);

				Dictionary<string, object> mothqueenAscendantData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<MothqueenCrown>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.MothqueenAscendant.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<MothqueenTrophy>(),
						ModContent.ItemType<MothqueenMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"MothqueenAscendant",
					12.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedMothqueenAscendant),
					ModContent.NPCType<MothqueenAscendant>(),
					mothqueenAscendantData);

				Dictionary<string, object> spindleOfStarsData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<StarSpindleKey>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheSpindleOfStars.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<StarspindleTrophy>(),
						ModContent.ItemType<StarspindleMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheSpindleOfStars",
					13.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedSpindleOfStars),
					ModContent.NPCType<TheSpindleOfStars>(),
					spindleOfStarsData);

				Dictionary<string, object> frayedOracleData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<FrayedEye>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheFrayedOracle.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<OracleTrophy>(),
						ModContent.ItemType<OracleMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheFrayedOracle",
					14.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedFrayedOracle),
					ModContent.NPCType<TheFrayedOracle>(),
					frayedOracleData);

				Dictionary<string, object> echoOfTheUnravelerData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<EchoChime>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.EchoOfTheUnraveler.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<EchoTrophy>(),
						ModContent.ItemType<EchoMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"EchoOfTheUnraveler",
					15.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedEchoOfTheUnraveler),
					ModContent.NPCType<EchoOfTheUnraveler>(),
					echoOfTheUnravelerData);

				Dictionary<string, object> unwovenKingData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<UnwovenCrown>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheUnwovenKing.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<UnwovenKingTrophy>(),
						ModContent.ItemType<UnwovenKingMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheUnwovenKing",
					16.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedUnwovenKing),
					ModContent.NPCType<TheUnwovenKing>(),
					unwovenKingData);

				Dictionary<string, object> unravelerData = new Dictionary<string, object>
				{
					["spawnItems"] = ModContent.ItemType<LastSpindle>(),
					["spawnInfo"] = Language.GetText("Mods.Veilward.BossChecklist.TheUnraveler.SpawnInfo"),
					["collectibles"] = new List<int>
					{
						ModContent.ItemType<UnravelerTrophy>(),
						ModContent.ItemType<UnravelerMask>()
					}
				};

				bossChecklist.Call(
					"LogBoss",
					mod,
					"TheUnraveler",
					17.0f,
					(Func<bool>)(() => ModContent.GetInstance<VeilwardWorld>().DownedUnraveler),
					ModContent.NPCType<TheUnraveler>(),
					unravelerData);
			}
			catch (Exception exception)
			{
				mod.Logger.Warn("BossChecklist integration failed: " + exception.Message);
			}
		}
	}
}
