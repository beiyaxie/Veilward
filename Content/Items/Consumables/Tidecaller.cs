using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Biomes;
using Veilward.Systems.Events;

namespace Veilward.Content.Items.Consumables
{
	public class Tidecaller : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 22;
			Item.height = 22;
			Item.maxStack = 20;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.UseSound = SoundID.Item2;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (ModContent.GetInstance<UnravelingTideSystem>().Active)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.UnravelingTide.AlreadyActive"), new Color(214, 170, 236));
				return false;
			}

			if (!player.InModBiome<UnwovenDepthsBiome>())
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.TidecallerNeedsBiome"), new Color(214, 170, 236));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				ModContent.GetInstance<UnravelingTideSystem>().StartTide();
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketStartUnravelingTide);
				packet.Send();
			}

			return true;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolwyrmScale>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
