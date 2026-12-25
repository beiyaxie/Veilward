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
	public class TheUnraveler : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss3;
		}

		public override void SetDefaults()
		{
			NPC.width = 116;
			NPC.height = 126;
			NPC.aiStyle = -1;
			NPC.damage = 130;
			NPC.defense = 75;
			NPC.lifeMax = 1600000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 150);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 4800f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.15f ? 3f : (NPC.life <= NPC.lifeMax * 0.40f ? 2f : (NPC.life <= NPC.lifeMax * 0.70f ? 1f : 0f));
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 56; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemAmethyst, Main.rand.NextVector2Circular(6.4f, 6.4f), 100, default, 1.6f);
						dust.noGravity = true;
					}
				}
			}

			int state = (int)NPC.ai[0];
			int phase = (int)NPC.ai[2];

			switch (state)
			{
				case 0:
					MoveHover(target, phase);
					NPC.ai[1]++;
					int[] idleTicks = new int[] { 40, 30, 24, 18 };
					if (NPC.ai[1] >= idleTicks[Math.Clamp(phase, 0, 3)])
					{
						ChooseNextAttack(phase);
					}
					break;

				case 1:
					HandleFateLines(target, phase);
					break;

				case 2:
					HandleFateEcho(phase);
					break;

				case 3:
					HandleCoreSpinWindup(target, phase);
					break;

				case 4:
					HandleEndOfTapestry(target, phase);
					break;

				case 6:
					HandleCoreSpinActive(phase);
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
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2f) * 22f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 310f, -80f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
			float maxSpeed = phase == 0 ? 7f : (phase == 1 ? 8.5f : (phase == 2 ? 9.5f : 10.5f));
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
					_ => 2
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
			else if (phase == 2)
			{
				attack = step % 5 switch
				{
					0 => 3,
					1 => 1,
					2 => 2,
					3 => 3,
					_ => 1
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

		private static float[] GetFateLineAngles()
		{
			return new float[]
			{
				0f,
				MathHelper.Pi,
				MathHelper.PiOver2,
				-MathHelper.PiOver2,
				MathHelper.PiOver4,
				-3f * MathHelper.PiOver4,
				3f * MathHelper.PiOver4,
				-MathHelper.PiOver4
			};
		}

		private void HandleFateLines(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 54 : (phase == 1 ? 50 : (phase == 2 ? 46 : 42));

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				float[] angles = GetFateLineAngles();
				for (int i = 0; i < angles.Length; i++)
				{
					Vector2 dir = angles[i].ToRotationVector2();
					for (int d = 50; d <= 230; d += 90)
					{
						Vector2 marker = target.Center + dir * d;
						Dust dust = Dust.NewDustPerfect(marker, DustID.GemAmethyst, Vector2.Zero, 100, default, 1.05f);
						dust.noGravity = true;
					}
				}
			}

			if (NPC.ai[1] >= windup && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<Projectiles.UnravelerBeamProjectile>();
				int damage = ScaleDamage(110);
				float[] angles = GetFateLineAngles();
				for (int i = 0; i < angles.Length; i++)
				{
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center, angles[i].ToRotationVector2() * 14f, type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleFateEcho(int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int windup = phase == 0 ? 60 : (phase == 1 ? 54 : (phase == 2 ? 48 : 44));

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 6; i++)
				{
					float angle = MathHelper.TwoPi * i / 6f + NPC.ai[3] * 0.3f;
					Vector2 marker = NPC.Center + angle.ToRotationVector2() * 70f;
					Dust dust = Dust.NewDustPerfect(marker, DustID.PurpleTorch, angle.ToRotationVector2() * 1.5f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= windup)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.UnravelerEchoProjectile>();
					int damage = ScaleDamage(100);
					for (int i = 0; i < 6; i++)
					{
						float angle = MathHelper.TwoPi * i / 6f + NPC.ai[3] * 0.3f;
						Vector2 spawn = NPC.Center + angle.ToRotationVector2() * 54f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, angle.ToRotationVector2() * 2.6f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleCoreSpinWindup(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			int windup = phase <= 1 ? 60 : 54;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 4; i++)
				{
					float angle = Main.GlobalTimeWrappedHourly * 3f + i * MathHelper.PiOver2;
					Vector2 offset = angle.ToRotationVector2() * 68f;
					Dust dust = Dust.NewDustPerfect(NPC.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * 1.5f, 100, default, 1.1f);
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

		private void HandleCoreSpinActive(int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int step = (int)NPC.ai[3];
			float direction = step % 2 == 0 ? 1f : -1f;
			float speed = phase >= 2 ? 0.022f : 0.018f;
			float angle = NPC.localAI[1] + NPC.ai[1] * speed * direction;

			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % 9f == 0f)
			{
				int type = ModContent.ProjectileType<Projectiles.UnravelerBeamProjectile>();
				int damage = ScaleDamage(115);
				float beamSpeed = phase >= 3 ? 12f : 13f;
				for (int i = 0; i < 4; i++)
				{
					float armAngle = angle + i * MathHelper.PiOver2;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, armAngle.ToRotationVector2() * beamSpeed, type, damage, 0f);
				}
			}

			if (NPC.ai[1] >= 160f)
			{
				ResetToIdle();
			}
		}

		private void HandleEndOfTapestry(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			const int count = 20;
			int gapCenter = (int)(NPC.ai[3] % count);
			float baseAngle = NPC.ai[3] * 0.37f;
			float gapAngle = baseAngle + (gapCenter + 1.5f) * MathHelper.TwoPi / count;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 marker = NPC.Center + gapAngle.ToRotationVector2() * 130f;
				Dust dust = Dust.NewDustPerfect(marker, DustID.GoldCoin, gapAngle.ToRotationVector2() * 1.5f, 100, default, 1.25f);
				dust.noGravity = true;
				for (int i = 0; i < 8; i++)
				{
					float angle = MathHelper.TwoPi * i / 8f;
					Vector2 ringPoint = NPC.Center + angle.ToRotationVector2() * 86f;
					Dust ring = Dust.NewDustPerfect(ringPoint, DustID.GemAmethyst, Vector2.Zero, 100, default, 1f);
					ring.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 84f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.UnravelerBeamProjectile>();
					int damage = ScaleDamage(130);
					for (int i = 0; i < count; i++)
					{
						if (i == gapCenter || i == (gapCenter + 1) % count || i == (gapCenter + 2) % count || i == (gapCenter + 3) % count)
						{
							continue;
						}
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 11f, type, damage, 0f);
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

			int dustType = DustID.GemAmethyst;
			if (state == 1 || state == 4)
			{
				dustType = DustID.GoldCoin;
			}
			else if (state == 2)
			{
				dustType = DustID.PurpleTorch;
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnravelerTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<UnravelerMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedUnraveler;
			world.MarkUnravelerDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 8 : 6) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<TheFinalFray>(), amount);

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.UnravelerDefeated"), new Color(255, 235, 210), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.UnravelerDefeated"), new Color(255, 235, 210));
				}
			}
		}
	}
}
