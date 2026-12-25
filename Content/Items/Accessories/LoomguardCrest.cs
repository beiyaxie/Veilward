using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class LoomguardCrest : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 15);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.statDefense += 8;
			player.endurance += 0.06f;
			player.GetDamage(DamageClass.Melee) += 0.08f;
			player.GetDamage(DamageClass.Ranged) += 0.08f;
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetDamage(DamageClass.Summon) += 0.08f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
