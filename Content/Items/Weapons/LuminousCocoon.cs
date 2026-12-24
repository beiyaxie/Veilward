using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class LuminousCocoon : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 18;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 10;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<LuminousCocoonProjectile>();
			Item.shootSpeed = 7.5f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 60);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothlightDust>(), 1)
				.AddIngredient(ModContent.ItemType<Veilbloom>(), 2)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
