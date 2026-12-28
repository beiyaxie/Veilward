using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class VeilbloomCharm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 80);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().VeilbloomCharmAccessory = true;
			player.statDefense += 2;
			player.statLifeMax2 += 20;
			player.lifeRegen += 1;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 3)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddIngredient(ModContent.ItemType<StalkersThread>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class SpoolstoneGuard : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().SpoolstoneGuardAccessory = true;
			player.statDefense += 4;
			player.endurance += 0.03f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 8)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class FrayedCrystalRing : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().FrayedCrystalRingAccessory = true;
			player.GetDamage(DamageClass.Melee) += 0.05f;
			player.GetDamage(DamageClass.Ranged) += 0.05f;
			player.GetDamage(DamageClass.Magic) += 0.05f;
			player.GetDamage(DamageClass.Summon) += 0.05f;
			player.statDefense += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 6)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class NeedlefangBand : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().NeedlefangBandAccessory = true;
			player.GetDamage(DamageClass.Ranged) += 0.08f;
			player.GetCritChance(DamageClass.Ranged) += 3;
			player.moveSpeed += 0.04f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 4)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 2)
				.AddIngredient(ModContent.ItemType<SilkstormSpool>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class SpindleWraithCharm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().SpindleWraithCharmAccessory = true;
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetCritChance(DamageClass.Magic) += 4;
			player.statManaMax2 += 20;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 2)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 6)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class ChoirHarmonic : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().ChoirHarmonicAccessory = true;
			player.GetDamage(DamageClass.Summon) += 0.08f;
			player.maxMinions += 1;
			player.statManaMax2 += 20;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class ColossusBelt : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().ColossusBeltAccessory = true;
			player.statDefense += 8;
			player.statLifeMax2 += 25;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ColossusStitch>(), 1)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class HeraldsEmblem : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().HeraldsEmblemAccessory = true;
			player.GetDamage(DamageClass.Melee) += 0.06f;
			player.GetDamage(DamageClass.Ranged) += 0.06f;
			player.GetDamage(DamageClass.Magic) += 0.06f;
			player.GetDamage(DamageClass.Summon) += 0.06f;
			player.GetCritChance(DamageClass.Melee) += 4;
			player.GetCritChance(DamageClass.Ranged) += 4;
			player.GetCritChance(DamageClass.Magic) += 4;
			player.GetCritChance(DamageClass.Summon) += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 2)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddIngredient(ModContent.ItemType<TideboundWeft>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class AscendantAegis : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 8);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().AscendantAegisAccessory = true;
			player.statDefense += 8;
			player.endurance += 0.04f;
			player.statLifeMax2 += 20;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 3)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 2)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class MothqueenVeil : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 9);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().MothqueenVeilAccessory = true;
			player.GetDamage(DamageClass.Ranged) += 0.10f;
			player.GetDamage(DamageClass.Summon) += 0.10f;
			player.moveSpeed += 0.06f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothqueenScale>(), 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 2)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 2)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class StarspindleFocus : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 10);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().StarspindleFocusAccessory = true;
			player.GetDamage(DamageClass.Magic) += 0.10f;
			player.GetCritChance(DamageClass.Magic) += 6;
			player.manaCost -= 0.08f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarSpindleCore>(), 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 3)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 2)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class OracleSight : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().OracleSightAccessory = true;
			player.GetCritChance(DamageClass.Melee) += 6;
			player.GetCritChance(DamageClass.Ranged) += 6;
			player.GetCritChance(DamageClass.Magic) += 6;
			player.GetCritChance(DamageClass.Summon) += 6;
			player.statDefense += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<OraclesEye>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 3)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 2)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class UnwovenCrownBand : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 14);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().UnwovenCrownBandAccessory = true;
			player.GetDamage(DamageClass.Melee) += 0.10f;
			player.GetDamage(DamageClass.Ranged) += 0.10f;
			player.GetDamage(DamageClass.Magic) += 0.10f;
			player.GetDamage(DamageClass.Summon) += 0.10f;
			player.statDefense += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 4)
				.AddIngredient(ModContent.ItemType<LoomCore>(), 1)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class FinalFrayCharm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 18);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().FinalFrayCharmAccessory = true;
			player.GetDamage(DamageClass.Melee) += 0.10f;
			player.GetDamage(DamageClass.Ranged) += 0.10f;
			player.GetDamage(DamageClass.Magic) += 0.10f;
			player.GetDamage(DamageClass.Summon) += 0.10f;
			player.GetAttackSpeed(DamageClass.Generic) += 0.06f;
			player.moveSpeed += 0.06f;
			player.statDefense += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 5)
				.AddIngredient(ModContent.ItemType<TrialThread>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class DowsingLens : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().DowsingLensAccessory = true;
			player.findTreasure = true;
			player.detectCreature = true;
			player.statDefense += 2;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ArchivistLens>(), 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 2)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 2)
				.AddTile(TileID.TinkerersWorkbench)
				.Register();
		}
	}
}
