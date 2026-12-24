using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class SeveringThread : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 30;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 10;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<SeveringThreadProjectile>();
			Item.shootSpeed = 12f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnraveledKnot>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
