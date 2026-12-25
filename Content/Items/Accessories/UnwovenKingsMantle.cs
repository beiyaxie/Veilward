using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class UnwovenKingsMantle : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 30);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetDamage(DamageClass.Melee) += 0.10f;
			player.GetDamage(DamageClass.Ranged) += 0.10f;
			player.GetDamage(DamageClass.Magic) += 0.10f;
			player.GetDamage(DamageClass.Summon) += 0.10f;
			player.statDefense += 10;
			player.endurance += 0.06f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
