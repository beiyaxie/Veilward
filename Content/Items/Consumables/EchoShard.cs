using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.NPCs.Minibosses;
using Veilward.Systems.Biomes;

namespace Veilward.Content.Items.Consumables
{
	public class EchoShard : ModItem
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
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(silver: 80);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<FrayedEcho>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.MiniBossAlreadyActive"), new Color(214, 200, 244));
				return false;
			}

			if (!player.InModBiome<TapestryBiome>())
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.EchoShardNeedsTapestry"), new Color(214, 200, 244));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnEcho(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnFrayedEcho);
				packet.Send();
			}

			return true;
		}

		private static void SpawnEcho(Player player)
		{
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), (int)player.Center.X, (int)player.Center.Y - 200, ModContent.NPCType<FrayedEcho>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 3)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 3)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 2)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
