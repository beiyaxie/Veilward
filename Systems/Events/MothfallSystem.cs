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
using Veilward.Content.Items.Materials;
using Veilward.Systems.Progression;

namespace Veilward.Systems.Events
{
	public class MothfallSystem : ModSystem
	{
		public const int DurationTicks = 60 * 60 * 3;
		public const int CooldownDayCount = 3;

		public bool Active { get; private set; }
		public int TimeLeft { get; private set; }
		public int CooldownDays { get; private set; }
		public bool Forced { get; private set; }

		private int _dayCounter;
		private int _lastAttemptNight = -1;
		private bool _wasDay;

		public override void OnWorldUnload()
		{
			Active = false;
			TimeLeft = 0;
			CooldownDays = 0;
			Forced = false;
			_dayCounter = 0;
			_lastAttemptNight = -1;
			_wasDay = false;
		}

		public override void SaveWorldData(TagCompound tag)
		{
			if (Active)
			{
				tag["mothfallActive"] = true;
			}
			if (TimeLeft > 0)
			{
				tag["mothfallTimeLeft"] = TimeLeft;
			}
			if (CooldownDays > 0)
			{
				tag["mothfallCooldownDays"] = CooldownDays;
			}
			if (Forced)
			{
				tag["mothfallForced"] = true;
			}
			if (_dayCounter > 0)
			{
				tag["mothfallDayCounter"] = _dayCounter;
			}
			if (_lastAttemptNight >= 0)
			{
				tag["mothfallLastAttemptNight"] = _lastAttemptNight;
			}
		}

		public override void LoadWorldData(TagCompound tag)
		{
			Active = tag.GetBool("mothfallActive");
			TimeLeft = tag.GetInt("mothfallTimeLeft");
			CooldownDays = tag.GetInt("mothfallCooldownDays");
			Forced = tag.GetBool("mothfallForced");
			_dayCounter = tag.GetInt("mothfallDayCounter");
			_lastAttemptNight = tag.ContainsKey("mothfallLastAttemptNight") ? tag.GetInt("mothfallLastAttemptNight") : -1;
		}

		public override void NetSend(BinaryWriter writer)
		{
			writer.Write((byte)(Active ? 1 : 0));
			writer.Write((ushort)Math.Clamp(TimeLeft, 0, ushort.MaxValue));
			writer.Write((ushort)Math.Clamp(CooldownDays, 0, ushort.MaxValue));
			writer.Write((byte)(Forced ? 1 : 0));
		}

		public override void NetReceive(BinaryReader reader)
		{
			Active = reader.ReadByte() != 0;
			TimeLeft = reader.ReadUInt16();
			CooldownDays = reader.ReadUInt16();
			Forced = reader.ReadByte() != 0;
		}

		public override void PostUpdateEverything()
		{
			if (Main.gameMenu || Main.netMode == NetmodeID.MultiplayerClient)
			{
				return;
			}

			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();

			bool isDay = Main.dayTime;
			if (isDay && !_wasDay)
			{
				_dayCounter++;
				if (CooldownDays > 0)
				{
					CooldownDays--;
				}
			}
			_wasDay = isDay;

			if (!config.EnableMothfall)
			{
				if (Active)
				{
					EndMothfall(silent: true);
				}
				return;
			}

			if (Active)
			{
				TimeLeft--;
				if (TimeLeft <= 0 || (!Forced && Main.dayTime))
				{
					EndMothfall();
				}
				return;
			}

			if (Main.dayTime || Main.time > 30)
			{
				return;
			}

			if (_lastAttemptNight == _dayCounter || !ModContent.GetInstance<VeilwardWorld>().DownedMothlightMatron || CooldownDays > 0)
			{
				return;
			}

			_lastAttemptNight = _dayCounter;
			float chance = Math.Clamp(config.MothfallChance, 0f, 1f);
			if (Main.rand.NextFloat() < chance)
			{
				StartMothfall();
			}
		}

		public void ForceStart()
		{
			if (Active)
			{
				return;
			}
			StartMothfall(forced: true);
		}

		public void ResetForTesting()
		{
			EndMothfall(silent: true);
			CooldownDays = 0;
			_dayCounter = 0;
			_lastAttemptNight = -1;
			_wasDay = false;
			SyncState();
		}

		private void StartMothfall(bool forced = false)
		{
			Active = true;
			Forced = forced;
			TimeLeft = DurationTicks;
			CooldownDays = CooldownDayCount;
			Notify("Mods.Veilward.Events.Mothfall.Start", new Color(237, 205, 108));
			SyncState();
		}

		private void EndMothfall(bool silent = false)
		{
			Active = false;
			Forced = false;
			TimeLeft = 0;
			if (!silent)
			{
				Notify("Mods.Veilward.Events.Mothfall.End", new Color(180, 220, 214));
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
					if (!world.MothfallCleared)
					{
						world.MarkMothfallCleared();
						int markerX = -1;
						int markerY = -1;
						for (int i = 0; i < Main.maxPlayers; i++)
						{
							Player player = Main.player[i];
							if (player == null || !player.active || player.dead)
							{
								continue;
							}
							if (markerX < 0)
							{
								markerX = (int)(player.Center.X / 16f);
								markerY = (int)(player.Center.Y / 16f);
							}
							Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<MothfallWing>(), 5);
							Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<MothlightDust>(), 3);
						}
						if (markerX > 0 && markerY > 0
							&& EventWorldMarkers.TryPlaceNear(EventMarkerKind.Mothfall, markerX, markerY, out int placedX, out int placedY))
						{
							world.MarkMothfallRelicPlaced(placedX, placedY);
						}
						Notify("Mods.Veilward.Events.Mothfall.FirstClearReward", new Color(255, 232, 160));
					}
				}
			}
			SyncState();
		}

		private void SyncState()
		{
			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.WorldData);
			}
		}

		private static void Notify(string key, Color color)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				Terraria.Chat.ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color, -1);
			}
			else
			{
				Main.NewText(Language.GetTextValue(key), color);
			}
		}
	}
}
