using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class HeraldsSeal : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetDamage(DamageClass.Melee) += 0.06f;
			player.GetDamage(DamageClass.Ranged) += 0.06f;
			player.GetDamage(DamageClass.Magic) += 0.06f;
			player.GetDamage(DamageClass.Summon) += 0.06f;
			player.GetAttackSpeed(DamageClass.Generic) += 0.08f;
			player.statDefense += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
