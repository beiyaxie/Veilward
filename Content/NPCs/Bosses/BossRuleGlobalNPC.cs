using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Veilward.Content.NPCs.Enemies;
using Veilward.Content.Projectiles;
using Veilward.Systems.Events;

namespace Veilward.Content.NPCs.Bosses
{
	/// <summary>
	/// Phase rule changes for representative bosses:
	/// - H2 Spoolwyrm: splits into twin sharing one HP pool at 50% (9AE/9AF/9AG).
	/// - PM5 Echo of the Unraveler: EchoMirage at 55% (and 30% if absent); while alive boss takes 50% less damage.
	/// - PM7 The Unraveler: below 30% a shrinking TapestryClosingField compresses the arena; attack cadence unchanged.
	/// - H4 Stitchwork Colossus (9AL): 3 stitch cores at 50%; while alive boss takes 50% damage; breaking all staggers.
	/// - P4 The Unraveling Hand (9AL): below 50% left/right weak hand swaps every 8s; weak side +30%, wrong side -25%.
	/// - H3 Frayed Choir (9AL): 12s note check at 50%; break 3 notes to interrupt and stagger, failure bursts notes.
	/// - PM1 Loomguard Ascendant (9AM): below 50% periodic golden verdict pillars with 1s telegraph.
	/// - PM4 Frayed Oracle (9AM): below 50% periodic predicted mirror strike with 1.2s telegraph.
	/// - H5 Unraveling Herald (9AM): below 50% periodic left/right tide crossfire with a vertical dodge lane.
	/// </summary>
	public class BossRuleGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool SpoolwyrmSplitDone;
		public int EchoMirageWave;
		public bool UnravelerFieldStarted;
		public bool H4CoresSpawned;
		public bool H4CoresBroken;
		public bool H4BrokenWindow;
		public bool HandWeakActive;
		public int HandWeakSide = 1;
		public int HandWeakTimer;
		public bool ChoirNotesSpawned;
		public bool ChoirNotesDone;
		public bool ChoirWeakWindow;
		public int ChoirNoteTimer;
		public bool Pm1RuleActive;
		public int Pm1RuleTimer;
		public bool Pm4RuleActive;
		public int Pm4RuleTimer;
		public bool H5RuleActive;
		public int H5RuleTimer;

		public override GlobalNPC Clone(NPC from, NPC to)
		{
			BossRuleGlobalNPC source = from.GetGlobalNPC<BossRuleGlobalNPC>();
			return new BossRuleGlobalNPC
			{
				SpoolwyrmSplitDone = source.SpoolwyrmSplitDone,
				EchoMirageWave = source.EchoMirageWave,
				UnravelerFieldStarted = source.UnravelerFieldStarted,
				H4CoresSpawned = source.H4CoresSpawned,
				H4CoresBroken = source.H4CoresBroken,
				H4BrokenWindow = source.H4BrokenWindow,
				HandWeakActive = source.HandWeakActive,
				HandWeakSide = source.HandWeakSide,
				HandWeakTimer = source.HandWeakTimer,
				ChoirNotesSpawned = source.ChoirNotesSpawned,
				ChoirNotesDone = source.ChoirNotesDone,
				ChoirWeakWindow = source.ChoirWeakWindow,
				ChoirNoteTimer = source.ChoirNoteTimer,
				Pm1RuleActive = source.Pm1RuleActive,
				Pm1RuleTimer = source.Pm1RuleTimer,
				Pm4RuleActive = source.Pm4RuleActive,
				Pm4RuleTimer = source.Pm4RuleTimer,
				H5RuleActive = source.H5RuleActive,
				H5RuleTimer = source.H5RuleTimer
			};
		}

