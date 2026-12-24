using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Systems.Weave;

namespace Veilward.Content.Projectiles
{
	public class TestWeaveBolt : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
			Projectile.light = 0.4f;
			Projectile.ignoreWater = true;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.7f);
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
