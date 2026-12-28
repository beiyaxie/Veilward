using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Projectiles;
using Veilward.Systems.Events;

namespace Veilward.Content.Items.Accessories
{
	public class AccessoryPolishPlayer : ModPlayer
	{
		public bool MothlightCharm;
		public bool NeedlefangPendant;
		public bool WraithsTension;
		public bool EchoCoreBand;
		public bool ColossusCarapace;
		public bool UnravelersTear;
		public bool WeftboundEmblem;

		private int _mothBoltCooldown;
		private int _tearCooldown;
		private int _needleCounter;
		private int _wraithCounter;
		private int _echoCounter;
		private int _potionMothCounter;
		private int _potionEchoCounter;

		public override void ResetEffects()
		{
			MothlightCharm = false;
			NeedlefangPendant = false;
			WraithsTension = false;
			EchoCoreBand = false;
			ColossusCarapace = false;
			UnravelersTear = false;
			WeftboundEmblem = false;
		}

		public override void PostUpdateEquips()
		{
			if (_mothBoltCooldown > 0)
			{
				_mothBoltCooldown--;
			}
			if (_tearCooldown > 0)
			{
				_tearCooldown--;
			}

			if (Player.HasBuff(ModContent.BuffType<LoomResonanceBuff>()))
			{
				Player.statManaMax2 += 20;
				Player.manaRegenBonus += 1;
			}

			if (MothlightCharm)
			{
				if (Player.statLife < Player.statLifeMax2 * 0.5f)
				{
					Player.statDefense += 4;
					Player.lifeRegen += 2;
				}
				if (_mothBoltCooldown <= 0 && Player.whoAmI == Main.myPlayer)
				{
					NPC target = FindNearestEnemy(Player.Center, 620f);
					if (target != null)
					{
						_mothBoltCooldown = 300;
						int damage = BestClassDamage(20f);
						Vector2 velocity = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX) * 6.5f;
						SpawnProjectile(ModContent.ProjectileType<VeilPolishBolt>(), Player.Center, velocity, damage, 1f, DamageClass.Generic);
					}
				}
			}

			if (ColossusCarapace)
			{
				Player.noKnockback = true;
				if (Player.statLife < Player.statLifeMax2 * 0.4f)
				{
					Player.statDefense += 5;
					Player.endurance += 0.06f;
				}
			}

