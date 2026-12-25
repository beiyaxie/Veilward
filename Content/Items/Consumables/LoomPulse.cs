using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Biomes;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.Items.Consumables
{
	public class LoomPulse : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = 20;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.UseSound = SoundID.Item2;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (ModContent.GetInstance<LoomquakeSystem>().Active)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.Loomquake.AlreadyActive"), new Color(180, 230, 230));
				return false;
			}

			if (!ModContent.GetInstance<VeilwardWorld>().DownedSpindleOfStars)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.LoomPulseNeedsSpindle"), new Color(180, 230, 230));
				return false;
			}

			if (!player.InModBiome<TapestryBiome>())
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.LoomPulseNeedsTapestry"), new Color(180, 230, 230));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				ModContent.GetInstance<LoomquakeSystem>().StartLoomquake();
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketStartLoomquake);
				packet.Send();
			}

			return true;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarSpindleCore>(), 1)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 5)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
