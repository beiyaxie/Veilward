using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items
{
	public class TestWeaveWand : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 16;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 6;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<TestWeaveBolt>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 20);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ItemID.Wood, 15)
				.AddIngredient(ItemID.Gel, 5)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
