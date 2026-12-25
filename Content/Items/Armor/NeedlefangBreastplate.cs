using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Body)]
	public class NeedlefangBreastplate : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.defense = 7;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 1);
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Melee) += 0.04f;
			player.GetDamage(DamageClass.Ranged) += 0.04f;
		}

		public override bool IsArmorSet(Item head, Item body, Item legs)
		{
			bool validHead = head.type == ModContent.ItemType<NeedlefangMask>() || head.type == ModContent.ItemType<NeedlefangVisor>();
			return validHead && body.type == Type && legs.type == ModContent.ItemType<NeedlefangGreaves>();
		}

		public override void UpdateArmorSet(Player player)
		{
			player.setBonus = Language.GetTextValue("Mods.Veilward.Items.NeedlefangBreastplate.SetBonus");
			player.GetCritChance(DamageClass.Melee) += 6;
			player.GetCritChance(DamageClass.Ranged) += 6;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 4)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
