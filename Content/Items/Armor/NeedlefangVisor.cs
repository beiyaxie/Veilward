using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Head)]
	public class NeedlefangVisor : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.defense = 3;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 80);
			Item.DamageType = DamageClass.Ranged;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetCritChance(DamageClass.Ranged) += 4;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
