using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;

namespace Veilward.Content.Projectiles
{
	public class HandshardMinionProjectile : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
		}

		public override void SetDefaults()
		{
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
			Projectile.light = 0.3f;
		}

		public override void AI()
		{
			Player player = Main.player[Projectile.owner];
			if (player == null || !player.active || player.dead)
			{
				Projectile.Kill();
				return;
			}

			if (Projectile.owner == Main.myPlayer && !player.HasBuff(ModContent.BuffType<HandshardMinionBuff>()))
			{
				Projectile.Kill();
				return;
			}

			Projectile.timeLeft = 2;

			NPC target = FindTarget(player);
			if (target != null)
			{
				MinionCombatHelper.Attack(Projectile, target);
				Vector2 desiredVelocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 7.2f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.075f);
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			}
			else
			{
				float angle = (Projectile.identity * 0.85f) + Main.GlobalTimeWrappedHourly;
				Vector2 hoverTarget = player.Center + angle.ToRotationVector2() * 64f + new Vector2(0f, -24f);
				Vector2 desiredVelocity = (hoverTarget - Projectile.Center).SafeNormalize(Vector2.UnitX) * 5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.08f);
			}
		}

		private static NPC FindTarget(Player player)
		{
			NPC result = null;
			float bestDistance = 580f * 580f;

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.life <= 0 || npc.dontTakeDamage || npc.immortal)
				{
					continue;
				}

				float distance = Vector2.DistanceSquared(npc.Center, player.Center);
				if (distance < bestDistance)
				{
					bestDistance = distance;
					result = npc;
				}
			}

			return result;
		}
	}
}
