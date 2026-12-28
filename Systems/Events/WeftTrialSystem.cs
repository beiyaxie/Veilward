using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Veilward.Configs;
using Veilward.Content.Items.Accessories;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.Tiles;

namespace Veilward.Systems.Events
{
	public class WeftTrialSystem : ModSystem
	{
		public const int TierCount = 5;
		public const float ArenaRadius = 4200f;
		private const int InitialSpawnDelay = 45;
		private const int BetweenBossDelay = 120;

		public bool Active { get; private set; }
		public int Tier { get; private set; }
		public int Step { get; private set; }
		public int HighestClearedTier { get; private set; }
		public int NextTier => Math.Min(TierCount, HighestClearedTier + 1);
		public Vector2 ArenaCenter => _arenaCenter;

		private readonly int[] _bestTicks = new int[TierCount + 1];
		private Vector2 _arenaCenter;
		private int[] _sequence = Array.Empty<int>();
		private int _currentNpcIndex = -1;
		private int _elapsedTicks;
		private int _spawnDelay;

		public int GetBestTicks(int tier)
		{
			if (tier < 1 || tier > TierCount)
			{
				return 0;
			}
			return _bestTicks[tier];
		}

		public bool HasCleared(int tier)
		{
			return tier >= 1 && tier <= HighestClearedTier;
		}

		public static bool IsTrialEcho(NPC npc)
		{
			return npc != null && npc.GetGlobalNPC<TrialEchoGlobalNPC>().IsTrialEcho;
		}

		public override void OnWorldUnload()
		{
			Active = false;
			Tier = 0;
			Step = 0;
			HighestClearedTier = 0;
			Array.Clear(_bestTicks, 0, _bestTicks.Length);
			_sequence = Array.Empty<int>();
			_currentNpcIndex = -1;
			_elapsedTicks = 0;
			_spawnDelay = 0;
		}

		public override void SaveWorldData(TagCompound tag)
		{
			if (HighestClearedTier > 0)
			{
				tag["weftTrialsHighestCleared"] = HighestClearedTier;
			}
			for (int tier = 1; tier <= TierCount; tier++)
			{
				if (_bestTicks[tier] > 0)
				{
					tag["weftTrialsBest" + tier] = _bestTicks[tier];
				}
			}
		}

		public override void LoadWorldData(TagCompound tag)
		{
			HighestClearedTier = Math.Clamp(tag.GetInt("weftTrialsHighestCleared"), 0, TierCount);
			for (int tier = 1; tier <= TierCount; tier++)
			{
				_bestTicks[tier] = tag.GetInt("weftTrialsBest" + tier);
			}
		}

		public override void NetSend(BinaryWriter writer)
		{
			writer.Write((byte)Math.Clamp(HighestClearedTier, 0, TierCount));
			for (int tier = 1; tier <= TierCount; tier++)
			{
				writer.Write(_bestTicks[tier]);
			}
		}

		public override void NetReceive(BinaryReader reader)
		{
			HighestClearedTier = Math.Clamp((int)reader.ReadByte(), 0, TierCount);
			for (int tier = 1; tier <= TierCount; tier++)
			{
				_bestTicks[tier] = reader.ReadInt32();
			}
		}

		public override void PostUpdateEverything()
		{
			if (Main.gameMenu || Main.netMode == NetmodeID.MultiplayerClient)
			{
				return;
			}

			if (!Active)
			{
				return;
			}

			VeilwardServerConfig config = ModContent.GetInstance<VeilwardServerConfig>();
			if (!config.EnableWeftTrials)
			{
				EndTrial(silent: true);
				return;
			}

			if (_sequence == null || _sequence.Length == 0 || Step < 0 || Step >= _sequence.Length)
			{
				EndTrial(silent: true);
				return;
			}

			if (!HasAlivePlayerInArena())
			{
				Notify("Mods.Veilward.Events.WeftTrials.FailLeft", new Color(214, 170, 236));
				EndTrial(silent: true);
				return;
			}

			_elapsedTicks++;

			if (_spawnDelay > 0)
			{
				_spawnDelay--;
				if (_spawnDelay == 0)
				{
					SpawnStepBoss();
				}
				return;
			}

			if (_currentNpcIndex < 0 || _currentNpcIndex >= Main.maxNPCs)
			{
				AdvanceStep();
				return;
			}

			NPC current = Main.npc[_currentNpcIndex];
			if (current == null || !current.active || current.life <= 0)
			{
				AdvanceStep();
			}
		}

