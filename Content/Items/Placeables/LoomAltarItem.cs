using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Tiles;

namespace Veilward.Content.Items.Placeables
{
	public class LoomAltarItem : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = 99;
			Item.useTurn = true;
			Item.autoReuse = true;
			Item.useAnimation = 15;
			Item.useTime = 10;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.consumable = true;
			Item.createTile = ModContent.TileType<LoomAltar>();
			Item.placeStyle = 0;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}
	}
}
