using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class LoomwardensThread : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 26;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<LoomThreadProjectile>();
			Item.shootSpeed = 10.5f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
