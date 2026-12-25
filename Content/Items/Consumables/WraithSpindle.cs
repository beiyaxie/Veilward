using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Bosses;

namespace Veilward.Content.Items.Consumables
{
	public class WraithSpindle : ModItem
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
			Item.value = Item.buyPrice(silver: 8);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<SpindleWraith>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.BossAlreadyActive"), new Color(180, 200, 240));
				return false;
			}

			if (!player.ZoneDirtLayerHeight && !player.ZoneRockLayerHeight)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WraithSpindleNeedsUnderground"), new Color(180, 200, 240));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnBoss(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnSpindleWraith);
				packet.Send();
			}

			return true;
		}

		private static void SpawnBoss(Player player)
		{
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), (int)player.Center.X, (int)player.Center.Y - 200, ModContent.NPCType<SpindleWraith>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnraveledKnot>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
