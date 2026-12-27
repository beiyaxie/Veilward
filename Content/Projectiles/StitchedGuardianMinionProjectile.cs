using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;

namespace Veilward.Content.Projectiles
{
	public class StitchedGuardianMinionProjectile : ModProjectile
	{
		public override void SetStaticDefaults()
		{
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
		}

		public override void SetDefaults()
		{
			Projectile.width = 34;
			Projectile.height = 34;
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

			if (Projectile.owner == Main.myPlayer && !player.HasBuff(ModContent.BuffType<StitchedGuardianMinionBuff>()))
			{
				Projectile.Kill();
				return;
			}

			Projectile.timeLeft = 2;

			NPC target = null;
			float best = 640f * 640f;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.life <= 0 || npc.dontTakeDamage || npc.immortal)
				{
					continue;
				}
				float d = Vector2.DistanceSquared(npc.Center, player.Center);
				if (d < best)
				{
					best = d;
					target = npc;
				}
			}

			if (target != null)
			{
				MinionCombatHelper.Attack(Projectile, target);
				Vector2 desiredVelocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 7.8f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.075f);
			}
			else
			{
				float angle = (Projectile.identity * 0.7f) + Main.GlobalTimeWrappedHourly * 1.2f;
				Vector2 hoverTarget = player.Center + angle.ToRotationVector2() * 84f + new Vector2(0f, -24f);
				Vector2 desiredVelocity = (hoverTarget - Projectile.Center).SafeNormalize(Vector2.UnitX) * 5.5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.08f);
			}

			Projectile.rotation = 0f;
			Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
			if (Main.rand.NextBool(7))
			{
				Dust dust = Dust.NewDustPerfect(Projectile.Center, DustID.GoldCoin, Vector2.Zero, 100, default, 0.8f);
				dust.noGravity = true;
			}
		}
	}
}
