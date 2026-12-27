using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;

namespace Veilward.Content.Projectiles
{
	public class LoomSentinelMinionProjectile : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
		}

		public override void SetDefaults()
		{
			Projectile.width = 24;
			Projectile.height = 24;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
			Projectile.light = 0.35f;
		}

		public override void AI()
		{
			Player player = Main.player[Projectile.owner];
			if (player == null || !player.active || player.dead)
			{
				Projectile.Kill();
				return;
			}

			if (Projectile.owner == Main.myPlayer && !player.HasBuff(ModContent.BuffType<LoomSentinelMinionBuff>()))
			{
				Projectile.Kill();
				return;
			}

			Projectile.timeLeft = 2;

			NPC target = FindTarget(player);
			if (target != null)
			{
				MinionCombatHelper.Attack(Projectile, target);
				Vector2 desiredVelocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 6.4f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.07f);
			}
			else
			{
				float angle = (Projectile.identity * 0.6f) + Main.GlobalTimeWrappedHourly * 0.9f;
				Vector2 hoverTarget = player.Center + angle.ToRotationVector2() * 86f + new Vector2(0f, -34f);
				Vector2 desiredVelocity = (hoverTarget - Projectile.Center).SafeNormalize(Vector2.UnitX) * 5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.08f);
			}

			Projectile.rotation += 0.05f;
			Lighting.AddLight(Projectile.Center, 0.4f, 0.36f, 0.18f);
		}

		private static NPC FindTarget(Player player)
		{
			NPC result = null;
			float bestDistance = 620f * 620f;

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
