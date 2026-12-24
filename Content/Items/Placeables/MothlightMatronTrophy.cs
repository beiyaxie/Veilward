using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Tiles;

namespace Veilward.Content.Items.Placeables
{
	public class MothlightMatronTrophy : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.maxStack = 99;
			Item.useTurn = true;
			Item.autoReuse = true;
			Item.useAnimation = 15;
			Item.useTime = 10;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.consumable = true;
			Item.createTile = ModContent.TileType<MothlightMatronTrophyTile>();
			Item.placeStyle = 0;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
		}
	}
}
