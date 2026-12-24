using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Systems.Weave;

namespace Veilward.Content.Projectiles
{
	public class LuminousCocoonProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 32;
			Projectile.light = 0.7f;
			Projectile.ignoreWater = true;
			Projectile.tileCollide = true;
		}

		public override void AI()
		{
			Projectile.velocity *= 0.97f;
			Projectile.rotation += 0.12f;
			Lighting.AddLight(Projectile.Center, 0.75f, 0.65f, 0.35f);
		}

		public override void OnKill(int timeLeft)
		{
			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Projectile.NewProjectile(
				Projectile.GetSource_FromThis(),
				Projectile.Center,
				Vector2.Zero,
				ModContent.ProjectileType<LuminousBurstProjectile>(),
				Projectile.damage,
				Projectile.knockBack,
				Projectile.owner);
		}
	}

	public class LuminousBurstProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 92;
			Projectile.height = 92;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 2;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
			Projectile.alpha = 255;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			Player owner = Main.player[Projectile.owner];
			if (owner != null && owner.active && owner.GetModPlayer<Players.VeilwardPlayer>().GossamerArmorSet)
			{
				WeaveHelper.OnWeaveHit(owner, target, 1, 3f);
			}
		}
	}
}
