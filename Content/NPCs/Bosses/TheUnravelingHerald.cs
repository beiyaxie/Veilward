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
	public class TheUnravelingHerald : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			Music = MusicID.Boss2;
		}

		public override void SetDefaults()
		{
			NPC.width = 96;
			NPC.height = 106;
			NPC.aiStyle = -1;
			NPC.damage = 58;
			NPC.defense = 32;
			NPC.lifeMax = 95000;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.value = Item.buyPrice(gold: 25);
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

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 3600f;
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
					for (int i = 0; i < 36; i++)
					{
						Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.PinkTorch, Main.rand.NextVector2Circular(4.8f, 4.8f), 100, default, 1.4f);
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
					int idleTicks = phase == 0 ? 44 : (phase == 1 ? 32 : 24);
					if (NPC.ai[1] >= idleTicks)
					{
						ChooseNextAttack(phase);
					}
					break;

				case 1:
					HandleSeverance(target, phase);
					break;

				case 2:
					HandleRifts(target, phase);
					break;

				case 3:
					HandleTide(target, phase);
					break;

				case 5:
					HandleJudgment(target, phase);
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
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.1f) * 22f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 280f, -80f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.055f;
			float maxSpeed = phase == 0 ? 5.6f : (phase == 1 ? 7f : 8.4f);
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
					0 => 3,
					1 => 1,
					2 => 2,
					3 => 1,
					_ => 2
				};
			}
			else
			{
				attack = step % 5 switch
				{
					0 => 5,
					1 => 3,
					2 => 1,
					3 => 2,
					_ => 1
				};
			}

			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleSeverance(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < 2; i++)
				{
					float d = (NPC.ai[1] % 8f == 0f) ? (float)(Main.rand.Next(-40, 41)) : 0f;
					Vector2 offset = Main.rand.NextVector2Circular(20f, 20f);
					Dust h = Dust.NewDustPerfect(target.Center + new Vector2(d, 0f) + offset, DustID.PinkTorch, offset * -0.04f, 100, default, 1.1f);
					h.noGravity = true;
					Dust v = Dust.NewDustPerfect(target.Center + new Vector2(0f, d) + offset, DustID.PinkTorch, offset * -0.04f, 100, default, 1.1f);
					v.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 48f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				int type = ModContent.ProjectileType<Projectiles.HeraldBeamProjectile>();
				int damage = ScaleDamage(52);
				Vector2 origin = target.Center;
				Vector2[] directions = new Vector2[]
				{
					new Vector2(1f, 0f),
					new Vector2(-1f, 0f),
					new Vector2(0f, 1f),
					new Vector2(0f, -1f)
				};
				for (int i = 0; i < directions.Length; i++)
				{
					Projectile.NewProjectile(NPC.GetSource_FromAI(), origin, directions[i] * 10f, type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleRifts(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			int count = phase == 0 ? 1 : (phase == 1 ? 2 : 3);

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				for (int i = 0; i < count; i++)
				{
					Vector2 marker = target.Center + GetRiftOffset(i, count);
					Vector2 offset = Main.rand.NextVector2Circular(30f, 30f);
					Dust dust = Dust.NewDustPerfect(marker + offset, DustID.PurpleTorch, offset * -0.04f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 54f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.HeraldRiftProjectile>();
					int damage = ScaleDamage(48);
					for (int i = 0; i < count; i++)
					{
						Vector2 spawn = target.Center + GetRiftOffset(i, count);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, Vector2.Zero, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private static Vector2 GetRiftOffset(int index, int count)
		{
			if (count <= 1)
			{
				return Vector2.Zero;
			}
			if (count == 2)
			{
				return new Vector2(index == 0 ? -90f : 90f, 0f);
			}
			return new Vector2((index - 1) * 130f, 0f);
		}

		private void HandleTide(Player target, int phase)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 marker = target.Center + new Vector2(Main.rand.Next(-260, 261), 8f);
				Dust dust = Dust.NewDustPerfect(marker, DustID.GemAmethyst, new Vector2(0f, -1f), 100, default, 1.1f);
				dust.noGravity = true;
			}

			if (NPC.ai[1] >= 60f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.HeraldTideProjectile>();
					int damage = ScaleDamage(46);
					float directionX = target.Center.X >= NPC.Center.X ? 1f : -1f;
					Vector2 spawn = target.Center + new Vector2(-directionX * 520f, 8f);
					float speed = phase >= 1 ? 9.4f : 8.2f;
					Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, new Vector2(directionX * speed, 0f), type, damage, 0f);
				}
				ResetToIdle();
			}
		}

		private void HandleJudgment(Player target, int phase)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;

			if (Main.netMode != NetmodeID.Server && NPC.ai[1] % 4f == 0f)
			{
				Vector2 center = target.Center;
				Vector2 centerOffset = Main.rand.NextVector2Circular(24f, 24f);
				Dust core = Dust.NewDustPerfect(center + centerOffset, DustID.PinkTorch, centerOffset * -0.04f, 100, default, 1.2f);
				core.noGravity = true;

				for (int i = 0; i < 6; i++)
				{
					float angle = MathHelper.TwoPi * i / 6f + NPC.ai[3] * 0.2f;
					Vector2 origin = center + angle.ToRotationVector2() * 560f;
					Vector2 offset = Main.rand.NextVector2Circular(26f, 26f);
					Dust dust = Dust.NewDustPerfect(origin + offset, DustID.PurpleTorch, offset * -0.04f, 100, default, 1.1f);
					dust.noGravity = true;
				}
			}

			if (NPC.ai[1] >= 72f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.HeraldBeamProjectile>();
					int damage = ScaleDamage(58);
					Vector2 aim = target.Center;
					for (int i = 0; i < 6; i++)
					{
						float angle = MathHelper.TwoPi * i / 6f + NPC.ai[3] * 0.2f;
						Vector2 origin = aim + angle.ToRotationVector2() * 560f;
						Vector2 velocity = (aim - origin).SafeNormalize(Vector2.UnitX) * 11f;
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
				if (state == 1 || state == 2 || state == 3 || state == 5)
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

			int dustType = DustID.PinkTorch;
			if (state == 2 || state == 3)
			{
				dustType = DustID.GemAmethyst;
			}
			else if (state == 5)
			{
				dustType = DustID.GoldCoin;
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

			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HeraldTrophy>(), 10));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<HeraldMask>(), 7));
		}

		public override void OnKill()
		{
			if (WeftTrialSystem.IsTrialEcho(NPC))
			{
				return;
			}

			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();
			bool firstKill = !world.DownedUnravelingHerald;
			world.MarkUnravelingHeraldDefeated();

			int activePlayers = 0;
			for (int i = 0; i < Main.maxPlayers; i++)
			{
				if (Main.player[i] != null && Main.player[i].active && !Main.player[i].dead)
				{
					activePlayers++;
				}
			}

			int amount = (Main.expertMode ? 6 : 4) + Math.Min(4, Math.Max(0, activePlayers - 1));
			Item.NewItem(NPC.GetSource_Death(), NPC.getRect(), ModContent.ItemType<HeraldsFray>(), amount);

			if (firstKill)
			{
				if (Main.netMode == NetmodeID.Server)
				{
					Terraria.Chat.ChatHelper.BroadcastChatMessage(Terraria.Localization.NetworkText.FromKey("Mods.Veilward.Status.UnravelingHeraldDefeated"), new Color(230, 150, 190), -1);
				}
				else
				{
					Main.NewText(Terraria.Localization.Language.GetTextValue("Mods.Veilward.Status.UnravelingHeraldDefeated"), new Color(230, 150, 190));
				}
			}
		}
	}
}
