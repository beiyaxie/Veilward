using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Body)]
	public class GossamerRobe : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 4;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 70);
		}

		public override void UpdateEquip(Player player)
		{
			player.statManaMax2 += 20;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			bool validHead = head.type == ModContent.ItemType<GossamerHood>() || head.type == ModContent.ItemType<GossamerCowl>();
			return validHead && body.type == Type && legs.type == ModContent.ItemType<GossamerLeggings>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.GossamerRobe.SetBonus");
			player.GetDamage(DamageClass.Magic) += 0.08f;
			player.GetDamage(DamageClass.Summon) += 0.08f;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothlightDust>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 5)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
