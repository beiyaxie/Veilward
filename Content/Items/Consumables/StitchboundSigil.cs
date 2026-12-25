using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Minibosses;
using Veilward.Systems.Biomes;

namespace Veilward.Content.Items.Consumables
{
	public class StitchboundSigil : ModItem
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
			Item.value = Item.buyPrice(silver: 60);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			if (NPC.AnyNPCs(ModContent.NPCType<StitchboundKnight>()))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.MiniBossAlreadyActive"), new Color(210, 180, 240));
				return false;
			}

			if (!player.InModBiome<UnwovenDepthsBiome>())
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.StitchboundSigilNeedsBiome"), new Color(210, 180, 240));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				SpawnKnight(player);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketSpawnStitchboundKnight);
				packet.Send();
			}

			return true;
		}

		private static void SpawnKnight(Player player)
		{
			NPC.NewNPC(player.GetSource_ItemUse(player.HeldItem), (int)player.Center.X, (int)player.Center.Y - 200, ModContent.NPCType<StitchboundKnight>());
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 3)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 2)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
