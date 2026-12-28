using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class LoomguardCounter : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 5);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().LoomguardCounter = true;
			player.statDefense += 6;
			player.GetDamage(DamageClass.Melee) += 0.03f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 8)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 6)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
