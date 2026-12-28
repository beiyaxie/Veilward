using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class WeaponPolishGlobalProjectile : GlobalProjectile
	{
		public override void SetDefaults(Projectile projectile)
		{
			int type = projectile.type;
			if (type == ModContent.ProjectileType<MatronSpindleProjectile>())
			{
				projectile.penetrate = 3;
				projectile.timeLeft = 175;
			}
			else if (type == ModContent.ProjectileType<NeedleShardProjectile>())
			{
				projectile.penetrate = 2;
				projectile.tileCollide = true;
				projectile.timeLeft = 160;
			}
			else if (type == ModContent.ProjectileType<ThreadOfDawnProjectile>())
			{
				projectile.penetrate = 2;
				projectile.timeLeft = 155;
			}
			else if (type == ModContent.ProjectileType<WardensWarpProjectile>())
			{
				projectile.penetrate = 3;
				projectile.tileCollide = false;
			}
			else if (type == ModContent.ProjectileType<WraithArrowProjectile>())
			{
				projectile.penetrate = 3;
				projectile.timeLeft = 180;
			}
			else if (type == ModContent.ProjectileType<UnravelingRayProjectile>())
			{
				projectile.penetrate = 5;
				projectile.timeLeft = 115;
			}
		}

		public override void PostAI(Projectile projectile)
		{
			int type = projectile.type;

			if (type == ModContent.ProjectileType<MatronSpindleProjectile>())
			{
				projectile.localAI[0]++;
				Player owner = Main.player[projectile.owner];
				if (projectile.localAI[0] > 30f && owner != null && owner.active && !owner.dead)
				{
					Vector2 toOwner = owner.Center - projectile.Center;
					if (toOwner.LengthSquared() < 34f * 34f)
					{
						projectile.Kill();
						return;
					}
					float speed = Math.Max(8f, projectile.velocity.Length());
					Vector2 desired = toOwner.SafeNormalize(Vector2.UnitX) * speed;
					projectile.velocity = Vector2.Lerp(projectile.velocity, desired, 0.085f);
				}
				if (projectile.localAI[0] % 4f == 0f)
				{
					Dust dust = Dust.NewDustPerfect(projectile.Center, DustID.GemTopaz, -projectile.velocity * 0.08f, 100, default, 0.85f);
					dust.noGravity = true;
				}
				return;
			}

			if (type == ModContent.ProjectileType<ThreadOfDawnProjectile>())
			{
				projectile.localAI[0]++;
				if (projectile.localAI[0] == 16f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					int childType = ModContent.ProjectileType<VeilPolishBolt>();
					Vector2 direction = projectile.velocity.SafeNormalize(Vector2.UnitX);
					int childDamage = Math.Max(1, (int)(projectile.damage * 0.55f));
					for (int i = -1; i <= 1; i += 2)
					{
						Vector2 velocity = direction.RotatedBy(i * 0.5f) * 7f;
						int index = Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, velocity, childType, childDamage, 1f, projectile.owner);
						if (index >= 0 && index < Main.maxProjectiles)
						{
							Main.projectile[index].DamageType = projectile.DamageType;
						}
					}
				}
				if (projectile.localAI[0] % 5f == 0f)
				{
					Dust dust = Dust.NewDustPerfect(projectile.Center, DustID.GoldCoin, -projectile.velocity * 0.05f, 100, default, 0.8f);
					dust.noGravity = true;
				}
				return;
			}

			if (type == ModContent.ProjectileType<WardensWarpProjectile>())
			{
				projectile.localAI[0]++;
				if (projectile.localAI[0] == 14f && Main.netMode != NetmodeID.MultiplayerClient)
				{
					int childType = ModContent.ProjectileType<VeilPolishBolt>();
					Vector2 direction = projectile.velocity.SafeNormalize(Vector2.UnitX);
					int childDamage = Math.Max(1, (int)(projectile.damage * 0.5f));
					for (int i = -1; i <= 1; i += 2)
					{
						int index = Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, direction.RotatedBy(i * 0.55f) * 7.5f, childType, childDamage, 2f, projectile.owner);
						if (index >= 0 && index < Main.maxProjectiles)
						{
							Main.projectile[index].DamageType = projectile.DamageType;
						}
					}
				}
				return;
			}

			if (type == ModContent.ProjectileType<FrayedBoltProjectile>())
			{
				projectile.localAI[0]++;
				if (projectile.localAI[0] % 4f == 0f)
				{
					Dust dust = Dust.NewDustPerfect(projectile.Center, DustID.PurpleTorch, -projectile.velocity * 0.06f, 100, default, 0.75f);
					dust.noGravity = true;
				}
				return;
			}

			if (type == ModContent.ProjectileType<WraithArrowProjectile>())
			{
				projectile.localAI[0]++;
				if (projectile.localAI[0] > 7f)
				{
					NPC target = FindTarget(projectile.Center, 560f);
					if (target != null)
					{
						float speed = Math.Max(7f, projectile.velocity.Length());
						Vector2 desired = (target.Center - projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
						projectile.velocity = Vector2.Lerp(projectile.velocity, desired, 0.035f);
					}
				}
				if (projectile.localAI[0] % 5f == 0f)
				{
					Dust dust = Dust.NewDustPerfect(projectile.Center, DustID.GemAmethyst, Vector2.Zero, 100, default, 0.75f);
					dust.noGravity = true;
				}
				return;
			}

			if (type == ModContent.ProjectileType<LoomThreadProjectile>())
			{
				projectile.localAI[0]++;
				if (projectile.localAI[0] > 10f)
				{
					NPC target = FindTarget(projectile.Center, 520f);
					if (target != null)
					{
						float speed = Math.Max(5.5f, projectile.velocity.Length());
						Vector2 desired = (target.Center - projectile.Center).SafeNormalize(Vector2.UnitX) * speed;
						projectile.velocity = Vector2.Lerp(projectile.velocity, desired, 0.022f);
					}
				}
				return;
			}

			if (type == ModContent.ProjectileType<UnravelingRayProjectile>())
			{
				projectile.localAI[0]++;
				if (projectile.timeLeft <= 24 && projectile.localAI[1] == 0f)
				{
					projectile.localAI[1] = 1f;
					if (Main.netMode != NetmodeID.MultiplayerClient)
					{
						int burstType = ModContent.ProjectileType<VeilPolishEchoBurst>();
						int burstDamage = Math.Max(1, (int)(projectile.damage * 0.5f));
						int index = Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, Vector2.Zero, burstType, burstDamage, 1f, projectile.owner);
						if (index >= 0 && index < Main.maxProjectiles)
						{
							Main.projectile[index].DamageType = projectile.DamageType;
						}
					}
				}
				if (projectile.localAI[0] % 4f == 0f)
				{
					Dust dust = Dust.NewDustPerfect(projectile.Center, DustID.GemAmethyst, -projectile.velocity * 0.05f, 100, default, 0.8f);
					dust.noGravity = true;
				}
			}
		}

		public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
		{
			if (projectile.type != ModContent.ProjectileType<NeedleShardProjectile>())
			{
				return true;
			}

			int bounces = (int)projectile.ai[0];
			if (bounces >= 2)
			{
				return true;
			}

			projectile.ai[0] = bounces + 1;
			if (projectile.velocity.X != oldVelocity.X)
			{
				projectile.velocity.X = -oldVelocity.X;
			}
			if (projectile.velocity.Y != oldVelocity.Y)
			{
				projectile.velocity.Y = -oldVelocity.Y;
			}
			projectile.velocity *= 0.96f;
			projectile.netUpdate = true;
			for (int i = 0; i < 4; i++)
			{
				Dust dust = Dust.NewDustPerfect(projectile.Center, DustID.PinkTorch, Main.rand.NextVector2Circular(1.8f, 1.8f), 100, default, 0.85f);
				dust.noGravity = true;
			}
			return false;
		}

		public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (projectile.type != ModContent.ProjectileType<FrayedBoltProjectile>() || projectile.localAI[1] != 0f)
			{
				return;
			}
			projectile.localAI[1] = 1f;
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				return;
			}

			NPC next = FindChainTarget(projectile.Center, target.whoAmI, 320f);
			if (next == null)
			{
				return;
			}
			int childType = ModContent.ProjectileType<VeilPolishBolt>();
			Vector2 velocity = (next.Center - projectile.Center).SafeNormalize(Vector2.UnitX) * 9f;
			int childDamage = Math.Max(1, (int)(projectile.damage * 0.55f));
			int index = Projectile.NewProjectile(projectile.GetSource_FromThis(), projectile.Center, velocity, childType, childDamage, 2f, projectile.owner);
			if (index >= 0 && index < Main.maxProjectiles)
			{
				Main.projectile[index].DamageType = projectile.DamageType;
			}
		}

		private static NPC FindTarget(Vector2 center, float maxRange)
		{
			NPC target = null;
			float best = maxRange * maxRange;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.dontTakeDamage)
				{
					continue;
				}
				float distance = Vector2.DistanceSquared(npc.Center, center);
				if (distance < best)
				{
					best = distance;
					target = npc;
				}
			}
			return target;
		}

		private static NPC FindChainTarget(Vector2 center, int excludeWhoAmI, float maxRange)
		{
			NPC target = null;
			float best = maxRange * maxRange;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.whoAmI == excludeWhoAmI || npc.friendly || npc.townNPC || npc.dontTakeDamage)
				{
					continue;
				}
				float distance = Vector2.DistanceSquared(npc.Center, center);
				if (distance < best)
				{
					best = distance;
					target = npc;
				}
			}
			return target;
		}
	}
}
