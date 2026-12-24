using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class WardensWarp : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 28;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 12;
			Item.knockBack = 3.5f;
			Item.shoot = ModContent.ProjectileType<WardensWarpProjectile>();
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