		public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
		{
			bitWriter.WriteBit(H4CoresSpawned);
			bitWriter.WriteBit(H4CoresBroken);
			bitWriter.WriteBit(H4BrokenWindow);
			bitWriter.WriteBit(HandWeakActive);
			bitWriter.WriteBit(HandWeakSide > 0);
			bitWriter.WriteBit(ChoirNotesSpawned);
			bitWriter.WriteBit(ChoirNotesDone);
			bitWriter.WriteBit(ChoirWeakWindow);
			bitWriter.WriteBit(Pm1RuleActive);
			bitWriter.WriteBit(Pm4RuleActive);
			bitWriter.WriteBit(H5RuleActive);
		}

		public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
		{
			H4CoresSpawned = bitReader.ReadBit();
			H4CoresBroken = bitReader.ReadBit();
			H4BrokenWindow = bitReader.ReadBit();
			HandWeakActive = bitReader.ReadBit();
			HandWeakSide = bitReader.ReadBit() ? 1 : -1;
			ChoirNotesSpawned = bitReader.ReadBit();
			ChoirNotesDone = bitReader.ReadBit();
			ChoirWeakWindow = bitReader.ReadBit();
			Pm1RuleActive = bitReader.ReadBit();
			Pm4RuleActive = bitReader.ReadBit();
			H5RuleActive = bitReader.ReadBit();
		}

