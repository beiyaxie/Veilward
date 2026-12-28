using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class HuntersSigil : ModItem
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
			player.GetModPlayer<AccessoryPolishPlayer>().HuntersSigil = true;
			player.GetDamage(DamageClass.Ranged) += 0.04f;
			player.GetCritChance(DamageClass.Ranged) += 4;
			player.moveSpeed += 0.04f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SilkstormSpool>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 6)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 8)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
