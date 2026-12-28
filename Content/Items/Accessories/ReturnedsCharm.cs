using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Accessories
{
	public class ReturnedsCharm : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 5);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().ReturnedsCharm = true;
			player.GetDamage(DamageClass.Melee) += 0.06f;
			player.GetDamage(DamageClass.Ranged) += 0.06f;
			player.GetDamage(DamageClass.Magic) += 0.06f;
			player.GetDamage(DamageClass.Summon) += 0.06f;
			player.statDefense += 6;
			player.statLifeMax2 += 20;
			player.lifeRegen += 2;
		}
	}
}
