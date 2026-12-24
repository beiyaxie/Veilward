using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Weapons
{
	public class HandOfSeverance : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 50;
			Item.height = 50;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 34;
			Item.useTime = 34;
			Item.autoReuse = true;
			Item.damage = 42;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 6.5f;
			Item.scale = 1.3f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnraveledKnot>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
