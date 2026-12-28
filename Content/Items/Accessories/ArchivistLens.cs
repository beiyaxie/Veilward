using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Accessories
{
	public class ArchivistLens : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.accessory = true;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<AccessoryPolishPlayer>().ArchivistLens = true;
			player.statManaMax2 += 20;
			player.GetCritChance(DamageClass.Magic) += 4;
			player.statDefense += 2;
		}
	}
}