			if (WeftboundEmblem && AnyVeilwardEventActive())
			{
				Player.GetDamage(DamageClass.Melee) += 0.08f;
				Player.GetDamage(DamageClass.Ranged) += 0.08f;
				Player.GetDamage(DamageClass.Magic) += 0.08f;
				Player.GetDamage(DamageClass.Summon) += 0.08f;
				Player.statDefense += 4;
			}
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Player.whoAmI == Main.myPlayer)
			{
				HandleHit(target, item.DamageType, damageDone);
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Player.whoAmI != Main.myPlayer || IsPolishProjectile(proj.type) || proj.type == ModContent.ProjectileType<MinionBoltProjectile>())
			{
				return;
			}
			HandleHit(target, proj.DamageType, damageDone);
		}

		private void HandleHit(NPC target, DamageClass damageClass, int damageDone)
		{
			bool meleeOrRanged = damageClass == DamageClass.Melee || damageClass == DamageClass.Ranged;
			int procDamage = BestClassDamage(18f);

			if (NeedlefangPendant && meleeOrRanged)
			{
				_needleCounter++;
				if (_needleCounter >= 4)
				{
					_needleCounter = 0;
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					int needleDamage = Math.Max(procDamage, BestClassDamage(20f));
					int needleType = ModContent.ProjectileType<VeilPolishNeedle>();
					for (int i = -1; i <= 1; i++)
					{
						SpawnProjectile(needleType, Player.Center, direction.RotatedBy(i * 0.17f) * 11.5f, needleDamage, 2f, DamageClass.Ranged);
					}
				}
			}

			if (WraithsTension && meleeOrRanged)
			{
				_wraithCounter++;
				if (_wraithCounter >= 4)
				{
					_wraithCounter = 0;
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					int boltDamage = BestClassDamage(24f);
					int boltType = ModContent.ProjectileType<VeilPolishBolt>();
					for (int i = -1; i <= 1; i += 2)
					{
						SpawnProjectile(boltType, Player.Center, direction.RotatedBy(i * 0.4f) * 7f, boltDamage, 1f, DamageClass.Generic);
					}
				}
			}

			if (EchoCoreBand)
			{
				_echoCounter++;
				if (_echoCounter >= 5)
				{
					_echoCounter = 0;
					int burstDamage = Math.Max(BestClassDamage(20f), (int)(damageDone * 0.35f));
					SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), target.Center, Vector2.Zero, burstDamage, 2f, DamageClass.Generic);
				}
			}

			if (Player.HasBuff(ModContent.BuffType<MothswarmBuff>()))
			{
				_potionMothCounter++;
				if (_potionMothCounter >= 3)
				{
					_potionMothCounter = 0;
					int boltDamage = BestClassDamage(18f);
					int boltType = ModContent.ProjectileType<VeilPolishBolt>();
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					for (int i = -1; i <= 1; i += 2)
					{
						SpawnProjectile(boltType, Player.Center, direction.RotatedBy(i * 0.35f) * 7f, boltDamage, 1f, DamageClass.Generic);
					}
				}
			}

			if (Player.HasBuff(ModContent.BuffType<LoomResonanceBuff>()))
			{
				_potionEchoCounter++;
				if (_potionEchoCounter >= 4)
				{
					_potionEchoCounter = 0;
					int burstDamage = Math.Max(BestClassDamage(20f), (int)(damageDone * 0.4f));
					SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), target.Center, Vector2.Zero, burstDamage, 2f, DamageClass.Generic);
				}
			}
		}

		public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genDust, ref PlayerDeathReason damageSource)
		{
			if (!UnravelersTear || _tearCooldown > 0)
			{
				return true;
			}

			_tearCooldown = 60 * 90;
			Player.statLife = 1;
			Player.immune = true;
			Player.immuneTime = Math.Max(Player.immuneTime, 120);
			if (playSound)
			{
				playSound = false;
			}
			if (genDust)
			{
				genDust = false;
			}

			if (Player.whoAmI == Main.myPlayer)
			{
				SoundEngine.PlaySound(SoundID.Item29, Player.Center);
				for (int i = 0; i < 32; i++)
				{
					float angle = MathHelper.TwoPi * i / 32f;
					Vector2 offset = angle.ToRotationVector2() * 46f;
					Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -2f, 100, default, 1.3f);
					dust.noGravity = true;
				}

				int boltDamage = BestClassDamage(32f);
				int boltType = ModContent.ProjectileType<VeilPolishBolt>();
				for (int i = 0; i < 4; i++)
				{
					float angle = MathHelper.TwoPi * i / 4f + Main.rand.NextFloat(0.3f);
					SpawnProjectile(boltType, Player.Center, angle.ToRotationVector2() * 6.5f, boltDamage, 1.5f, DamageClass.Generic);
				}
			}

			return false;
		}

		private bool IsPolishProjectile(int type)
		{
			return type == ModContent.ProjectileType<VeilPolishBolt>()
				|| type == ModContent.ProjectileType<VeilPolishNeedle>()
				|| type == ModContent.ProjectileType<VeilPolishEchoBurst>()
				|| type == ModContent.ProjectileType<VeilPolishCrescent>();
		}

		private int SpawnProjectile(int type, Vector2 position, Vector2 velocity, int damage, float knockback, DamageClass damageClass)
		{
			int index = Projectile.NewProjectile(Player.GetSource_FromThis(), position, velocity, type, damage, knockback, Player.whoAmI);
			if (index >= 0 && index < Main.maxProjectiles)
			{
				Main.projectile[index].DamageType = damageClass;
			}
			return index;
		}

		private int BestClassDamage(float baseDamage)
		{
			float best = Player.GetTotalDamage(DamageClass.Melee).ApplyTo(baseDamage);
			best = Math.Max(best, Player.GetTotalDamage(DamageClass.Ranged).ApplyTo(baseDamage));
			best = Math.Max(best, Player.GetTotalDamage(DamageClass.Magic).ApplyTo(baseDamage));
			best = Math.Max(best, Player.GetTotalDamage(DamageClass.Summon).ApplyTo(baseDamage));
			best = Math.Max(best, Player.GetTotalDamage(DamageClass.Generic).ApplyTo(baseDamage));
			return Math.Max(1, (int)best);
		}

		private static NPC FindNearestEnemy(Vector2 center, float maxRange)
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

		private static bool AnyVeilwardEventActive()
		{
			return ModContent.GetInstance<MothfallSystem>().Active
				|| ModContent.GetInstance<SilkstormSystem>().Active
				|| ModContent.GetInstance<UnravelingTideSystem>().Active
				|| ModContent.GetInstance<LoomquakeSystem>().Active
				|| ModContent.GetInstance<WeftTrialSystem>().Active;
		}
	}
}
