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
	public class SilkLure : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 20;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.UseSound = SoundID.Item2;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(silver: 2);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (ModContent.GetInstance<SilkstormSystem>().Active)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.Silkstorm.AlreadyActive"), new Color(214, 176, 236));
				return false;
			}

			if (!player.InModBiome<GossamerReachBiome>())
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.SilkLureNeedsBiome"), new Color(214, 176, 236));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				ModContent.GetInstance<SilkstormSystem>().StartSilkstorm();
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketStartSilkstorm);
				packet.Send();
			}

			return true;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 5)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
