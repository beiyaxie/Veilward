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
	public class Loomwarden : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss3;
		}

		public override void SetDefaults()
		{
			NPC.width = 72;
			NPC.height = 86;
			NPC.aiStyle = -1;
			NPC.damage = 32;
			NPC.defense = 8;
			NPC.lifeMax = 6000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 5);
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

			float newPhase = NPC.life <= NPC.lifeMax * 0.25f ? 2f : (NPC.life <= NPC.lifeMax * 0.60f ? 1f : 0f);
			if (newPhase > NPC.ai[2])
			{
				NPC.ai[2] = newPhase;
				NPC.ai[0] = 7f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
				if (Main.netMode != NetmodeID.Server)
				{
					for (int i = 0; i < 28; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemTopaz, Main.rand.NextVector2Circular(3.5f, 3.5f), 100, default, 1.3f);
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
					int idleTicks = phase == 0 ? 58 : (phase == 1 ? 44 : 30);
					if (NPC.ai[1] >= idleTicks)
					{
						ChooseNextAttack(phase);
					}
					break;

				case 1:
					HandleChargeWindup(target);
					break;

				case 2:
					HandleCharging();
					break;

				case 3:
					HandleRayWindup(target);
					break;

				case 4:
					HandleRayActive(target);
					break;

				case 5:
					HandleSpindleWindup(target);
					break;

				case 6:
					HandleShockwaveWindup(target);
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

		private void MoveHover(Player target, int phase)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.2f) * 18f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 230f, -70f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.05f;
			float maxSpeed = phase == 0 ? 4f : (phase == 1 ? 5f : 6f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, maxSpeed), 0.07f);
		}

		private void ChooseNextAttack(int phase)
		{
			int step = (int)NPC.ai[3];
			int attack;
			if (phase == 0)
			{
				attack = step % 5 switch
				{
					0 => 1,
					1 => 3,
					2 => 5,
					3 => 1,
					_ => 6
				};
			}
			else if (phase == 1)
			{
				attack = step % 6 switch
				{
					0 => 1,
					1 => 3,
					2 => 5,
					3 => 6,
					4 => 1,
					_ => 5
				};
			}
			else
			{
				attack = step % 6 switch
				{
					0 => 1,
					1 => 5,
					2 => 3,
					3 => 6,
					4 => 5,
					_ => 1
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleChargeWindup(Player target)
		{
			NPC.velocity *= 0.9f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 42f)
			{
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 13f;
				NPC.ai[0] = 2f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleCharging()
		{
			NPC.ai[1]++;
			if (NPC.ai[1] >= 30f)
			{
				ResetToIdle();
			}
		}

		private void HandleRayWindup(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.rotation = (target.Center - NPC.Center).ToRotation();
			NPC.ai[1]++;
			if (NPC.ai[1] >= 48f)
			{
				NPC.ai[0] = 4f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleRayActive(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.ai[1] % 12f == 0f && NPC.ai[1] <= 108f)
			{
				int projectileType = ModContent.ProjectileType<Projectiles.LoomRayProjectile>();
				int damage = ScaleDamage(24);
				float angle = NPC.rotation + NPC.ai[1] * 0.035f;

				for (int i = 0; i < 2; i++)
				{
					Vector2 velocity = (angle + i * MathHelper.Pi).ToRotationVector2() * 11f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, projectileType, damage, 0f);
				}
			}

			if (NPC.ai[1] >= 120f)
			{
				ResetToIdle();
			}
		}

		private void HandleSpindleWindup(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 42f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int projectileType = ModContent.ProjectileType<Projectiles.LoomSpindleProjectile>();
					int damage = ScaleDamage(20);
					int count = NPC.ai[2] >= 2f ? 20 : 16;

					for (int i = 0; i < count; i++)
					{
						float angle = MathHelper.TwoPi * i / count;
						Vector2 velocity = angle.ToRotationVector2() * 5.2f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, velocity, projectileType, damage, 0f);
					}
				}

				ResetToIdle();
			}
		}

		private void HandleShockwaveWindup(Player target)
		{
			NPC.velocity *= 0.92f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 42f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int projectileType = ModContent.ProjectileType<Projectiles.LoomShockwaveProjectile>();
					int damage = ScaleDamage(26);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), target.Center, Vector2.Zero, projectileType, damage, 0f);
				}

				ResetToIdle();
			}
		}

		private void HandleStagger()
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 180f)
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

			int dustType = DustID.GemTopaz;
			if (state == 1 || state == 2)
			{
				dustType = DustID.Torch;
			}
			else if (state == 5)
			{
				dustType = DustID.PurpleTorch;
			}
			else if (state == 6)
			{
				dustType = DustID.GoldCoin;
			}

			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.55f, npc.height * 0.55f);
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LoomwardenTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LoomwardenMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedLoomwarden;
			world.MarkLoomwardenDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<WardensWeft>(), amount);

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.LoomwardenDefeated"), new Color(237, 205, 108), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.LoomwardenDefeated"), new Color(237, 205, 108));
				}
			}
		}
	}
}
