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
	public class SpindleWraith : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss3;
		}

		public override void SetDefaults()
		{
			NPC.width = 64;
			NPC.height = 72;
			NPC.aiStyle = -1;
			NPC.damage = 42;
			NPC.defense = 15;
			NPC.lifeMax = 18000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 10);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
		{
			NPC.lifeMax = (int)(NPC.lifeMax * balance * bossAdjustment);
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 2900f;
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.5f ? 1f : 0f;
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 24; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.PurpleTorch, Main.rand.NextVector2Circular(3.2f, 3.2f), 100, default, 1.2f);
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
					if (NPC.ai[1] >= (phaseTwo ? 32f : 48f))
					{
						ChooseNextAttack(phaseTwo);
					}
					break;

				case 1:
					HandleTeleportWindup(target);
					break;

				case 2:
					HandleDashing();
					break;

				case 3:
					HandleVolleyWindup(target);
					break;

				case 5:
					HandleCrossWindup(target);
					break;

				case 6:
					HandleOrbWindup(target);
					break;

				case 7:
					HandleStagger();
					break;

				default:
					ResetToIdle();
					break;
			}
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
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.5f) * 20f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 220f, -70f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.05f;
			float maxSpeed = phaseTwo ? 7.4f : 5.5f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.07f);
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
					1 => 3,
					2 => 1,
					_ => 3
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 3,
					2 => 5,
					3 => 6,
					_ => 3
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleTeleportWindup(Player target)
		{
			NPC.velocity *= 0.85f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				float side = target.Center.X > NPC.Center.X ? -1f : 1f;
				Vector2 newPosition = target.Center + new Vector2(side * 160f, -20f);
				NPC.position = newPosition - NPC.Size * 0.5f;
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 17f;
				NPC.ai[0] = 2f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleDashing()
		{
			NPC.ai[1]++;
			if (NPC.ai[1] >= 20f)
			{
				ResetToIdle();
			}
		}

		private void HandleVolleyWindup(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 42f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.WraithSpindleProjectile>();
					int damage = ScaleDamage(30);
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
					for (int i = -1; i <= 1; i++)
					{
						Vector2 velocity = direction.RotatedBy(i * 0.24f) * 7f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleCrossWindup(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.WraithCloneProjectile>();
					int damage = ScaleDamage(36);
					Vector2 p1 = target.Center + new Vector2(-320f, -140f);
					Vector2 p2 = target.Center + new Vector2(320f, 140f);
					Vector2 dir = (target.Center - p1).SafeNormalize(Vector2.UnitX);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), p1, dir * 12f, type, damage, 0f);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), p2, -dir * 12f, type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleOrbWindup(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.WraithOrbProjectile>();
					int damage = ScaleDamage(32);
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
					for (int i = -1; i <= 1; i += 2)
					{
						Vector2 velocity = direction.RotatedBy(i * 0.35f) * 3.5f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleStagger()
		{
			NPC.velocity *= 0.88f;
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
				if (state == 1 || state == 3 || state == 5 || state == 6)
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

			int dustType = DustID.PurpleTorch;
			if (state == 2)
			{
				dustType = DustID.GemTopaz;
			}
			else if (state == 5)
			{
				dustType = DustID.GoldCoin;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.5f, 100, default, 1.1f);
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpindleWraithTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpindleWraithBossMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedSpindleWraith;
			world.MarkSpindleWraithDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<SpindleWraithCore>(), amount);

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.SpindleWraithDefeated"), new Color(180, 200, 240), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.SpindleWraithDefeated"), new Color(180, 200, 240));
				}
			}
		}
	}
}
