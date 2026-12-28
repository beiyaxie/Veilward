using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.NPCs.Enemies;
using Veilward.Content.Projectiles;
using Veilward.Systems.Events;

namespace Veilward.Content.NPCs.Bosses
{
	/// <summary>
	/// Calamity-inspired phase rule changes for three representative bosses (9AE/9AF):
	/// - H2 Spoolwyrm: splits off SpoolwyrmTwin at 50%; killing the split fractures 20% of boss max life.
	/// - PM5 Echo of the Unraveler: EchoMirage at 55% (and 30% if absent); while alive boss takes 50% less damage.
	/// - PM7 The Unraveler: below 30% a shrinking TapestryClosingField compresses the arena; attack cadence unchanged.
	/// </summary>
	public class BossRuleGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool SpoolwyrmSplitDone;
		public int EchoMirageWave;
		public bool UnravelerFieldStarted;

		public override GlobalNPC Clone(NPC from, NPC to)
		{
			BossRuleGlobalNPC source = from.GetGlobalNPC<BossRuleGlobalNPC>();
			return new BossRuleGlobalNPC
			{
				SpoolwyrmSplitDone = source.SpoolwyrmSplitDone,
				EchoMirageWave = source.EchoMirageWave,
				UnravelerFieldStarted = source.UnravelerFieldStarted
			};
		}

