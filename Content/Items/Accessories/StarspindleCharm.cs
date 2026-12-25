using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class StarspindleCharm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 20);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetDamage(DamageClass.Magic) += 0.10f;
			player.GetCritChance(DamageClass.Magic) += 6;
			player.statManaMax2 += 20;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarSpindleCore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
