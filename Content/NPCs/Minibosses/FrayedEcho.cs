using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.NPCs.Minibosses
{
	public class FrayedEcho : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 54;
			NPC.height = 58;
			NPC.aiStyle = -1;
			NPC.damage = 45;
			NPC.defense = 30;
			NPC.lifeMax = 15000;
			NPC.knockBackResist = 0.2f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 4);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override void ApplyDifficultyAndPlayerScaling(int numPlayers, float balance, float bossAdjustment)
		{
			NPC.lifeMax = (int)(NPC.lifeMax * balance);
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 3000f;
			if (!hasTarget)
			{
				NPC.velocity.Y -= 0.15f;
				NPC.velocity.X *= 0.97f;
				NPC.localAI[3]++;
				if (NPC.localAI[3] > 220f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					NPC.active = false;
					NPC.netUpdate = true;
				}
				return;
			}
			NPC.localAI[3] = 0f;

			int state = (int)NPC.ai[0];
			switch (state)
			{
				case 0:
					MoveHover(target);
					NPC.ai[1]++;
					if (NPC.ai[1] >= 36f)
					{
						ChooseNextAttack();
					}
					break;

				case 1:
					HandleDashWindup(target);
					break;

				case 2:
					HandleDashing();
					break;

				case 3:
					HandleEchoBurst();
					break;

				case 4:
					HandleBlink(target);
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

		private void MoveHover(Player target)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.7f) * 20f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 230f, -70f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.06f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, 5.5f), 0.075f);
		}

		private void ChooseNextAttack()
		{
			int step = (int)NPC.ai[3];
			int attack = step % 3 switch
			{
				0 => 1,
				1 => 3,
				_ => 4
			};
			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleDashWindup(Player target)
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 30f)
			{
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 12f;
				NPC.ai[0] = 2f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleDashing()
		{
			NPC.ai[1]++;
			if (NPC.ai[1] >= 18f)
			{
				ResetToIdle();
			}
		}

		private void HandleEchoBurst()
		{
			NPC.velocity *= 0.86f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.OracleBoltProjectile>();
					int damage = ScaleDamage(35);
					for (int i = 0; i < 10; i++)
					{
						float angle = MathHelper.TwoPi * i / 10f + NPC.ai[3] * 0.3f;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 8.5f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleBlink(Player target)
		{
			NPC.velocity *= 0.84f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 24f && Main.netMode != NetmodeID.MultiplayerClient)
			{
				float side = target.Center.X > NPC.Center.X ? -1f : 1f;
				Vector2 destination = target.Center + new Vector2(side * 140f, -20f);
				for (int i = 0; i < 12; i++)
				{
					Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemAmethyst, Main.rand.NextVector2Circular(2.5f, 2.5f), 100, default, 1.1f);
					dust.noGravity = true;
				}
				NPC.position = destination - NPC.Size * 0.5f;
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 5f;

				int type = ModContent.ProjectileType<Projectiles.OracleBoltProjectile>();
				int damage = ScaleDamage(32);
				float baseAngle = direction.ToRotation();
				for (int i = -1; i <= 1; i++)
				{
					Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (baseAngle + i * 0.2f).ToRotationVector2() * 10f, type, damage, 0f);
				}
				for (int i = 0; i < 12; i++)
				{
					Dust dust = Dust.NewDustPerfect(NPC.Center, DustID.GemAmethyst, Main.rand.NextVector2Circular(2.5f, 2.5f), 100, default, 1.1f);
					dust.noGravity = true;
				}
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
				if (state == 1 || state == 3 || state == 4)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
			}

			if (state == 0 || Main.rand.NextBool(2))
			{
				return;
			}

			int dustType = state == 3 ? DustID.PurpleTorch : DustID.GemAmethyst;
			for (int i = 0; i < 2; i++)
			{
				Vector2 offset = Main.rand.NextVector2Circular(npc.width * 0.5f, npc.height * 0.5f);
				Dust dust = Dust.NewDustPerfect(npc.Center + offset, dustType, offset.SafeNormalize(Vector2.Zero) * -1.7f, 100, default, 1.05f);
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
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedEchoCore>(), 1, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TapestryThread>(), 1, 2, 4));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<StarWeft>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 2, 2, 4));
		}
	}
}
