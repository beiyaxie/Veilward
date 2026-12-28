using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class WardensLoomblade : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 46;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.damage = 34;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 5.5f;
			Item.scale = 1.2f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
			Item.shoot = ModContent.ProjectileType<VeilPolishCrescent>();
			Item.shootSpeed = 11f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
