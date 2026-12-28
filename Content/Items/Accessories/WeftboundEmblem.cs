using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class WeftboundEmblem : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().WeftboundEmblem = true;
			player.GetDamage(DamageClass.Melee) += 0.12f;
			player.GetDamage(DamageClass.Ranged) += 0.12f;
			player.GetDamage(DamageClass.Magic) += 0.12f;
			player.GetDamage(DamageClass.Summon) += 0.12f;
			player.statDefense += 6;
			player.moveSpeed += 0.10f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TrialThread>(), 15)
				.AddIngredient(ModContent.ItemType<LoomCore>(), 2)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
