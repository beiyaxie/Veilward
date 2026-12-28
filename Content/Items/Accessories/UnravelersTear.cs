using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class UnravelersTear : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 40);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().UnravelersTear = true;
			player.GetDamage(DamageClass.Melee) += 0.10f;
			player.GetDamage(DamageClass.Ranged) += 0.10f;
			player.GetDamage(DamageClass.Magic) += 0.10f;
			player.GetDamage(DamageClass.Summon) += 0.10f;
			player.GetCritChance(DamageClass.Melee) += 6;
			player.GetCritChance(DamageClass.Ranged) += 6;
			player.GetCritChance(DamageClass.Magic) += 6;
			player.GetCritChance(DamageClass.Summon) += 6;
			player.statDefense += 6;
			player.statLifeMax2 += 20;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 6)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
