using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Systems.UI;

namespace Veilward.Content.Items
{
	public class TestOathTablet : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.UseSound = SoundID.Item4;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 10);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI == Main.myPlayer)
			{
				ModContent.GetInstance<VeilwardUISystem>().ToggleOathPanel();
			}
			return true;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.Wood, 10)
				.AddIngredient(ItemID.Gel, 3)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
