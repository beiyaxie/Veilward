using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Systems.Weave;

namespace Veilward.Content.Projectiles
{
	public class ThreadOfDawnProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 180;
			Projectile.light = 0.5f;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.75f, 0.65f, 0.35f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Projectile.owner >= 0 && Projectile.owner < Main.maxPlayers)
			{
				WeaveHelper.OnWeaveHit(Main.player[Projectile.owner], target, 1, 8f);
			}
		}
	}
}