		public override void PostAI(NPC npc)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient || npc == null || !npc.active)
			{
				return;
			}
			if (npc.type == ModContent.NPCType<SpoolwyrmTwin>())
			{
				// Keep the split body's health visually identical to the main pool every tick.
				NPC main = null;
				for (int i = 0; i < Main.maxNPCs; i++)
				{
					NPC candidate = Main.npc[i];
					if (candidate != null && candidate.active && candidate.type == ModContent.NPCType<TheSpoolwyrm>() && candidate.life > 0)
					{
						main = candidate;
						break;
					}
				}
				if (main == null)
				{
					npc.active = false;
					npc.netUpdate = true;
				}
				else if (npc.life != main.life)
				{
					npc.life = main.life;
					npc.netUpdate = true;
				}
				return;
			}
			if (npc.type == ModContent.NPCType<TheSpoolwyrm>() && !SpoolwyrmSplitDone && npc.life <= npc.lifeMax * 0.5f)
			{
				SpoolwyrmSplitDone = true;
				SpawnSpoolwyrmTwin(npc);
			}
			else if (npc.type == ModContent.NPCType<EchoOfTheUnraveler>())
			{
				if (EchoMirageWave < 1 && npc.life <= npc.lifeMax * 0.55f)
				{
					EchoMirageWave = 1;
					SpawnEchoMirage(npc);
				}
				else if (EchoMirageWave < 2 && npc.life <= npc.lifeMax * 0.30f && !AnyEchoMirageAlive())
				{
					EchoMirageWave = 2;
					SpawnEchoMirage(npc);
				}
			}
			else if (npc.type == ModContent.NPCType<TheUnraveler>() && !UnravelerFieldStarted && npc.life <= npc.lifeMax * 0.30f)
			{
				UnravelerFieldStarted = true;
				SpawnClosingField(npc);
			}
		}

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
		{
			ApplyEchoMirageReduction(npc, ref modifiers);
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			ApplyEchoMirageReduction(npc, ref modifiers);
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
		{
			TransferSplitDamage(npc, hit, damageDone);
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
		{
			TransferSplitDamage(npc, hit, damageDone);
		}

		private static void TransferSplitDamage(NPC twin, NPC.HitInfo hit, int damageDone)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient || twin.type != ModContent.NPCType<SpoolwyrmTwin>() || damageDone <= 0)
			{
				return;
			}
			NPC main = null;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC candidate = Main.npc[i];
				if (candidate != null && candidate.active && candidate.type == ModContent.NPCType<TheSpoolwyrm>() && candidate.life > 0)
				{
					main = candidate;
					break;
				}
			}
			if (main == null)
			{
				twin.active = false;
				twin.netUpdate = true;
				return;
			}
			// Shared health pool: transfer the post-defense damage to the main body, bypassing a second defense pass.
			main.SimpleStrikeNPC(damageDone, hit.HitDirection, hit.Crit, 0f, hit.DamageType, false, 0f, true);
			if (main.life <= 0)
			{
				twin.life = 0;
				twin.active = false;
				twin.netUpdate = true;
			}
			else
			{
				twin.life = main.life;
				twin.netUpdate = true;
			}
		}

		private static void ApplyEchoMirageReduction(NPC npc, ref NPC.HitModifiers modifiers)
		{
			if (npc.type == ModContent.NPCType<EchoOfTheUnraveler>() && AnyEchoMirageAlive())
			{
				modifiers.FinalDamage *= 0.5f;
			}
		}

		private static bool AnyEchoMirageAlive()
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC other = Main.npc[i];
				if (other != null && other.active && other.life > 0 && other.type == ModContent.NPCType<EchoMirage>())
				{
					return true;
				}
			}
			return false;
		}

		private static void SpawnSpoolwyrmTwin(NPC boss)
		{
			Player target = FindPlayer(boss);
			float side = target != null && target.Center.X < boss.Center.X ? 1f : -1f;
			Vector2 spawn = boss.Center + new Vector2(side * 280f, -70f);
			int index = NPC.NewNPC(boss.GetSource_FromAI(), (int)spawn.X, (int)spawn.Y, ModContent.NPCType<SpoolwyrmTwin>());
			if (index >= 0 && index < Main.maxNPCs)
			{
				NPC twin = Main.npc[index];
				twin.lifeMax = boss.lifeMax;
				twin.life = boss.life;
				twin.defense = boss.defense;
				twin.damage = System.Math.Max(1, (int)(boss.damage * 0.75f));
				twin.netUpdate = true;
				if (Main.netMode == NetmodeID.Server)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
				}
			}
			Notify("Mods.Veilward.BossMechanics.SpoolwyrmSplit", new Color(255, 220, 150));
		}

		private static void SpawnEchoMirage(NPC boss)
		{
			Player target = FindPlayer(boss);
			float side = target != null && target.Center.X < boss.Center.X ? 1f : -1f;
			Vector2 spawn = boss.Center + new Vector2(side * 230f, -90f);
			int index = NPC.NewNPC(boss.GetSource_FromAI(), (int)spawn.X, (int)spawn.Y, ModContent.NPCType<EchoMirage>());
			if (index >= 0 && index < Main.maxNPCs)
			{
				NPC mirage = Main.npc[index];
				mirage.lifeMax = System.Math.Max(2500, (int)(boss.lifeMax * 0.10f));
				mirage.life = mirage.lifeMax;
				mirage.damage = System.Math.Max(1, (int)(boss.damage * 0.65f));
				mirage.netUpdate = true;
				if (Main.netMode == NetmodeID.Server)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
				}
			}
			Notify("Mods.Veilward.BossMechanics.EchoMirageSpawn", new Color(232, 170, 255));
		}

		private static void SpawnClosingField(NPC boss)
		{
			Player target = FindPlayer(boss);
			Vector2 center = boss.Center;
			WeftTrialSystem trial = ModContent.GetInstance<WeftTrialSystem>();
			if (trial.Active)
			{
				center = trial.ArenaCenter;
			}
			else if (target != null)
			{
				center = target.Center;
			}
			int type = ModContent.ProjectileType<TapestryClosingField>();
			bool exists = false;
			for (int i = 0; i < Main.maxProjectiles; i++)
			{
				Projectile projectile = Main.projectile[i];
				if (projectile != null && projectile.active && projectile.type == type)
				{
					exists = true;
					break;
				}
			}
			if (!exists)
			{
				Projectile.NewProjectile(boss.GetSource_FromAI(), center, Vector2.Zero, type, 0, 0f, -1,
					TapestryClosingField.ShrinkDurationTicks, TapestryClosingField.StartRadius, TapestryClosingField.EndRadius);
			}
			Notify("Mods.Veilward.BossMechanics.UnravelerClosing", new Color(214, 170, 255));
			// Explicit clarity: PM7 is the one boss whose final phase does NOT speed up attacks.
			Notify("Mods.Veilward.BossMechanics.UnravelerClosingClarity", new Color(255, 224, 150));
		}

		private static Player FindPlayer(NPC npc)
		{
			Player best = null;
			float bestDistance = float.MaxValue;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				Player player = Main.player[i];
				if (player == null || !player.active || player.dead)
				{
					continue;
				}
				float distance = Vector2.DistanceSquared(player.Center, npc.Center);
				if (distance < bestDistance)
				{
					bestDistance = distance;
					best = player;
				}
			}
			return best;
		}

		private static void Notify(string key, Color color)
		{
			if (Main.netMode == NetmodeID.Server)
			{
				ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color, -1);
			}
			else
			{
				Main.NewText(Language.GetTextValue(key), color);
			}
		}
	}
}
