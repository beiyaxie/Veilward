using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.NPCs.Minibosses;
using Veilward.Content.Tiles;

namespace Veilward.Content.Items.Consumables
{
	public class PrimeLoomKey : ModItem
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
			Item.value = Item.buyPrice(gold: 1);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<LoomguardPrime>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.MiniBossAlreadyActive"), new Color(255, 220, 180));
				return false;
			}

			if (!IsNearLoomAltar(player))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.PrimeLoomKeyNeedsAltar"), new Color(255, 220, 180));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnPrime(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnLoomguardPrime);
				packet.Send();
			}

			return true;
		}

		private static bool IsNearLoomAltar(Player player)
		{
			int centerX = (int)(player.Center.X / 16f);
			int centerY = (int)(player.Center.Y / 16f);
			int altarType = ModContent.TileType<LoomAltar>();

			for (int x = centerX - 60; x <= centerX + 60; x++)
			{
				for (int y = centerY - 45; y <= centerY + 45; y++)
				{
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == altarType)
					{
						return true;
					}
				}
			}
			return false;
		}

		private static void SpawnPrime(Player player)
		{
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), (int)player.Center.X, (int)player.Center.Y - 220, ModContent.NPCType<LoomguardPrime>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarWeft>(), 2)
				.AddIngredient(ModContent.ItemType<TapestryStoneItem>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
