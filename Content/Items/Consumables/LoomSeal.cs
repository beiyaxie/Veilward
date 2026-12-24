using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.Tiles;

namespace Veilward.Content.Items.Consumables
{
	public class LoomSeal : ModItem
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
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(silver: 3);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<Loomwarden>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.BossAlreadyActive"), new Color(237, 205, 108));
				return false;
			}

			if (!IsNearLoomAltar(player))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.LoomSealNeedsAltar"), new Color(237, 205, 108));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnBoss(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnLoomwarden);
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
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), (int)player.Center.X, (int)player.Center.Y - 180, ModContent.NPCType<Loomwarden>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
