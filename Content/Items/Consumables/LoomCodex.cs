using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Systems.Progression;

namespace Veilward.Content.Items.Consumables
{
	public class LoomCodex : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 24;
			Item.maxStack = 1;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.UseSound = SoundID.Item4;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI == Main.myPlayer)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Items.LoomCodex.ReadMessage"), new Color(190, 170, 235));
				Main.NewText(Language.GetTextValue(VeilwardGuide.GetProgressionHintKey()), new Color(255, 232, 160));
				Main.NewText(Language.GetTextValue(VeilwardGuide.GetPreparationHintKey()), new Color(170, 225, 245));
			}
			return true;
		}
	}
}