		public override void PostAI(NPC npc)
		{
			if (Main.netMode == NetmodeID.MultiplayerClient || npc == null || !npc.active)
			{
				return;
			}
			if (npc.type == ModContent.NPCType<StitchCore>())
			{
				if (!AnyNPCEntityAlive(ModContent.NPCType<StitchworkColossus>()))
				{
					npc.active = false;
					npc.netUpdate = true;
				}
				return;
			}
			if (npc.type == ModContent.NPCType<ChoirNote>())
			{
				if (!AnyNPCEntityAlive(ModContent.NPCType<TheFrayedChoir>()))
				{
					npc.active = false;
					npc.netUpdate = true;
				}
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
			else if (npc.type == ModContent.NPCType<StitchworkColossus>() && npc.life > 0)
			{
				if (H4CoresBroken && H4BrokenWindow && npc.ai[0] != 7f)
				{
					H4BrokenWindow = false;
					npc.netUpdate = true;
				}
				if (!H4CoresSpawned && npc.life <= npc.lifeMax * 0.50f)
				{
					H4CoresSpawned = true;
					SpawnStitchCores(npc);
					npc.netUpdate = true;
				}
				else if (H4CoresSpawned && !H4CoresBroken && !AnyNPCEntityAlive(ModContent.NPCType<StitchCore>()))
				{
					H4CoresBroken = true;
					H4BrokenWindow = true;
					StaggerBoss(npc);
					Notify("Mods.Veilward.BossMechanics.H4CoresBroken", new Color(255, 224, 150));
				}
			}
			else if (npc.type == ModContent.NPCType<TheUnravelingHand>() && npc.life > 0)
			{
				if (!HandWeakActive && npc.life <= npc.lifeMax * 0.50f)
				{
					HandWeakActive = true;
					HandWeakSide = Main.rand.NextBool(2) ? 1 : -1;
					HandWeakTimer = 8 * 60;
					npc.netUpdate = true;
					Notify("Mods.Veilward.BossMechanics.HandWeakStart", new Color(255, 214, 150));
				}
				if (HandWeakActive)
				{
					if (!Main.dedServ && Main.rand.NextBool(3))
					{
						Vector2 weakPoint = npc.Center + new Vector2(HandWeakSide * npc.width * 0.38f, Main.rand.NextFloat(-20f, 20f));
						Dust dust = Dust.NewDustPerfect(weakPoint, DustID.GemTopaz, new Vector2(-HandWeakSide * 0.4f, Main.rand.NextFloat(-0.4f, 0.4f)), 100, default, 1.15f);
						dust.noGravity = true;
					}
					if (HandWeakTimer > 0)
					{
						HandWeakTimer--;
					}
					if (HandWeakTimer <= 0)
					{
						HandWeakSide = -HandWeakSide;
						HandWeakTimer = 8 * 60;
						npc.netUpdate = true;
					}
				}
			}
			else if (npc.type == ModContent.NPCType<TheFrayedChoir>() && npc.life > 0)
			{
				if (ChoirWeakWindow && npc.ai[0] != 7f)
				{
					ChoirWeakWindow = false;
					npc.netUpdate = true;
				}
				if (!ChoirNotesSpawned && npc.life <= npc.lifeMax * 0.50f)
				{
					ChoirNotesSpawned = true;
					ChoirNotesDone = false;
					ChoirWeakWindow = false;
					ChoirNoteTimer = 12 * 60;
					SpawnChoirNotes(npc);
					npc.netUpdate = true;
				}
				else if (ChoirNotesSpawned && !ChoirNotesDone)
				{
					if (!AnyNPCEntityAlive(ModContent.NPCType<ChoirNote>()))
					{
						ChoirNotesDone = true;
						ChoirWeakWindow = true;
						StaggerBoss(npc);
						Notify("Mods.Veilward.BossMechanics.ChoirInterrupted", new Color(214, 170, 255));
					}
					else if (ChoirNoteTimer > 0)
					{
						ChoirNoteTimer--;
						if (ChoirNoteTimer <= 0)
						{
							ChoirNotesDone = true;
							ChoirWeakWindow = false;
							PunishChoir(npc);
							npc.netUpdate = true;
							Notify("Mods.Veilward.BossMechanics.ChoirBacklash", new Color(255, 140, 170));
						}
					}
				}
			}
			else if (npc.type == ModContent.NPCType<LoomguardAscendant>() && npc.life > 0)
			{
				if (!Pm1RuleActive && npc.life <= npc.lifeMax * 0.50f)
				{
					Pm1RuleActive = true;
					Pm1RuleTimer = 9 * 60;
					SpawnPm1Pillars(npc);
					npc.netUpdate = true;
					Notify("Mods.Veilward.BossMechanics.Pm1RuleStart", new Color(255, 224, 150));
				}
				else if (Pm1RuleActive)
				{
					if (Pm1RuleTimer > 0)
					{
						Pm1RuleTimer--;
					}
					if (Pm1RuleTimer <= 0)
					{
						Pm1RuleTimer = 9 * 60;
						SpawnPm1Pillars(npc);
					}
				}
			}
			else if (npc.type == ModContent.NPCType<TheFrayedOracle>() && npc.life > 0)
			{
				if (!Pm4RuleActive && npc.life <= npc.lifeMax * 0.50f)
				{
					Pm4RuleActive = true;
					Pm4RuleTimer = 10 * 60;
					SpawnPm4MirrorMark(npc);
					npc.netUpdate = true;
					Notify("Mods.Veilward.BossMechanics.Pm4RuleStart", new Color(255, 170, 220));
				}
				else if (Pm4RuleActive)
				{
					if (Pm4RuleTimer > 0)
					{
						Pm4RuleTimer--;
					}
					if (Pm4RuleTimer <= 0)
					{
						Pm4RuleTimer = 10 * 60;
						SpawnPm4MirrorMark(npc);
					}
				}
			}
			else if (npc.type == ModContent.NPCType<TheUnravelingHerald>() && npc.life > 0)
			{
				if (!H5RuleActive && npc.life <= npc.lifeMax * 0.50f)
				{
					H5RuleActive = true;
					H5RuleTimer = 10 * 60;
					SpawnH5TideCross(npc);
					npc.netUpdate = true;
					Notify("Mods.Veilward.BossMechanics.H5RuleStart", new Color(214, 170, 255));
				}
				else if (H5RuleActive)
				{
					if (H5RuleTimer > 0)
					{
						H5RuleTimer--;
					}
					if (H5RuleTimer <= 0)
					{
						H5RuleTimer = 10 * 60;
						SpawnH5TideCross(npc);
					}
				}
			}
		}

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
		{
			ApplyEchoMirageReduction(npc, ref modifiers);
			ApplyRuleHitModifiers(npc, player.Center.X, ref modifiers);
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			ApplyEchoMirageReduction(npc, ref modifiers);
			ApplyRuleHitModifiers(npc, projectile.Center.X, ref modifiers);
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

		private static void ApplyRuleHitModifiers(NPC npc, float sourceX, ref NPC.HitModifiers modifiers)
		{
			BossRuleGlobalNPC rule = npc.GetGlobalNPC<BossRuleGlobalNPC>();
			if (npc.type == ModContent.NPCType<StitchworkColossus>())
			{
				if (rule.H4CoresSpawned && !rule.H4CoresBroken && AnyNPCEntityAlive(ModContent.NPCType<StitchCore>()))
				{
					modifiers.FinalDamage *= 0.5f;
				}
				else if (rule.H4BrokenWindow && npc.ai[0] == 7f)
				{
					modifiers.FinalDamage *= 1.5f;
				}
			}
			else if (npc.type == ModContent.NPCType<TheUnravelingHand>() && rule.HandWeakActive)
			{
				bool fromLeft = sourceX < npc.Center.X;
				bool weakLeft = rule.HandWeakSide < 0;
				modifiers.FinalDamage *= fromLeft == weakLeft ? 1.30f : 0.75f;
			}
			else if (npc.type == ModContent.NPCType<TheFrayedChoir>() && rule.ChoirWeakWindow && npc.ai[0] == 7f)
			{
				modifiers.FinalDamage *= 1.5f;
			}
		}

		private static bool AnyNPCEntityAlive(int npcType)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc != null && npc.active && npc.life > 0 && npc.type == npcType)
				{
					return true;
				}
			}
			return false;
		}

		private static void StaggerBoss(NPC boss)
		{
			boss.ai[0] = 7f;
			boss.ai[1] = 0f;
			boss.netUpdate = true;
		}

		private static void SpawnStitchCores(NPC boss)
		{
			int coreCount = 3;
			for (int i = 0; i < coreCount; i++)
			{
				float angle = i * MathHelper.TwoPi / coreCount;
				Vector2 spawn = boss.Center + angle.ToRotationVector2() * 138f;
				int index = NPC.NewNPC(boss.GetSource_FromAI(), (int)spawn.X, (int)spawn.Y, ModContent.NPCType<StitchCore>());
				if (index >= 0 && index < Main.maxNPCs)
				{
					NPC core = Main.npc[index];
					core.ai[0] = angle;
					core.ai[1] = 0f;
					core.ai[2] = 0f;
					core.ai[3] = 0f;
					core.lifeMax = System.Math.Max(700, (int)(boss.lifeMax * 0.05f));
					core.life = core.lifeMax;
					core.damage = 0;
					core.netUpdate = true;
					if (Main.netMode == NetmodeID.Server)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
					}
				}
			}
			Notify("Mods.Veilward.BossMechanics.H4CoresSpawn", new Color(255, 224, 150));
		}

		private static void SpawnChoirNotes(NPC boss)
		{
			int noteCount = 3;
			for (int i = 0; i < noteCount; i++)
			{
				float angle = i * MathHelper.TwoPi / noteCount;
				Vector2 spawn = boss.Center + angle.ToRotationVector2() * 160f;
				int index = NPC.NewNPC(boss.GetSource_FromAI(), (int)spawn.X, (int)spawn.Y, ModContent.NPCType<ChoirNote>());
				if (index >= 0 && index < Main.maxNPCs)
				{
					NPC note = Main.npc[index];
					note.ai[0] = angle;
					note.ai[1] = 0f;
					note.ai[2] = 0f;
					note.ai[3] = 0f;
					note.lifeMax = System.Math.Max(650, (int)(boss.lifeMax * 0.045f));
					note.life = note.lifeMax;
					note.damage = 0;
					note.netUpdate = true;
					if (Main.netMode == NetmodeID.Server)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
					}
				}
			}
			Notify("Mods.Veilward.BossMechanics.ChoirNotesSpawn", new Color(214, 170, 255));
		}

		private static void PunishChoir(NPC boss)
		{
			int projectileType = ModContent.ProjectileType<ChoirNoteProjectile>();
			int damage = System.Math.Max(1, (int)(boss.damage * 0.75f));
			float offset = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < 12; i++)
			{
				float angle = offset + MathHelper.TwoPi * i / 12f;
				Projectile.NewProjectile(boss.GetSource_FromAI(), boss.Center, angle.ToRotationVector2() * 6.5f, projectileType, damage, 0f);
			}
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC note = Main.npc[i];
				if (note != null && note.active && note.type == ModContent.NPCType<ChoirNote>())
				{
					note.active = false;
					note.netUpdate = true;
				}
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

		private static int ScaleRuleDamage(int baseDamage)
		{
			if (Main.masterMode)
			{
				return baseDamage * 3;
			}
			if (Main.expertMode)
			{
				return baseDamage * 2;
			}
			return baseDamage;
		}

		private static void SpawnPm1Pillars(NPC boss)
		{
			Player target = FindPlayer(boss);
			if (target == null)
			{
				return;
			}
			int type = ModContent.ProjectileType<RuleStrikeProjectile>();
			int damage = ScaleRuleDamage(58);
			Vector2 first = target.Center;
			Vector2 second = target.Center + target.velocity * 14f;
			if (Vector2.DistanceSquared(second, first) < 70f * 70f)
			{
				second = first + new Vector2(target.direction * 150f, 0f);
			}
			Projectile.NewProjectile(boss.GetSource_FromAI(), first, Vector2.Zero, type, damage, 0f, 255, 60f, 78f, 0f);
			Projectile.NewProjectile(boss.GetSource_FromAI(), second, Vector2.Zero, type, damage, 0f, 255, 60f, 78f, 0f);
		}

		private static void SpawnPm4MirrorMark(NPC boss)
		{
			Player target = FindPlayer(boss);
			if (target == null)
			{
				return;
			}
			int type = ModContent.ProjectileType<RuleStrikeProjectile>();
			int damage = ScaleRuleDamage(50);
			Vector2 lead = target.velocity * 16f;
			if (lead.Length() > 220f)
			{
				lead = lead.SafeNormalize(Vector2.Zero) * 220f;
			}
			Vector2 point = target.Center + lead;
			Projectile.NewProjectile(boss.GetSource_FromAI(), point, Vector2.Zero, type, damage, 0f, 255, 72f, 96f, 1f);
		}

		private static void SpawnH5TideCross(NPC boss)
		{
			Player target = FindPlayer(boss);
			if (target == null)
			{
				return;
			}
			int type = ModContent.ProjectileType<HeraldTideProjectile>();
			int damage = ScaleRuleDamage(42);
			Vector2 leftSpawn = target.Center + new Vector2(-560f, 0f);
			Vector2 rightSpawn = target.Center + new Vector2(560f, 0f);
			Projectile.NewProjectile(boss.GetSource_FromAI(), leftSpawn, new Vector2(8.2f, 0f), type, damage, 0f);
			Projectile.NewProjectile(boss.GetSource_FromAI(), rightSpawn, new Vector2(-8.2f, 0f), type, damage, 0f);
			if (!Main.dedServ)
			{
				for (int i = 0; i < 8; i++)
				{
					Vector2 offset = Main.rand.NextVector2Circular(26f, 26f);
					Dust leftDust = Dust.NewDustPerfect(leftSpawn + offset, DustID.GemAmethyst, Vector2.Zero, 100, default, 1.1f);
					leftDust.noGravity = true;
					Dust rightDust = Dust.NewDustPerfect(rightSpawn + offset, DustID.GemAmethyst, Vector2.Zero, 100, default, 1.1f);
					rightDust.noGravity = true;
				}
			}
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
