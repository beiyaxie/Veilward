using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Veilward.Configs;
using Veilward.Content.Items.Accessories;
using Veilward.Content.NPCs.Enemies;
using Veilward.Systems.Biomes;
using Veilward.Systems.Progression;

namespace Veilward.Systems.Events
{
	public class SilkstormSystem : ModSystem
	{
		public const int WaveCount = 3;
		public const int WaveDurationTicks = 60 * 60;
		public const int CooldownDayCount = 1;

		public bool Active { get; private set; }
		public int Wave { get; private set; }
		public int WaveTimeLeft { get; private set; }
		public int CooldownDays { get; private set; }

		private int _spawnTimer;
		private bool _wasDay;

		public override void OnWorldUnload()
		{
			Active = false;
			Wave = 0;
			WaveTimeLeft = 0;
			CooldownDays = 0;
			_spawnTimer = 0;
			_wasDay = false;
		}

		public override void SaveWorldData(TagCompound tag)
		{
			if (Active)
			{
				tag["silkstormActive"] = true;
			}
			if (Wave > 0)
			{
				tag["silkstormWave"] = Wave;
			}
			if (WaveTimeLeft > 0)
			{
				tag["silkstormWaveTimeLeft"] = WaveTimeLeft;
			}
			if (CooldownDays > 0)
			{
				tag["silkstormCooldownDays"] = CooldownDays;
			}
		}

		public override void LoadWorldData(TagCompound tag)
		{
			Active = tag.GetBool("silkstormActive");
			Wave = tag.GetInt("silkstormWave");
			WaveTimeLeft = tag.GetInt("silkstormWaveTimeLeft");
			CooldownDays = tag.GetInt("silkstormCooldownDays");
		}

		public override void NetSend(BinaryWriter writer)
		{
			writer.Write((byte)(Active ? 1 : 0));
			writer.Write((byte)Math.Clamp(Wave, 0, 255));
			writer.Write((ushort)Math.Clamp(WaveTimeLeft, 0, ushort.MaxValue));
			writer.Write((ushort)Math.Clamp(CooldownDays, 0, ushort.MaxValue));
		}

		public override void NetReceive(BinaryReader reader)
		{
			Active = reader.ReadByte() != 0;
			Wave = reader.ReadByte();
			WaveTimeLeft = reader.ReadUInt16();
			CooldownDays = reader.ReadUInt16();
		}

		public override void PostUpdateEverything()
		{
			if (Main.gameMenu || Main.netMode == NetmodeID.MultiplayerClient)
			{
				return;
			}

			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();

			bool isDay = Main.dayTime;
			if (isDay && !_wasDay && CooldownDays > 0)
			{
				CooldownDays--;
			}
			_wasDay = isDay;

			if (!config.EnableSilkstorm)
			{
				if (Active)
				{
					EndSilkstorm(silent: true);
				}
				return;
			}

			if (!Active)
			{
				return;
			}

			WaveTimeLeft--;
			_spawnTimer--;

			if (_spawnTimer <= 0)
			{
				_spawnTimer = 170;
				SpawnWaveEnemies();
			}

			if (WaveTimeLeft <= 0)
			{
				if (Wave < WaveCount)
				{
					Wave++;
					WaveTimeLeft = WaveDurationTicks;
					_spawnTimer = 50;
					Notify("Mods.Veilward.Events.Silkstorm.WaveStart", new Color(214, 176, 236), Wave, WaveCount);
					SyncState();
				}
				else
				{
					EndSilkstorm();
				}
			}
		}

		public void ForceStart()
		{
			if (!Active)
			{
				StartSilkstorm();
			}
		}

		public void ResetForTesting()
		{
			EndSilkstorm(silent: true);
			CooldownDays = 0;
			_spawnTimer = 0;
			_wasDay = false;
			SyncState();
		}

