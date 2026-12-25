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
	public class StitchworkIdol : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 26;
			Item.height = 26;
			Item.maxStack = 20;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.UseSound = SoundID.Item2;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1, silver: 50);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<StitchworkColossus>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.BossAlreadyActive"), new Color(230, 210, 180));
				return false;
			}

			if (!player.InModBiome<UnwovenDepthsBiome>())
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.StitchworkIdolNeedsBiome"), new Color(230, 210, 180));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnBoss(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnStitchworkColossus);
				packet.Send();
			}

			return true;
		}

		private static void SpawnBoss(Player player)
		{
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), (int)player.Center.X, (int)player.Center.Y - 240, ModContent.NPCType<StitchworkColossus>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 8)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
