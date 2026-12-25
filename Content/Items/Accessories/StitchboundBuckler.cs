using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class StitchboundBuckler : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.statDefense += 6;
			player.GetDamage(DamageClass.Melee) += 0.04f;
			player.GetDamage(DamageClass.Ranged) += 0.04f;
			player.GetDamage(DamageClass.Magic) += 0.04f;
			player.GetDamage(DamageClass.Summon) += 0.04f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StitchboundPlate>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
