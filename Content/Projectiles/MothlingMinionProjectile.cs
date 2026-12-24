using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Systems.Weave;

namespace Veilward.Content.Projectiles
{
	public class MothlingMinionProjectile : ModProjectile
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
			Projectile.light = 0.45f;
		}

		public override void AI()
		{
			Player player = Main.player[Projectile.owner];
			if (player == null || !player.active || player.dead)
			{
				Projectile.Kill();
				return;
			}

			if (Projectile.owner == Main.myPlayer && !player.HasBuff(ModContent.BuffType<MothlingMinionBuff>()))
			{
				Projectile.Kill();
				return;
			}

			Projectile.timeLeft = 2;

			NPC target = FindTarget(player);
			if (target != null)
			{
				Vector2 desiredVelocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 8f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.08f);
			}
			else
			{
				float angle = (Projectile.identity * 0.73f) + Main.GlobalTimeWrappedHourly * 1.2f;
				Vector2 hoverTarget = player.Center + angle.ToRotationVector2() * 72f + new Vector2(0f, -26f);
				Vector2 desiredVelocity = (hoverTarget - Projectile.Center).SafeNormalize(Vector2.UnitX) * 5f;
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.08f);
			}

			if (Projectile.velocity.LengthSquared() > 0.01f)
			{
				Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			}

			Lighting.AddLight(Projectile.Center, 0.35f, 0.32f, 0.18f);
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

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
		{
			Player owner = Main.player[Projectile.owner];
			if (owner != null && owner.active && owner.GetModPlayer<Players.VeilwardPlayer>().GossamerArmorSet)
			{
				if (target.GetGlobalNPC<VeilwardGlobalNPC>().WovenStacks > 0)
				{
					modifiers.FinalDamage += 0.15f;
				}
			}
		}
	}
}
