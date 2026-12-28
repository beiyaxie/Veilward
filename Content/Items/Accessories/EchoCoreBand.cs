using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Accessories
{
	public class EchoCoreBand : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().EchoCoreBand = true;
			player.GetDamage(DamageClass.Melee) += 0.08f;
			player.GetDamage(DamageClass.Ranged) += 0.08f;
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetDamage(DamageClass.Summon) += 0.08f;
			player.statDefense += 4;
			player.moveSpeed += 0.08f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<FrayedEchoCore>(), 1)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 4)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
