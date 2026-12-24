using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Bosses;
using Veilward.Systems.Biomes;

namespace Veilward.Content.Items.Consumables
{
	public class GossamerLure : ModItem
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
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 1);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<MothlightMatron>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.BossAlreadyActive"), new Color(237, 205, 108));
				return false;
			}

			if (!player.InModBiome<GossamerReachBiome>())
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.LureNeedsBiome"), new Color(237, 205, 108));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnBoss(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnMothlightMatron);
				packet.Send();
			}

			return true;
		}

		private static void SpawnBoss(Player player)
		{
			int x = (int)player.Center.X;
			int y = (int)player.Center.Y - 220;
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), x, y, ModContent.NPCType<MothlightMatron>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 3)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddIngredient(ItemID.Cobweb, 1)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
