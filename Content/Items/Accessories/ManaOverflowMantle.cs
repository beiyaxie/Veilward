using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class ManaOverflowMantle : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 5);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().ManaOverflowMantle = true;
			player.statManaMax2 += 20;
			player.GetDamage(DamageClass.Magic) += 0.06f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 8)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 8)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
