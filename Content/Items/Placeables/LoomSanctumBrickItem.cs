using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Tiles;

namespace Veilward.Content.Items.Placeables
{
	public class LoomSanctumBrickItem : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 999;
			Item.useTurn = true;
			Item.autoReuse = true;
			Item.useAnimation = 15;
			Item.useTime = 10;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.consumable = true;
			Item.createTile = ModContent.TileType<LoomSanctumBrick>();
			Item.placeStyle = 0;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(copper: 20);
		}
	}
}
