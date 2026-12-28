using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class MothlightBlade : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 40;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.damage = 17;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 3.5f;
			Item.scale = 1f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 60);
			Item.shoot = ModContent.ProjectileType<VeilPolishCrescent>();
			Item.shootSpeed = 9f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothlightDust>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
