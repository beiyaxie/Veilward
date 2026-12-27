using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Items.Vanity;

namespace Veilward.Content.Items.Consumables
{
	internal static class BossBagHelper
	{
		public static void SetBagDefaults(Item item)
		{
			item.width = 24;
			item.height = 24;
			item.maxStack = Item.CommonMaxStack;
			item.consumable = true;
			item.rare = ItemRarityID.Purple;
			item.expert = true;
		}

		public static void AddStandardLoot(ItemLoot loot, int material, int classicAmount, int expertAmount, int trophy, int mask)
		{
			loot.Add(ItemDropRule.ByCondition(new Conditions.NotExpert(), material, 1, classicAmount, classicAmount));
			loot.Add(ItemDropRule.ByCondition(new Conditions.IsExpert(), material, 1, expertAmount, expertAmount));
			loot.Add(ItemDropRule.Common(trophy, 10));
			loot.Add(ItemDropRule.Common(mask, 7));
		}
	}

	public class MothlightMatronBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<MothlightDust>(), 4, 6,
				ModContent.ItemType<MothlightMatronTrophy>(), ModContent.ItemType<MothlightMatronMask>());
		}
	}

	public class TheNeedlefangBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<NeedleFang>(), 4, 6,
				ModContent.ItemType<NeedlefangTrophy>(), ModContent.ItemType<TheNeedlefangMask>());
		}
	}

	public class LoomwardenBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<WardensWeft>(), 4, 6,
				ModContent.ItemType<LoomwardenTrophy>(), ModContent.ItemType<LoomwardenMask>());
		}
	}

	public class TheUnravelingHandBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<UnraveledKnot>(), 4, 6,
				ModContent.ItemType<UnravelingHandTrophy>(), ModContent.ItemType<UnravelingHandMask>());
		}
	}

	public class SpindleWraithBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<SpindleWraithCore>(), 4, 6,
				ModContent.ItemType<SpindleWraithTrophy>(), ModContent.ItemType<SpindleWraithBossMask>());
		}
	}

	public class TheSpoolwyrmBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<SpoolwyrmScale>(), 4, 6,
				ModContent.ItemType<SpoolwyrmTrophy>(), ModContent.ItemType<SpoolwyrmMask>());
		}
	}

	public class TheFrayedChoirBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<ChoirShard>(), 4, 6,
				ModContent.ItemType<FrayedChoirTrophy>(), ModContent.ItemType<FrayedChoirMask>());
		}
	}

	public class StitchworkColossusBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<ColossusStitch>(), 4, 6,
				ModContent.ItemType<ColossusTrophy>(), ModContent.ItemType<ColossusMask>());
		}
	}

	public class TheUnravelingHeraldBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<HeraldsFray>(), 4, 6,
				ModContent.ItemType<HeraldTrophy>(), ModContent.ItemType<HeraldMask>());
		}
	}

	public class LoomguardAscendantBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<AscendantLoomcore>(), 4, 6,
				ModContent.ItemType<AscendantTrophy>(), ModContent.ItemType<AscendantMask>());
		}
	}

	public class MothqueenAscendantBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<MothqueenScale>(), 4, 6,
				ModContent.ItemType<MothqueenTrophy>(), ModContent.ItemType<MothqueenMask>());
		}
	}

	public class TheSpindleOfStarsBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<StarSpindleCore>(), 4, 6,
				ModContent.ItemType<StarspindleTrophy>(), ModContent.ItemType<StarspindleMask>());
		}
	}

	public class TheFrayedOracleBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<OraclesEye>(), 4, 6,
				ModContent.ItemType<OracleTrophy>(), ModContent.ItemType<OracleMask>());
		}
	}

	public class EchoOfTheUnravelerBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<EchoingFray>(), 4, 6,
				ModContent.ItemType<EchoTrophy>(), ModContent.ItemType<EchoMask>());
		}
	}

	public class TheUnwovenKingBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<UnwovenCrownShard>(), 4, 6,
				ModContent.ItemType<UnwovenKingTrophy>(), ModContent.ItemType<UnwovenKingMask>());
		}
	}

	public class TheUnravelerBag : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults()
		{
			BossBagHelper.SetBagDefaults(Item);
		}

		public override bool CanRightClick()
		{
			return true;
		}

		public override void ModifyItemLoot(ItemLoot itemLoot)
		{
			BossBagHelper.AddStandardLoot(itemLoot, ModContent.ItemType<TheFinalFray>(), 6, 8,
				ModContent.ItemType<UnravelerTrophy>(), ModContent.ItemType<UnravelerMask>());
		}
	}
}