		public void ResetForTesting()
		{
			if (Active)
			{
				EndTrial(silent: true);
			}
			Tier = 0;
			Step = 0;
			HighestClearedTier = 0;
			Array.Clear(_bestTicks, 0, _bestTicks.Length);
			_sequence = Array.Empty<int>();
			_currentNpcIndex = -1;
			_elapsedTicks = 0;
			_spawnDelay = 0;
			SyncState();
		}

		public void ForceStart(int tier)
		{
			if (Active)
			{
				return;
			}

			Player anchorPlayer = null;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (player != null && player.active && !player.dead)
				{
					anchorPlayer = player;
					break;
				}
			}

			if (anchorPlayer == null)
			{
				return;
			}

			StartTrial(tier, anchorPlayer.Center);
		}

		public void StartTrial(int tier, Vector2 arenaCenter)
		{
			if (Active || tier < 1 || tier > TierCount)
			{
				return;
			}

			if (!ModContent.GetInstance<VeilwardServerConfig>().EnableWeftTrials)
			{
				return;
			}

			int[] sequence = GetTierBosses(tier);
			if (sequence.Length == 0)
			{
				return;
			}

			Active = true;
			Tier = tier;
			Step = 0;
			_sequence = sequence;
			_arenaCenter = ResolveArenaCenter(arenaCenter);
			_elapsedTicks = 0;
			_spawnDelay = InitialSpawnDelay;
			_currentNpcIndex = -1;

			Notify("Mods.Veilward.Events.WeftTrials.Start", new Color(180, 230, 230), tier);
			SyncState();
		}

		private static Vector2 ResolveArenaCenter(Vector2 requested)
		{
			int tileX = (int)(requested.X / 16f);
			int tileY = (int)(requested.Y / 16f);
			int coreType = ModContent.TileType<GreatLoomCore>();

			for (int x = tileX - 60; x <= tileX + 60; x++)
			{
				for (int y = tileY - 45; y <= tileY + 45; y++)
				{
					if (!WorldGen.InWorld(x, y))
					{
						continue;
					}
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == coreType)
					{
						return new Vector2((x + 1) * 16f, (y + 1) * 16f);
					}
				}
			}