		public void SetWaveForTesting(int wave)
		{
			if (!Active)
			{
				return;
			}
			Wave = Math.Clamp(wave, 1, WaveCount);
			WaveTimeLeft = WaveDurationTicks;
			SyncState();
		}

		public void StartSilkstorm()
		{
			if (Active)
			{
				return;
			}

			Active = true;
			Wave = 1;
			WaveTimeLeft = WaveDurationTicks;
			CooldownDays = CooldownDayCount;
			_spawnTimer = 60;

			Notify("Mods.Veilward.Events.Silkstorm.Start", new Color(214, 176, 236));
			SyncState();
		}

		private void EndSilkstorm(bool silent = false)
		{
			Active = false;
			Wave = 0;
			WaveTimeLeft = 0;
			_spawnTimer = 0;

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.type == ModContent.NPCType<SilkstormNeedlewing>())
				{
					npc.active = false;
				}
			}

			if (!silent)
			{
				Notify("Mods.Veilward.Events.Silkstorm.End", new Color(214, 176, 236));
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
					if (!world.SilkstormCleared)
					{
						int markerX = -1;
						int markerY = -1;
						for (int i = 0; i < Main.maxPlayers; i++)
						{
							Player player = Main.player[i];
							if (player != null && player.active && !player.dead && markerX < 0)
							{
								markerX = (int)(player.Center.X / 16f);
								markerY = (int)(player.Center.Y / 16f);
							}
						}
						int placedX = markerX;
						int placedY = markerY;
						if (markerX > 0 && markerY > 0 && EventWorldMarkers.TryPlaceNear(EventMarkerKind.Silkstorm, markerX, markerY, out int px, out int py))
						{
							placedX = px;
							placedY = py;
						}
						world.MarkSilkstormCleared(placedX, placedY);
						for (int i = 0; i < Main.maxPlayers; i++)
						{
							Player player = Main.player[i];
							if (player != null && player.active && !player.dead)
							{
								Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<MatriarchPlume>(), 1);
							}
						}
						Notify("Mods.Veilward.Events.Silkstorm.FirstClearReward", new Color(255, 232, 160));
					}
				}
			}
			SyncState();
		}

		private void SpawnWaveEnemies()
		{
			int existing = 0;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				if (Main.npc[i] != null && Main.npc[i].active && Main.npc[i].type == ModContent.NPCType<SilkstormNeedlewing>())
				{
					existing++;
				}
			}

			int cap = 8 + Math.Min(4, Wave - 1) * 2;
			int toSpawn = Math.Min(2 + Wave, cap - existing);
			if (toSpawn <= 0)
			{
				return;
			}

			int spawned = 0;
			for (int i = 0; i < Main.maxPlayers && spawned < toSpawn; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead || !player.InModBiome<GossamerReachBiome>())
				{
					continue;
				}

				int countForPlayer = Math.Min(2, toSpawn - spawned);
				for (int n = 0; n < countForPlayer; n++)
				{
					float side = Main.rand.NextBool() ? 1f : -1f;
					Vector2 spawnPosition = player.Center + new Vector2(side * Main.rand.Next(320, 560), -Main.rand.Next(180, 320));
					if (Main.netMode != NetmodeID.SinglePlayer && spawned >= toSpawn)
					{
						break;
					}
					NPC.NewNPC(new EntitySource_WorldEvent(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<SilkstormNeedlewing>());
					spawned++;
				}
			}
		}

		private void SyncState()
		{
			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.WorldData);
			}
		}

		private static void Notify(string key, Color color, params object[] args)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				NetworkText text = args.Length == 0 ? NetworkText.FromKey(key) : NetworkText.FromKey(key, args);
				Terraria.Chat.ChatHelper.BroadcastChatMessage(text, color, -1);
			}
			else
			{
				string message = args.Length == 0 ? Language.GetTextValue(key) : Language.GetTextValue(key, args);
				Main.NewText(message, color);
			}
		}
	}
}
