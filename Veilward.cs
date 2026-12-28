using System.IO;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.NPCs.Minibosses;
using Veilward.Content.Tiles;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward
{
	public class Veilward : Mod
	{
		public const byte PacketSpawnMothlightMatron = 2;
		public const byte PacketSpawnNeedlefang = 3;
		public const byte PacketStartSilkstorm = 4;
		public const byte PacketSpawnLoomwarden = 5;
		public const byte PacketSpawnUnravelingHand = 6;
		public const byte PacketSpawnSpindleWraith = 7;
		public const byte PacketSpawnSpoolwyrm = 8;
		public const byte PacketSpawnFrayedChoir = 9;
		public const byte PacketSpawnStitchworkColossus = 10;
		public const byte PacketSpawnUnravelingHerald = 11;
		public const byte PacketSpawnStitchboundKnight = 12;
		public const byte PacketStartUnravelingTide = 13;
		public const byte PacketSpawnLoomguardAscendant = 14;
		public const byte PacketSpawnMothqueenAscendant = 15;
		public const byte PacketSpawnSpindleOfStars = 16;
		public const byte PacketSpawnFrayedOracle = 17;
		public const byte PacketSpawnEchoOfTheUnraveler = 18;
		public const byte PacketSpawnUnwovenKing = 19;
		public const byte PacketSpawnUnraveler = 20;
		public const byte PacketSpawnFrayedEcho = 21;
		public const byte PacketSpawnLoomguardPrime = 22;
		public const byte PacketStartLoomquake = 23;
		public const byte PacketStartWeftTrial = 24;

		public static ModKeybind FocusCommandKeybind;

		public override void Load()
		{
			FocusCommandKeybind = KeybindLoader.RegisterKeybind(this, "FocusCommand", Keys.G);
		}

		public override void Unload()
		{
			FocusCommandKeybind = null;
		}

		public override void PostSetupContent()
		{
			BossChecklistIntegration.Register(this);
		}

		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			byte packetType = reader.ReadByte();
			if (packetType == PacketSpawnMothlightMatron)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<MothlightMatron>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 220, ModContent.NPCType<MothlightMatron>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnNeedlefang)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheNeedlefang>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 160, ModContent.NPCType<TheNeedlefang>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketStartSilkstorm)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (!player.InModBiome<Systems.Biomes.GossamerReachBiome>())
				{
					return;
				}

				ModContent.GetInstance<Systems.Events.SilkstormSystem>().ForceStart();
			}
			else if (packetType == PacketSpawnLoomwarden)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<Loomwarden>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 180, ModContent.NPCType<Loomwarden>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnUnravelingHand)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheUnravelingHand>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 200, ModContent.NPCType<TheUnravelingHand>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnSpindleWraith)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<SpindleWraith>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 200, ModContent.NPCType<SpindleWraith>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnSpoolwyrm)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheSpoolwyrm>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 240, ModContent.NPCType<TheSpoolwyrm>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnFrayedChoir)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheFrayedChoir>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 240, ModContent.NPCType<TheFrayedChoir>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnStitchworkColossus)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<StitchworkColossus>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 240, ModContent.NPCType<StitchworkColossus>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnUnravelingHerald)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheUnravelingHerald>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 240, ModContent.NPCType<TheUnravelingHerald>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnStitchboundKnight)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<StitchboundKnight>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 200, ModContent.NPCType<StitchboundKnight>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketStartUnravelingTide)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				ModContent.GetInstance<UnravelingTideSystem>().ForceStart();
			}
			else if (packetType == PacketSpawnLoomguardAscendant)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<LoomguardAscendant>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 260, ModContent.NPCType<LoomguardAscendant>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnMothqueenAscendant)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<MothqueenAscendant>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 260, ModContent.NPCType<MothqueenAscendant>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnSpindleOfStars)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheSpindleOfStars>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 260, ModContent.NPCType<TheSpindleOfStars>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnFrayedOracle)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheFrayedOracle>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 260, ModContent.NPCType<TheFrayedOracle>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnEchoOfTheUnraveler)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<EchoOfTheUnraveler>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 260, ModContent.NPCType<EchoOfTheUnraveler>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnUnwovenKing)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheUnwovenKing>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 260, ModContent.NPCType<TheUnwovenKing>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnUnraveler)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<TheUnraveler>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 280, ModContent.NPCType<TheUnraveler>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnFrayedEcho)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<FrayedEcho>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 200, ModContent.NPCType<FrayedEcho>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketSpawnLoomguardPrime)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				if (NPC.AnyNPCs(ModContent.NPCType<LoomguardPrime>()))
				{
					return;
				}

				int npcIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)player.Center.X, (int)player.Center.Y - 220, ModContent.NPCType<LoomguardPrime>());
				if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, npcIndex);
				}
			}
			else if (packetType == PacketStartLoomquake)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}
				ModContent.GetInstance<LoomquakeSystem>().ForceStart();
			}
			else if (packetType == PacketStartWeftTrial)
			{
				if (Main.netMode != NetmodeID.Server)
				{
					return;
				}

				byte tier = reader.ReadByte();
				Player player = Main.player[whoAmI];
				if (player == null || !player.active || player.dead)
				{
					return;
				}

				WeftTrialSystem system = ModContent.GetInstance<WeftTrialSystem>();
				if (system.Active || tier < 1 || tier > WeftTrialSystem.TierCount)
				{
					return;
				}
				if (!ModContent.GetInstance<VeilwardWorld>().DownedLoomguardAscendant)
				{
					return;
				}
				if (tier > system.HighestClearedTier + 1)
				{
					return;
				}
				if (!LoomAltar.IsNear(player) && !GreatLoomCore.IsNear(player))
				{
					return;
				}

				system.StartTrial(tier, player.Center);
			}
		}
	}
}