			return requested;
		}

		private void AdvanceStep()
		{
			int cleared = Step + 1;
			int total = _sequence.Length;
			Step++;
			_currentNpcIndex = -1;
			CleanupArenaEnemies();

			if (Step >= total)
			{
				CompleteTrial();
				return;
			}

			_spawnDelay = BetweenBossDelay;
			Notify("Mods.Veilward.Events.WeftTrials.StepCleared", new Color(180, 230, 230), cleared, total);
			SyncState();
		}

		private void SpawnStepBoss()
		{
			if (!Active || Step < 0 || Step >= _sequence.Length)
			{
				return;
			}

			// Echoes use the real boss classes so phase transitions, finale phase and the six
			// signature moves from BossSpectacleGlobalNPC all apply inside Weft Trials as well.
			int npcType = _sequence[Step];
			Vector2 spawnPosition = _arenaCenter + new Vector2(0f, -300f);
			int index = NPC.NewNPC(new EntitySource_WorldEvent(), (int)spawnPosition.X, (int)spawnPosition.Y, npcType);
			if (index < 0 || index >= Main.maxNPCs)
			{
				EndTrial(silent: true);
				return;
			}

			NPC boss = Main.npc[index];
			float healthMultiplier = GetHealthMultiplier(Tier);
			boss.lifeMax = Math.Max(1, (int)(boss.lifeMax * healthMultiplier));
			boss.life = boss.lifeMax;
			boss.value = 0;
			boss.netUpdate = true;
			boss.GetGlobalNPC<TrialEchoGlobalNPC>().IsTrialEcho = true;

			_currentNpcIndex = index;

			if (Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
			}

			Notify("Mods.Veilward.Events.WeftTrials.BossSpawn", new Color(214, 200, 244), Lang.GetNPCNameValue(npcType));
		}

		private void CompleteTrial()
		{
			int completedTier = Tier;
			int runTicks = _elapsedTicks;
			bool firstClear = HighestClearedTier < completedTier;
			int previousBest = _bestTicks[completedTier];

			if (previousBest <= 0 || runTicks < previousBest)
			{
				_bestTicks[completedTier] = runTicks;
			}

			if (completedTier > HighestClearedTier)
			{
				HighestClearedTier = completedTier;
			}

			RewardPlayers(completedTier, firstClear);

			Notify("Mods.Veilward.Events.WeftTrials.Complete", new Color(255, 232, 160), completedTier, FormatTime(runTicks), FormatTime(_bestTicks[completedTier]));
			if (firstClear)
			{
				Notify("Mods.Veilward.Events.WeftTrials.FirstClear", new Color(255, 232, 160));
			}

			Active = false;
			Tier = 0;
			Step = 0;
			_sequence = Array.Empty<int>();
			_currentNpcIndex = -1;
			_spawnDelay = 0;
			CleanupArenaEnemies();
			SyncState();
		}

		private void RewardPlayers(int completedTier, bool firstClear)
		{
			float radiusSquared = ArenaRadius * ArenaRadius;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead)
				{
					continue;
				}
				if (Vector2.DistanceSquared(player.Center, _arenaCenter) > radiusSquared)
				{
					continue;
				}

				int trialThreadCount = firstClear ? 2 + completedTier : 1;
				Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<TrialThread>(), trialThreadCount);
				Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<StarWeft>(), firstClear ? 2 : 1);

				if (firstClear)
				{
					Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<QuakeThread>(), 1);
				}

				if (firstClear && completedTier == TierCount)
				{
					Item.NewItem(new EntitySource_WorldEvent(), player.getRect(), ModContent.ItemType<WeftboundEmblem>(), 1);
				}
			}
		}

		private void EndTrial(bool silent = false)
		{
			Active = false;
			Tier = 0;
			Step = 0;
			_sequence = Array.Empty<int>();
			_currentNpcIndex = -1;
			_spawnDelay = 0;
			CleanupArenaEnemies();

			if (!silent)
			{
				Notify("Mods.Veilward.Events.WeftTrials.FailLeft", new Color(214, 170, 236));
			}
			SyncState();
		}

		private void CleanupArenaEnemies()
		{
			float radiusSquared = ArenaRadius * ArenaRadius;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.friendly || npc.townNPC)
				{
					continue;
				}
				if (Vector2.DistanceSquared(npc.Center, _arenaCenter) > radiusSquared)
				{
					continue;
				}
				npc.active = false;
				npc.netUpdate = true;
			}
		}

		private bool HasAlivePlayerInArena()
		{
			float radiusSquared = ArenaRadius * ArenaRadius;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead)
				{
					continue;
				}
				if (Vector2.DistanceSquared(player.Center, _arenaCenter) <= radiusSquared)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Ladder pressure comes from the selected boss tier, their real phase/finale behavior and
		/// this monotonic health multiplier (55% -> 56% -> 58% -> 62% -> 68%), not from adding more echo bosses.
		/// </summary>
		public static float GetHealthMultiplier(int tier)
		{
			return tier switch
			{
				1 => 0.55f,
				2 => 0.56f,
				3 => 0.58f,
				4 => 0.62f,
				_ => 0.68f
			};
		}

		public static int[] GetTierBosses(int tier)
		{
			return tier switch
			{
				1 => new[]
				{
					ModContent.NPCType<MothlightMatron>(),
					ModContent.NPCType<TheNeedlefang>(),
					ModContent.NPCType<Loomwarden>()
				},
				2 => new[]
				{
					ModContent.NPCType<SpindleWraith>(),
					ModContent.NPCType<TheSpoolwyrm>(),
					ModContent.NPCType<TheFrayedChoir>()
				},
				3 => new[]
				{
					ModContent.NPCType<StitchworkColossus>(),
					ModContent.NPCType<TheUnravelingHerald>(),
					ModContent.NPCType<LoomguardAscendant>()
				},
				4 => new[]
				{
					ModContent.NPCType<MothqueenAscendant>(),
					ModContent.NPCType<TheSpindleOfStars>(),
					ModContent.NPCType<TheFrayedOracle>()
				},
				5 => new[]
				{
					ModContent.NPCType<EchoOfTheUnraveler>(),
					ModContent.NPCType<TheUnwovenKing>(),
					ModContent.NPCType<TheUnraveler>()
				},
				_ => Array.Empty<int>()
			};
		}

		public static string FormatTime(int ticks)
		{
			int totalSeconds = Math.Max(0, ticks / 60);
			return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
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
				ChatHelper.BroadcastChatMessage(text, color, -1);
			}
			else
			{
				string message = args.Length == 0 ? Language.GetTextValue(key) : Language.GetTextValue(key, args);
				Main.NewText(message, color);
			}
		}
	}
}
