using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class TensionWireProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 300;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.netImportant = true;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override void AI()
		{
			Player player = Main.player[Projectile.owner];
			if (player == null || !player.active || player.dead)
			{
				Projectile.Kill();
				return;
			}

			if (Projectile.ai[0] == 0f)
			{
				Projectile.ai[0] = 1f;
				Projectile.ai[1] = 0f;
			}

			Projectile.ai[1]++;

			if (Projectile.ai[0] == 1f)
			{
				Projectile.rotation += 0.35f * Projectile.direction;
				Projectile.velocity *= 0.985f;
				if (Projectile.ai[1] > 26f)
				{
					Projectile.ai[0] = 2f;
				}
			}
			else
			{
				Vector2 toPlayer = player.Center - Projectile.Center;
				float distance = toPlayer.Length();
				if (distance < 32f)
				{
					Projectile.Kill();
					return;
				}
				toPlayer.Normalize();
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, toPlayer * 14f, 0.14f);
				Projectile.rotation += 0.45f * Projectile.direction;
			}
		}
	}
}
