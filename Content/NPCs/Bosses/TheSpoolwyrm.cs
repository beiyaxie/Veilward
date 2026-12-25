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
	public class TheSpoolwyrm : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss2;
		}

		public override void SetDefaults()
		{
			NPC.width = 86;
			NPC.height = 68;
			NPC.aiStyle = -1;
			NPC.damage = 45;
			NPC.defense = 18;
			NPC.lifeMax = 30000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 12);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 3200f;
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
					for (int i = 0; i < 30; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GoldCoin, Main.rand.NextVector2Circular(3.8f, 3.8f), 100, default, 1.3f);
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
					if (NPC.ai[1] >= (phaseTwo ? 26f : 42f))
					{
						ChooseNextAttack(phaseTwo);
					}
					break;

				case 1:
					HandleSpoolVolley(target, phaseTwo);
					break;

				case 2:
					HandleScaleBurst(target, phaseTwo);
					break;

				case 3:
					HandleBurrowWindup(target, phaseTwo);
					break;

				case 4:
					HandleBurrowDash(phaseTwo);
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
			NPC.alpha = 0;
			NPC.ai[0] = 0f;
			NPC.ai[1] = 0f;
			NPC.netUpdate = true;
		}

		private void MoveHover(Player target, bool phaseTwo)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.7f) * 26f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 250f, -80f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.06f;
			float maxSpeed = phaseTwo ? 7.8f : 6f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.08f);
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
					_ => 1
				};
			}
			else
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

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleSpoolVolley(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= (phaseTwo ? 34f : 38f))
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.SpoolBombProjectile>();
					int damage = ScaleDamage(35);
					Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
					float baseAngle = direction.ToRotation();
					int count = phaseTwo ? 3 : 2;
					for (int i = 0; i < count; i++)
					{
						float offset = count == 2 ? (i == 0 ? -0.2f : 0.2f) : (i - 1) * 0.3f;
						Vector2 velocity = (baseAngle + offset).ToRotationVector2() * 8.5f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleScaleBurst(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= (phaseTwo ? 28f : 34f))
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.SpoolScaleProjectile>();
					int damage = ScaleDamage(32);
					int count = phaseTwo ? 12 : 8;
					float baseAngle = (target.Center - NPC.Center).ToRotation();
					for (int i = 0; i < count; i++)
					{
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 6f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleBurrowWindup(Player target, bool phaseTwo)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 warning = target.Center + new Vector2(0f, 210f);
				for (int i = 0; i < 2; i++)
				{
					Vector2 offset = Main.rand.NextVector2Circular(28f, 16f);
					Dust dust = Dust.NewDustPerfect(warning + offset, DustID.GoldCoin, offset * -0.04f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= (phaseTwo ? 34f : 42f) && Main.netMode != NetmodeID.MultiplayerClient)
			{
				Vector2 emergePosition = target.Center + new Vector2(0f, 280f);
				NPC.position = emergePosition - NPC.Size * 0.5f;
				NPC.velocity = new Vector2(0f, -16f);
				NPC.ai[0] = 4f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleBurrowDash(bool phaseTwo)
		{
			NPC.ai[1]++;
			NPC.velocity = new Vector2(NPC.velocity.X * 0.96f, -16f * (phaseTwo ? 1.08f : 1f));
			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 2f == 0f)
			{
				Dust dust = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(30f, 20f), DustID.GemTopaz, new Vector2(0f, 2.2f), 100, default, 1.1f);
				dust.noGravity = true;
			}
			if (NPC.ai[1] >= 28f)
			{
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
				if (state == 1 || state == 2 || state == 3)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
				else if (state == 4)
				{
					SoundEngine.PlaySound(SoundID.Roar, npc.Center);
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

			int dustType = DustID.GoldCoin;
			if (state == 2 || state == 4)
			{
				dustType = DustID.GemTopaz;
			}
			else if (state == 3 || state == 7)
			{
				dustType = DustID.PurpleTorch;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.8f, 100, default, 1.1f);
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpoolwyrmTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SpoolwyrmMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedSpoolwyrm;
			world.MarkSpoolwyrmDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<SpoolwyrmScale>(), amount);

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.SpoolwyrmDefeated"), new Color(230, 200, 150), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.SpoolwyrmDefeated"), new Color(230, 200, 150));
				}
			}
		}
	}
}
