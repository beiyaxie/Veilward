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
	public class UnravelingTideSystem : ModSystem
	{
		public const int WaveCount = 5;
		public const int WaveDurationTicks = 60 * 45;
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
				tag["unravelingTideActive"] = true;
			}
			if (Wave > 0)
			{
				tag["unravelingTideWave"] = Wave;
			}
			if (WaveTimeLeft > 0)
			{
				tag["unravelingTideWaveTimeLeft"] = WaveTimeLeft;
			}
			if (CooldownDays > 0)
			{
				tag["unravelingTideCooldownDays"] = CooldownDays;
			}
		}

		public override void LoadWorldData(TagCompound tag)
		{
			Active = tag.GetBool("unravelingTideActive");
			Wave = tag.GetInt("unravelingTideWave");
			WaveTimeLeft = tag.GetInt("unravelingTideWaveTimeLeft");
			CooldownDays = tag.GetInt("unravelingTideCooldownDays");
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

			if (!config.EnableUnravelingTide)
			{
				if (Active)
				{
					EndTide(silent: true);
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
				_spawnTimer = 160;
				SpawnWaveEnemies();
			}

			if (WaveTimeLeft <= 0)
			{
				if (Wave < WaveCount)
				{
					Wave++;
					WaveTimeLeft = WaveDurationTicks;
					_spawnTimer = 45;
					Notify("Mods.Veilward.Events.UnravelingTide.WaveStart", new Color(214, 170, 236), Wave, WaveCount);
					SyncState();
				}
				else
				{
					EndTide();
				}
			}
		}

		public void ForceStart()
		{
			if (!Active)
			{
				StartTide();
			}
		}

		public void ResetForTesting()
		{
			EndTide(silent: true);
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

		public void StartTide()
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

			Notify("Mods.Veilward.Events.UnravelingTide.Start", new Color(214, 170, 236));
			SyncState();
		}

		private void EndTide(bool silent = false)
		{
			Active = false;
			Wave = 0;
			WaveTimeLeft = 0;
			_spawnTimer = 0;

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && IsTideEnemy(npc.type))
				{
					npc.active = false;
				}
			}

			if (!silent)
			{
				Notify("Mods.Veilward.Events.UnravelingTide.End", new Color(214, 170, 236));
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
					if (!world.UnravelingTideCleared)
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
						if (markerX > 0 && markerY > 0 && EventWorldMarkers.TryPlaceNear(EventMarkerKind.Tide, markerX, markerY, out int px, out int py))
						{
							placedX = px;
							placedY = py;
						}
						world.MarkUnravelingTideCleared(placedX, placedY);
						for (int i = 0; i < Main.maxPlayers; i++)
						{
							Player player = Main.player[i];
							if (player != null && player.active && !player.dead)
							{
								Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<StitchboundBuckler>(), 1);
							}
						}
						Notify("Mods.Veilward.Events.UnravelingTide.FirstClearReward", new Color(255, 232, 160));
					}
				}
			}
			SyncState();
		}

		private static bool IsTideEnemy(int type)
		{
			return type == ModContent.NPCType<TideFrayed>() ||
				type == ModContent.NPCType<TideSpool>() ||
				type == ModContent.NPCType<TideWeaver>() ||
				type == ModContent.NPCType<TideHerald>();
		}

		private void SpawnWaveEnemies()
		{
			int existing = 0;
			bool heraldAlive = false;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active)
				{
					continue;
				}
				if (npc.type == ModContent.NPCType<TideHerald>())
				{
					heraldAlive = true;
				}
				if (IsTideEnemy(npc.type))
				{
					existing++;
				}
			}

			int cap = 8 + Wave * 2;
			int toSpawn = Math.Min(2 + Wave, cap - existing);
			if (toSpawn <= 0)
			{
				return;
			}

			int spawned = 0;

			if (Wave >= WaveCount && !heraldAlive)
			{
				for (int i = 0; i < Main.maxPlayers; i++)
				{
					Player player = Main.player[i];
					if (player == null || !player.active || player.dead || !player.InModBiome<UnwovenDepthsBiome>())
					{
						continue;
					}
					Vector2 heraldPosition = player.Center + new Vector2(player.direction * -420f, -220f);
					NPC.NewNPC(new EntitySource_WorldEvent(), (int)heraldPosition.X, (int)heraldPosition.Y, ModContent.NPCType<TideHerald>());
					spawned++;
					break;
				}
			}

			for (int i = 0; i < Main.maxPlayers && spawned < toSpawn; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead || !player.InModBiome<UnwovenDepthsBiome>())
				{
					continue;
				}

				int countForPlayer = Math.Min(2, toSpawn - spawned);
				for (int n = 0; n < countForPlayer; n++)
				{
					float side = Main.rand.NextBool() ? 1f : -1f;
					Vector2 spawnPosition = player.Center + new Vector2(side * Main.rand.Next(320, 560), -Main.rand.Next(180, 320));

					int selector = (Wave + n) % 3;
					if (Wave <= 1)
					{
						selector = 0;
					}
					else if (Wave == 2)
					{
						selector = Math.Min(selector, 1);
					}

					int type = selector switch
					{
						0 => ModContent.NPCType<TideFrayed>(),
						1 => ModContent.NPCType<TideSpool>(),
						_ => ModContent.NPCType<TideWeaver>()
					};

					NPC.NewNPC(new EntitySource_WorldEvent(), (int)spawnPosition.X, (int)spawnPosition.Y, type);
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
