using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class MothlightCharm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.accessory = true;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 80);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().MothlightCharm = true;
			player.statLifeMax2 += 20;
			player.statDefense += 2;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothlightDust>(), 1)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
