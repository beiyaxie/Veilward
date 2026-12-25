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
	public class TheSpindleOfStars : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss1;
		}

		public override void SetDefaults()
		{
			NPC.width = 112;
			NPC.height = 112;
			NPC.aiStyle = -1;
			NPC.damage = 95;
			NPC.defense = 50;
			NPC.lifeMax = 380000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 60);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 4000f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.30f ? 2f : (NPC.life <= NPC.lifeMax * 0.65f ? 1f : 0f);
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 44; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemSapphire, Main.rand.NextVector2Circular(5.4f, 5.4f), 100, default, 1.5f);
						dust.noGravity = true;
					}
				}
			}

			int state = (int)NPC.ai[0];
			int phase = (int)NPC.ai[2];
			NPC.rotation += 0.012f;

			switch (state)
			{
				case 0:
					MoveHover(target, phase);
					NPC.ai[1]++;
					int idleTicks = phase == 0 ? 42 : (phase == 1 ? 30 : 22);
					if (NPC.ai[1] >= idleTicks)
					{
						ChooseNextAttack(phase);
					}
					break;

				case 1:
					HandleRotatingWindup(target, phase);
					break;

				case 2:
					HandleOrbit(phase);
					break;

				case 3:
					HandleHomingStars(phase);
					break;

				case 4:
					HandleConvergence(target, phase);
					break;

				case 6:
					HandleRotatingActive(phase);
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

		private void MoveHover(Player target, int phase)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f) * 22f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 290f, -80f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
			float maxSpeed = phase == 0 ? 6.5f : (phase == 1 ? 8.2f : 9.6f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.075f);
		}

		private void ChooseNextAttack(int phase)
		{
			int step = (int)NPC.ai[3];
			int attack;
			if (phase == 0)
			{
				attack = step % 4 switch
				{
					0 => 1,
					1 => 2,
					2 => 1,
					_ => 3
				};
			}
			else if (phase == 1)
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 2,
					2 => 3,
					3 => 1,
					_ => 2
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 4,
					1 => 1,
					2 => 2,
					3 => 3,
					_ => 1
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleRotatingWindup(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 54 : (phase == 1 ? 48 : 42);

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 4; i++)
				{
					float angle = Main.GlobalTimeWrappedHourly * 3f + i * MathHelper.PiOver2;
					Vector2 offset = angle.ToRotationVector2() * 62f;
					Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.GemSapphire, offset.SafeNormalize(Vector2.Zero) * 1.5f, 100, default, 1.1f);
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

		private void HandleRotatingActive(int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int step = (int)NPC.ai[3];
			float direction = step % 2 == 0 ? 1f : -1f;
			float angle = NPC.localAI[1] + NPC.ai[1] * 0.02f * direction;

			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % 10f == 0f)
			{
				int type = ModContent.ProjectileType<Projectiles.StarBeamProjectile>();
				int damage = ScaleDamage(75);
				for (int i = 0; i < 4; i++)
				{
					float armAngle = angle + i * MathHelper.PiOver2;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, armAngle.ToRotationVector2() * 12f, type, damage, 0f);
				}
			}

			if (NPC.ai[1] >= 180f)
			{
				ResetToIdle();
			}
		}

		private void HandleOrbit(int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.StarOrbitProjectile>();
					int damage = ScaleDamage(65);
					for (int ring = 0; ring < 2; ring++)
					{
						float radius = ring == 0 ? 170f : 255f;
						float speed = ring == 0 ? 0.03f : -0.022f;
						for (int i = 0; i < 4; i++)
						{
							float startAngle = i * MathHelper.PiOver2 + ring * 0.7f + NPC.ai[3] * 0.3f;
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, type, damage, 0f, 255, startAngle, radius, speed);
						}
					}
				}
				ResetToIdle();
			}
		}

		private void HandleHomingStars(int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 4; i++)
				{
					float angle = MathHelper.TwoPi * i / 4f + NPC.ai[3] * 0.4f;
					Vector2 marker = NPC.Center + angle.ToRotationVector2() * 70f;
					Dust dust = Dust.NewDustPerfect(marker, DustID.GemSapphire, angle.ToRotationVector2() * 1.5f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 42f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.StarHomingProjectile>();
					int damage = ScaleDamage(60);
					int count = phase == 0 ? 4 : (phase == 1 ? 5 : 6);
					for (int i = 0; i < count; i++)
					{
						float angle = MathHelper.TwoPi * i / count + NPC.ai[3] * 0.4f;
						Vector2 spawn = NPC.Center + angle.ToRotationVector2() * 54f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, angle.ToRotationVector2() * 2.8f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleConvergence(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			const int count = 16;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 center = target.Center;
				Dust core = Dust.NewDustPerfect(center, DustID.GemSapphire, Vector2.Zero, 100, default, 1.2f);
				core.noGravity = true;
				for (int i = 0; i < count; i++)
				{
					if (i >= 6 && i <= 9)
					{
						continue;
					}
					float angle = MathHelper.TwoPi * i / count + NPC.ai[3] * 0.14f;
					Vector2 origin = center + angle.ToRotationVector2() * 560f;
					Dust dust = Dust.NewDustPerfect(origin, DustID.GemAmethyst, Vector2.Zero, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 72f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.StarBeamProjectile>();
					int damage = ScaleDamage(95);
					Vector2 aim = target.Center;
					for (int i = 0; i < count; i++)
					{
						if (i >= 6 && i <= 9)
						{
							continue;
						}
						float angle = MathHelper.TwoPi * i / count + NPC.ai[3] * 0.14f;
						Vector2 origin = aim + angle.ToRotationVector2() * 560f;
						Vector2 velocity = (aim - origin).SafeNormalize(Vector2.UnitX) * 12f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), origin, velocity, type, damage, 0f);
					}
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
				if (state == 1 || state == 2 || state == 3 || state == 4 || state == 6)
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

			int dustType = DustID.GemSapphire;
			if (state == 2 || state == 6)
			{
				dustType = DustID.PurpleTorch;
			}
			else if (state == 3)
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarspindleTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarspindleMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedSpindleOfStars;
			world.MarkSpindleOfStarsDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<StarSpindleCore>(), amount);

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.SpindleOfStarsDefeated"), new Color(180, 214, 255), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.SpindleOfStarsDefeated"), new Color(180, 214, 255));
				}
			}
		}
	}
}
