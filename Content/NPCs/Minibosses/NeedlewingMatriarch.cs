using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Accessories;
using Veilward.Content.Items.Materials;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.NPCs.Enemies;
using Veilward.Systems.Biomes;

namespace Veilward.Content.NPCs.Minibosses
{
	public class NeedlewingMatriarch : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
		}

		public override void SetDefaults()
		{
			NPC.width = 56;
			NPC.height = 48;
			NPC.aiStyle = -1;
			NPC.damage = 32;
			NPC.defense = 16;
			NPC.lifeMax = 9000;
			NPC.knockBackResist = 0.2f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 5);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			if (!Main.hardMode || Main.dayTime || !spawnInfo.Player.InModBiome<GossamerReachBiome>())
			{
				return 0f;
			}
			if (NPC.AnyNPCs(Type) || NPC.AnyNPCs(ModContent.NPCType<MothlightMatron>()))
			{
				return 0f;
			}
			return 0.025f;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];

			bool hasTarget = target != null && target.active && !target.dead && Vector2.Distance(NPC.Center, target.Center) < 2800f;
			if (!hasTarget)
			{
				NPC.velocity.Y -= 0.15f;
				NPC.velocity.X *= 0.97f;
				NPC.localAI[3]++;
				if (NPC.localAI[3] > 240f && Main.netMode != NetmodeID.MultiplayerClient)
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
					if (NPC.ai[1] >= 40f)
					{
						ChooseNextAttack();
					}
					break;

				case 1:
					HandleFeatherStorm(target);
					break;

				case 2:
					HandleDiveWindup(target);
					break;

				case 3:
					HandleSummonSwarm();
					break;

				case 4:
					HandleDiveDash();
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

		private void MoveHover(Player target)
		{
			float side = target.Center.X > NPC.Center.X ? -1f : 1f;
			float bob = (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f) * 20f;
			Vector2 desiredPosition = target.Center + new Vector2(side * 220f, -90f + bob);
			Vector2 acceleration = (desiredPosition - NPC.Center) * 0.07f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, ClampMagnitude(acceleration, 5.5f), 0.08f);
		}

		private void ChooseNextAttack()
		{
			int step = (int)NPC.ai[3];
			int attack = step % 4 switch
			{
				0 => 1,
				1 => 2,
				2 => 1,
				_ => 3
			};
			NPC.ai[0] = attack;
			NPC.ai[1] = 0f;
			NPC.ai[3] = step + 1;
			NPC.netUpdate = true;
		}

		private void HandleFeatherStorm(Player target)
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int type = ModContent.ProjectileType<Projectiles.NeedlewingFeatherProjectile>();
					int damage = ScaleDamage(28);
					int count = NPC.life <= NPC.lifeMax / 2 ? 12 : 10;
					float baseAngle = (target.Center - NPC.Center).ToRotation();
					for (int i = 0; i < count; i++)
					{
						float angle = baseAngle + MathHelper.TwoPi * i / count;
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, angle.ToRotationVector2() * 8f, type, damage, 0f);
					}
				}
				ResetToIdle();
			}
		}

		private void HandleDiveWindup(Player target)
		{
			NPC.velocity *= 0.85f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 30f)
			{
				Vector2 direction = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX);
				NPC.velocity = direction * 13f;
				NPC.ai[0] = 4f;
				NPC.ai[1] = 0f;
				NPC.netUpdate = true;
			}
		}

		private void HandleDiveDash()
		{
			NPC.ai[1]++;
			if (NPC.ai[1] >= 20f)
			{
				ResetToIdle();
			}
		}

		private void HandleSummonSwarm()
		{
			NPC.velocity *= 0.88f;
			NPC.ai[1]++;
			if (NPC.ai[1] >= 36f)
			{
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					int existing = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC other = Main.npc[i];
						if (other != null && other.active && other.type == ModContent.NPCType<SilkstormNeedlewing>())
						{
							existing++;
						}
					}
					int toSpawn = Math.Min(2, 4 - existing);
					for (int i = 0; i < toSpawn; i++)
					{
						Vector2 spawnPosition = NPC.Center + new Vector2(i == 0 ? -90f : 90f, Main.rand.Next(-30, 31));
						NPC.NewNPC(NPC.GetSource_FromAI(), (int)spawnPosition.X, (int)spawnPosition.Y, ModContent.NPCType<SilkstormNeedlewing>());
					}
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
				if (state == 1 || state == 2 || state == 3)
				{
					SoundEngine.PlaySound(SoundID.Item4, npc.Center);
				}
			}

			if (state == 0 || Main.rand.NextBool(2))
			{
				return;
			}

			int dustType = state == 1 ? DustID.GemTopaz : DustID.PinkTorch;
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
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MatriarchPlume>(), 1, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothAmber>(), 1, 2, 4));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GossamerSilk>(), 1, 4, 6));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FrayedCrystal>(), 2, 1, 2));
		}
	}
}
