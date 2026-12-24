using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	public class MatronSpindleProjectile : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 180;
			Projectile.light = 0.35f;
			Projectile.ignoreWater = true;
			Projectile.extraUpdates = 1;
		}

		public override void AI()
		{
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			Player owner = Main.player[Projectile.owner];
			if (owner != null && owner.active && owner.GetModPlayer<Players.VeilwardPlayer>().GossamerArmorSet)
			{
				// Gossamer set only enhances magic and summon hits; ranged spindle keeps its own identity.
			}
		}
	}
}
