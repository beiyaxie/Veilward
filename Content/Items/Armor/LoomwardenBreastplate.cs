using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Body)]
	public class LoomwardenBreastplate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 10;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 1, silver: 50);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Melee) += 0.04f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			return head.type == ModContent.ItemType<LoomwardenHelm>() && body.type == Type && legs.type == ModContent.ItemType<LoomwardenGreaves>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.LoomwardenBreastplate.SetBonus");
			player.statDefense += 6;
			player.endurance += 0.05f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 4)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
