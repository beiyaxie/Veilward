using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.Tiles;
using Veilward.Systems.Progression;

namespace Veilward.Content.Items.Consumables
{
	public class UnwovenCrown : ModItem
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
			Item.value = Item.buyPrice(gold: 10);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<TheUnwovenKing>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.BossAlreadyActive"), new Color(255, 200, 150));
				return false;
			}

			if (!ModContent.GetInstance<VeilwardWorld>().DownedEchoOfTheUnraveler)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.UnwovenCrownNeedsEcho"), new Color(255, 200, 150));
				return false;
			}

			if (!IsNearLoomAltar(player) && !GreatLoomCore.IsNear(player))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.UnwovenCrownNeedsAltar"), new Color(255, 200, 150));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnBoss(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnUnwovenKing);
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

		private static void SpawnBoss(Player player)
		{
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), (int)player.Center.X, (int)player.Center.Y - 260, ModContent.NPCType<TheUnwovenKing>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<EchoingFray>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
