using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Items.Vanity;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Bosses
{
	[AutoloadBossHead]
	public class EchoOfTheUnraveler : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss3;
		}

		public override void SetDefaults()
		{
			NPC.width = 100;
			NPC.height = 112;
			NPC.aiStyle = -1;
			NPC.damage = 105;
			NPC.defense = 60;
			NPC.lifeMax = 620000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 80);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
		{
			NPC.lifeMax = (int)(NPC.lifeMax * balance * bossAdjustment);
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 4400f;
			if (!hasTarget)
			{
				NPC.velocity.Y -= 0.2f;
				NPC.velocity.X *= 0.97f;
				NPC.localAI[3]++;
				if (NPC.localAI[3] > 180f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					NPC.active = false;
					NPC.netUpdate = true;
				}
				return;
			}
			NPC.localAI[3] = 0f;

			float newPhase = NPC.life <= NPC.lifeMax * 0.55f ? 1f : 0f;
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 48; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(5.8f, 5.8f), 100, default, 1.5f);
						dust.noGravity = true;
					}
				}
			}

			int state = (int)NPC.ai[0];
			bool phaseTwo = NPC.ai[2] >= 1f;

			switch (state)
			{
				case 0:
					MoveHover(target, phaseTwo);
					NPC.ai[1]++;
					if (NPC.ai[1] >= (phaseTwo ? 26f : 40f))
					{
						ChooseNextAttack(phaseTwo);
					}
					break;

				case 1:
					HandleActionEcho(target, phaseTwo);
					break;

				case 2:
					HandleVolleyWindup(target, phaseTwo);
					break;

				case 3:
					HandleCrossRush(target, phaseTwo);
					break;

				case 4:
					HandleDelayedExplosion(target, phaseTwo);
					break;

				case 5:
					HandleContraction(target, phaseTwo);
					break;

				case 6:
					HandleVolleyActive(phaseTwo);
					break;

				case 7:
					HandleStagger();
					break;

				default:
					ResetToIdle();
					break;
			}

			NPC.spriteDirection = target.Center.X > NPC.Center.X ? 1 : -1;
		}

		private void ResetToIdle()
		{
			NPC.ai[0] = 0f;
			NPC.ai[1] = 0f;
			NPC.netUpdate = true;
		}

		private void MoveHover(Player target, bool phaseTwo)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f) * 22f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 290f, -80f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
			float maxSpeed = phaseTwo ? 8.8f : 6.8f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.075f);
		}

		private void ChooseNextAttack(bool phaseTwo)
		{
			int step = (int)NPC.ai[3];
			int attack;
			if (!phaseTwo)
			{
				attack = step % 4 switch
				{
					0 => 1,
					1 => 2,
					2 => 3,
					_ => 4
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 5,
					1 => 1,
					2 => 2,
					3 => 3,
					_ => 4
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private static Vector2 GetTrailStep(Player target)
		{
			Vector2 step = target.velocity * 15f;
			if (step.Length() > 220f)
			{
				step = step.SafeNormalize(Vector2.Zero) * 220f;
			}
			return step;
		}

		private void HandleActionEcho(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int windup = phaseTwo ? 44 : 54;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 step = GetTrailStep(target);
				for (int i = -1; i <= 1; i++)
				{
					Vector2 marker = target.Center + step * i;
					Vector2 offset = Main.rand.NextVector2Circular(24f, 24f);
					Dust dust = Dust.NewDustPerfect(marker + offset, DustID.GemAmethyst, offset * -0.04f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= windup && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<Projectiles.EchoBurstProjectile>();
				int damage = ScaleDamage(85);
				Vector2 step = GetTrailStep(target);
				for (int i = -1; i <= 1; i++)
				{
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + step * i, Vector2.Zero, type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleVolleyWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			int windup = phaseTwo ? 40 : 48;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 2; i++)
				{
					Vector2 offset = Main.rand.NextVector2Circular(36f, 36f);
					Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.PurpleTorch, offset * -0.05f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= windup)
			{
				NPC.localAI[1] = (target.Center - NPC.Center).ToRotation();
				NPC.ai[0] = 6f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleVolleyActive(bool phaseTwo)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.MultiplayerClient && (NPC.ai[1] == 1f || NPC.ai[1] == 22f))
			{
				int type = ModContent.ProjectileType<Projectiles.EchoBoltProjectile>();
				int damage = ScaleDamage(75);
				float baseAngle = NPC.localAI[1];
				float speed = NPC.ai[1] == 1f ? 11f : 12f;
				for (int i = -2; i <= 2; i++)
				{
					float angle = baseAngle + i * 0.16f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * speed, type, damage, 0f);
				}
			}

			if (NPC.ai[1] >= 44f)
			{
				ResetToIdle();
			}
		}

		private void HandleCrossRush(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			int windup = phaseTwo ? 36 : 42;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 2; i++)
				{
					float x = Main.rand.Next(-300, 301);
					Vector2 marker = target.Center + new Vector2(x, 0f);
					Dust dust = Dust.NewDustPerfect(marker, DustID.PurpleTorch, new Vector2(0f, -1.5f), 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= windup && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<Projectiles.EchoRushProjectile>();
				int damage = ScaleDamage(90);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + new Vector2(-520f, 0f), new Vector2(13f, 0f), type, damage, 0f);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + new Vector2(520f, 0f), new Vector2(-13f, 0f), type, damage, 0f);
				ResetToIdle();
			}
		}

		private void HandleDelayedExplosion(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 marker = target.Center;
				Vector2 offset = Main.rand.NextVector2Circular(30f, 30f);
				Dust dust = Dust.NewDustPerfect(marker + offset, DustID.PinkTorch, offset * -0.04f, 100, default, 1.1f);
				dust.noGravity = true;
			}

			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.EchoMarkProjectile>();
					int damage = ScaleDamage(95);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center, Vector2.Zero, type, damage, 0f);
					if (phaseTwo)
					{
						Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + new Vector2(170f, 0f), Vector2.Zero, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleContraction(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = -1; i <= 1; i += 2)
				{
					Vector2 marker = target.Center + new Vector2(i * 560f, Main.rand.Next(-60, 61));
					Dust dust = Dust.NewDustPerfect(marker, DustID.GemAmethyst, Vector2.Zero, 100, default, 1.15f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 60f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.EchoWallProjectile>();
					int damage = ScaleDamage(70);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + new Vector2(-560f, 0f), new Vector2(5.5f, 0f), type, damage, 0f);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center + new Vector2(560f, 0f), new Vector2(-5.5f, 0f), type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleStagger()
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 150f)
			{
				ResetToIdle();
			}
		}

		public override void PostAI()
		{
			NPC npc = NPC;
			if (Main.netMode == NetmodeID.Server)
			{
				return;
			}

			int state = (int)npc.ai[0];
			if (state != (int)npc.localAI[0])
			{
				npc.localAI[0] = state;
				if (state == 1 || state == 2 || state == 3 || state == 4 || state == 5 || state == 6)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
				else if (state == 7)
				{
					SoundEngine.PlaySound(SoundID.Roar, npc.Center);
				}
			}

			if (state == 0 || Main.rand.NextBool(2))
			{
				return;
			}

			int dustType = DustID.GemAmethyst;
			if (state == 2 || state == 6)
			{
				dustType = DustID.PurpleTorch;
			}
			else if (state == 5)
			{
				dustType = DustID.GoldCoin;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.9f, 100, default, 1.15f);
				dust.noGravity = true;
			}
		}

		private static Vector2 ClampMagnitude(Vector2 vector, float maxLength)
		{
			float lengthSquared = vector.LengthSquared();
			if (lengthSquared > maxLength * maxLength)
			{
				return vector * (maxLength / (float)Math.Sqrt(lengthSquared));
			}
			return vector;
		}

		private static int ScaleDamage(int baseDamage)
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

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EchoTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<EchoMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedEchoOfTheUnraveler;
			world.MarkEchoOfTheUnravelerDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<EchoingFray>(), amount);

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.EchoOfTheUnravelerDefeated"), new Color(214, 200, 244), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.EchoOfTheUnravelerDefeated"), new Color(214, 200, 244));
				}
			}
		}
	}
}
