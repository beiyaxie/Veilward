using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class UnravelingRay : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 22;
			Item.useTime = 22;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 32;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 14;
			Item.knockBack = 3.5f;
			Item.shoot = ModContent.ProjectileType<UnravelingRayProjectile>();
			Item.shootSpeed = 15f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnraveledKnot>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
