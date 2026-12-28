using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Projectiles;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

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
		public bool ArchivistLens;
		public bool MatriarchPlume;
		public bool ReturnedsCharm;
		public bool LoomguardCounter;
		public bool HuntersSigil;
		public bool ManaOverflowMantle;
		public bool WeaversCommandWhistle;
		public bool SpoolstoneGuardAccessory;
		public bool MothqueenVeilAccessory;
		public bool StarspindleFocusAccessory;
		public bool ChoirHarmonicAccessory;
		public bool FrayedCrystalRingAccessory;
		public bool NeedlefangBandAccessory;
		public bool SpindleWraithCharmAccessory;
		public bool ColossusBeltAccessory;
		public bool HeraldsEmblemAccessory;
		public bool AscendantAegisAccessory;
		public bool OracleSightAccessory;
		public bool UnwovenCrownBandAccessory;
		public bool FinalFrayCharmAccessory;
		public bool VeilbloomCharmAccessory;
		public bool DowsingLensAccessory;

		public bool ArmorSetGuard;
		public bool ArmorSetHunt;
		public bool ArmorSetResonance;
		public bool ArmorSetCommand;
		public const int ResonanceArmorShieldCap = 20;

		public const int ManaShieldCap = 40;
		public const int ManaShieldPerPulse = 5;
		public const int ManaShieldPulseTicks = 30;
		public const int ManaShieldHitCost = 8;
		public const float ManaShieldMaxReduction = 0.30f;
		public const int LoomguardCounterCooldownTicks = 6 * 60;
		public const int HunterMarkCritCooldownTicks = 30;
		public const int WeaversFocusCooldownTicks = 4 * 60;

		private int _mothBoltCooldown;
		private int _tearCooldown;
		private int _needleCounter;
		private int _wraithCounter;
		private int _echoCounter;
		private int _potionMothCounter;
		private int _potionEchoCounter;
		private int _returnedHealCooldown;
		private int _counterCooldown;
		private int _markCritCooldown;
		private int _focusCooldown;
		private int _manaShield;
		private int _manaShieldTimer;
		private int _guardArmorCooldown;
		private int _armorHuntMarkCooldown;
		private int _spoolGuardStillTicks;
		private int _mothqueenVeilCounter;
		private int _starFocusCounter;
		private int _choirHarmonicCounter;
		private int _crystalRingCooldown;
		private int _needlefangBandCounter;
		private int _spindleWraithCooldown;
		private int _colossusBeltHits;
		private int _colossusBeltCooldown;
		private int _colossusBeltGuardTicks;
		private int _heraldsEmblemCritCounter;
		private int _ascendantAegisCooldown;
		private int _oracleSightCritCounter;
		private int _unwovenCrownCounter;
		private int _finalFrayCharmCounter;
		private int _veilbloomCooldown;
		private int _dowsingLensCooldown;
		private bool _counterArmed;
		private bool _shieldArmed;
		private bool _aegisArmed;

		public override void ResetEffects()
		{
			MothlightCharm = false;
			NeedlefangPendant = false;
			WraithsTension = false;
			EchoCoreBand = false;
			ColossusCarapace = false;
			UnravelersTear = false;
			WeftboundEmblem = false;
			ArchivistLens = false;
			MatriarchPlume = false;
			ReturnedsCharm = false;
			LoomguardCounter = false;
			HuntersSigil = false;
			ManaOverflowMantle = false;
			WeaversCommandWhistle = false;
			SpoolstoneGuardAccessory = false;
			MothqueenVeilAccessory = false;
			StarspindleFocusAccessory = false;
			ChoirHarmonicAccessory = false;
			FrayedCrystalRingAccessory = false;
			NeedlefangBandAccessory = false;
			SpindleWraithCharmAccessory = false;
			ColossusBeltAccessory = false;
			HeraldsEmblemAccessory = false;
			AscendantAegisAccessory = false;
			OracleSightAccessory = false;
			UnwovenCrownBandAccessory = false;
			FinalFrayCharmAccessory = false;
			VeilbloomCharmAccessory = false;
			DowsingLensAccessory = false;
			ArmorSetGuard = false;
			ArmorSetHunt = false;
			ArmorSetResonance = false;
			ArmorSetCommand = false;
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
			if (_returnedHealCooldown > 0)
			{
				_returnedHealCooldown--;
			}
			if (_counterCooldown > 0)
			{
				_counterCooldown--;
			}
			if (_markCritCooldown > 0)
			{
				_markCritCooldown--;
			}
			if (_focusCooldown > 0)
			{
				_focusCooldown--;
			}
			if (_manaShieldTimer > 0)
			{
				_manaShieldTimer--;
			}
			if (_guardArmorCooldown > 0)
			{
				_guardArmorCooldown--;
			}
			if (_armorHuntMarkCooldown > 0)
			{
				_armorHuntMarkCooldown--;
			}
			if (_crystalRingCooldown > 0)
			{
				_crystalRingCooldown--;
			}
			if (_spindleWraithCooldown > 0)
			{
				_spindleWraithCooldown--;
			}
			if (_colossusBeltCooldown > 0)
			{
				_colossusBeltCooldown--;
			}
			if (_colossusBeltGuardTicks > 0)
			{
				_colossusBeltGuardTicks--;
			}
			if (_ascendantAegisCooldown > 0)
			{
				_ascendantAegisCooldown--;
			}
			if (_veilbloomCooldown > 0)
			{
				_veilbloomCooldown--;
			}
			if (_dowsingLensCooldown > 0)
			{
				_dowsingLensCooldown--;
			}
			if (ColossusBeltAccessory && _colossusBeltGuardTicks > 0)
			{
				Player.statDefense += 6;
			}

			if (SpindleWraithCharmAccessory && _spindleWraithCooldown <= 0 && Player.whoAmI == Main.myPlayer)
			{
				NPC wraithTarget = FindNearestEnemy(Player.Center, 620f);
				if (wraithTarget != null)
				{
					_spindleWraithCooldown = 4 * 60;
					int wraithDamage = BestClassDamage(16f);
					Vector2 direction = (wraithTarget.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					for (int i = -1; i <= 1; i += 2)
					{
						int index = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction.RotatedBy(i * 0.25f) * 7f,
							ModContent.ProjectileType<VeilPolishBolt>(), wraithDamage, 1f, Player.whoAmI, wraithTarget.whoAmI + 1);
						if (index >= 0 && index < Main.maxProjectiles)
						{
							Main.projectile[index].DamageType = DamageClass.Magic;
							Main.projectile[index].originalDamage = wraithDamage;
						}
					}
					for (int i = 0; i < 8; i++)
					{
						float angle = MathHelper.TwoPi * i / 8f;
						Vector2 offset = angle.ToRotationVector2() * 24f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -1.2f, 110, default, 1f);
						dust.noGravity = true;
					}
				}
			}

			if (DowsingLensAccessory && _dowsingLensCooldown <= 0 && Player.whoAmI == Main.myPlayer)
			{
				int pulseDamage = BestClassDamage(14f);
				int fired = 0;
				for (int i = 0; i < Main.maxNPCs && fired < 3; i++)
				{
					NPC npc = Main.npc[i];
					if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.dontTakeDamage)
					{
						continue;
					}
					Vector2 delta = npc.Center - Player.Center;
					if (delta.LengthSquared() > 700f * 700f)
					{
						continue;
					}
					Vector2 direction = delta.SafeNormalize(Vector2.UnitX * Player.direction);
					int index = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction * 8.5f,
						ModContent.ProjectileType<VeilPolishBolt>(), pulseDamage, 1f, Player.whoAmI, npc.whoAmI + 1);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].DamageType = DamageClass.Generic;
						Main.projectile[index].originalDamage = pulseDamage;
					}
					fired++;
				}
				if (fired > 0)
				{
					_dowsingLensCooldown = 15 * 60;
					SoundEngine.PlaySound(SoundID.Item4, Player.Center);
					for (int i = 0; i < 12; i++)
					{
						float angle = MathHelper.TwoPi * i / 12f;
						Vector2 offset = angle.ToRotationVector2() * 34f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemSapphire, offset.SafeNormalize(Vector2.Zero) * -1.3f, 110, default, 1f);
						dust.noGravity = true;
					}
				}
			}

			if (VeilbloomCharmAccessory && _veilbloomCooldown <= 0 && Player.whoAmI == Main.myPlayer
				&& Player.statLife > 0 && Player.statLife <= Player.statLifeMax2 * 0.6f)
			{
				_veilbloomCooldown = 12 * 60;
				int healAmount = Math.Min(10, Player.statLifeMax2 - Player.statLife);
				if (healAmount > 0)
				{
					Player.statLife += healAmount;
					Player.HealEffect(healAmount);
				}
				NPC bloomTarget = FindNearestEnemy(Player.Center, 620f);
				Vector2 direction = bloomTarget != null
					? (bloomTarget.Center - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction)
					: Vector2.UnitX * Player.direction;
				int bloomDamage = BestClassDamage(12f);
				for (int i = -1; i <= 1; i += 2)
				{
					int index = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction.RotatedBy(i * 0.35f) * 7.5f,
						ModContent.ProjectileType<VeilPolishBolt>(), bloomDamage, 1f, Player.whoAmI, bloomTarget != null ? bloomTarget.whoAmI + 1 : 0f);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].DamageType = DamageClass.Generic;
						Main.projectile[index].originalDamage = bloomDamage;
					}
				}
				SoundEngine.PlaySound(SoundID.Item29, Player.Center);
				for (int i = 0; i < 12; i++)
				{
					float angle = MathHelper.TwoPi * i / 12f;
					Vector2 offset = angle.ToRotationVector2() * 28f;
					Dust dust = Dust.NewDustPerfect(Player.Center + offset, i % 2 == 0 ? DustID.GemTopaz : DustID.PinkTorch,
						offset.SafeNormalize(Vector2.Zero) * -1.4f, 110, default, 1.05f);
					dust.noGravity = true;
				}
			}

			ArmorSetGuard = VeilwardSchools.HasGuardSet(Player);
			ArmorSetHunt = VeilwardSchools.HasHuntSet(Player);
			ArmorSetResonance = VeilwardSchools.HasResonanceSet(Player);
			ArmorSetCommand = VeilwardSchools.HasCommandSet(Player);

			UpdateManaOverflowShield();

			if (ArmorSetGuard && _guardArmorCooldown <= 0 && IsHoldingMeleeWeapon() && !Player.HasBuff(ModContent.BuffType<GuardOpeningBuff>()))
			{
				// Guard armor verb: auto-grant Guard Opening every 12s while holding a melee weapon.
				_guardArmorCooldown = 12 * 60;
				Player.AddBuff(ModContent.BuffType<GuardOpeningBuff>(), 4 * 60);
				if (Player.whoAmI == Main.myPlayer)
				{
					for (int i = 0; i < 10; i++)
					{
						float angle = MathHelper.TwoPi * i / 10f;
						Vector2 offset = angle.ToRotationVector2() * 28f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * -1.4f, 100, default, 1.05f);
						dust.noGravity = true;
					}
				}
			}

			if (ArmorSetCommand)
			{
				// Command armor verb: an extra minion slot for full summon-school sets.
				Player.maxMinions += 1;
			}

			if (SpoolstoneGuardAccessory)
			{
				bool still = Math.Abs(Player.velocity.X) < 0.15f && Math.Abs(Player.velocity.Y) < 0.2f;
				if (still)
				{
					_spoolGuardStillTicks++;
					if (_spoolGuardStillTicks >= 60)
					{
						Player.statDefense += 6;
						Player.noKnockback = true;
						if (Player.whoAmI == Main.myPlayer && Main.rand.NextBool(10))
						{
							Dust dust = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Circular(24f, 30f), DustID.GemTopaz, Vector2.Zero, 120, default, 0.95f);
							dust.noGravity = true;
						}
					}
				}
				else
				{
					_spoolGuardStillTicks = 0;
				}
			}
			else
			{
				_spoolGuardStillTicks = 0;
			}

			if (Player.HasBuff(ModContent.BuffType<LoomResonanceBuff>()))
			{
				Player.statManaMax2 += 20;
				Player.manaRegenBonus += 1;
			}

			if (Player.HasBuff(ModContent.BuffType<EventFocusBuff>()) && AnyVeilwardEventActive())
			{
				Player.GetDamage(DamageClass.Melee) += 0.08f;
				Player.GetDamage(DamageClass.Ranged) += 0.08f;
				Player.GetDamage(DamageClass.Magic) += 0.08f;
				Player.GetDamage(DamageClass.Summon) += 0.08f;
				Player.statDefense += 4;
				Player.moveSpeed += 0.08f;
			}

			if (Player.HasBuff(ModContent.BuffType<HuntMomentumBuff>()))
			{
				// Hunt school feedback: killing a marked enemy refreshes 5s of momentum (+10% move, +8% ranged crit).
				Player.moveSpeed += 0.10f;
				Player.GetCritChance(DamageClass.Ranged) += 8f;
			}

			if (ArchivistLens)
			{
				Player.maxMinions += 1;
			}

			if (MatriarchPlume)
			{
				Player.jumpBoost = true;
				Player.noFallDmg = true;
				Player.slowFall = true;
			}

			if (ReturnedsCharm && _returnedHealCooldown <= 0 && Player.statLife > 0 && Player.statLife <= Player.statLifeMax2 * 0.3f)
			{
				_returnedHealCooldown = 45 * 60;
				int healAmount = Math.Min(80, Player.statLifeMax2 - Player.statLife);
				if (healAmount > 0)
				{
					Player.statLife += healAmount;
					Player.HealEffect(healAmount);
				}
				if (Player.whoAmI == Main.myPlayer)
				{
					SoundEngine.PlaySound(SoundID.Item29, Player.Center);
					for (int i = 0; i < 18; i++)
					{
						float angle = MathHelper.TwoPi * i / 18f;
						Vector2 offset = angle.ToRotationVector2() * 34f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * -1.5f, 100, default, 1.1f);
						dust.noGravity = true;
					}
				}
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
				HandleHit(target, item.DamageType, damageDone, hit.Crit);
			}
		}

		public override void ModifyHitNPCWithItem(Item item, NPC target, ref NPC.HitModifiers modifiers)
		{
			if (Player.HasBuff(ModContent.BuffType<GuardOpeningBuff>()) && !item.IsAir && item.DamageType == DamageClass.Melee)
			{
				// Guard feedback: a successful block empowers the next melee strike to crit automatically.
				modifiers.SetCrit();
				Player.ClearBuff(ModContent.BuffType<GuardOpeningBuff>());
			}
		}

		public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
		{
			PrepareIncomingHit(npc.Center, ref modifiers);
		}

		public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
		{
			PrepareIncomingHit(proj.Center, ref modifiers);
		}

		public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
		{
			ResolveIncomingHit(hurtInfo, npc.Center);
		}

		public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
		{
			ResolveIncomingHit(hurtInfo, proj.Center);
		}

		public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
		{
			if (Player.HasBuff(ModContent.BuffType<GuardOpeningBuff>()) && !proj.minion && !IsPolishProjectile(proj.type)
				&& (proj.DamageType == DamageClass.Melee || proj.CountsAsClass(DamageClass.Melee)))
			{
				modifiers.SetCrit();
				Player.ClearBuff(ModContent.BuffType<GuardOpeningBuff>());
			}
			if (!HuntersSigil || IsPolishProjectile(proj.type) || proj.minion)
			{
				return;
			}
			if (proj.DamageType != DamageClass.Ranged && !proj.CountsAsClass(DamageClass.Ranged))
			{
				return;
			}
			if (target.HasBuff(ModContent.BuffType<HuntMarkBuff>()))
			{
				modifiers.FinalDamage *= 1.12f;
			}
		}

		public override void ProcessTriggers(TriggersSet triggersSet)
		{
			if (!WeaversCommandWhistle || Player.whoAmI != Main.myPlayer)
			{
				return;
			}
			ModKeybind keybind = global::Veilward.Veilward.FocusCommandKeybind;
			if (keybind != null && keybind.JustPressed)
			{
				TryWeaversFocusVolley();
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Player.whoAmI != Main.myPlayer || IsPolishProjectile(proj.type))
			{
				return;
			}
			bool summonProjectile = proj.minion || proj.DamageType == DamageClass.Summon || ProjectileID.Sets.MinionShot[proj.type];
			if (summonProjectile)
			{
				if (Player.HasBuff(ModContent.BuffType<ResonantCallBuff>()) && Main.rand.NextBool(4))
				{
					int boltDamage = BestClassDamage(18f);
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					SpawnProjectile(ModContent.ProjectileType<VeilPolishBolt>(), Player.Center, direction * 7.5f, boltDamage, 1f, DamageClass.Generic);
				}
				if (ChoirHarmonicAccessory)
				{
					_choirHarmonicCounter++;
					if (_choirHarmonicCounter >= 5)
					{
						_choirHarmonicCounter = 0;
						int burstDamage = BestClassDamage(18f);
						int index = SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), target.Center, Vector2.Zero, burstDamage, 1.5f, DamageClass.Summon);
						if (index >= 0 && index < Main.maxProjectiles)
						{
							Main.projectile[index].originalDamage = burstDamage;
						}
					}
				}
				if (MothqueenVeilAccessory)
				{
					_mothqueenVeilCounter++;
					if (_mothqueenVeilCounter >= 5)
					{
						_mothqueenVeilCounter = 0;
						int boltDamage = BestClassDamage(20f);
						Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
						int boltIndex = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction * 10f,
							ModContent.ProjectileType<VeilPolishBolt>(), boltDamage, 1.5f, Player.whoAmI, target.whoAmI + 1);
						if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
						{
							Main.projectile[boltIndex].DamageType = DamageClass.Summon;
							Main.projectile[boltIndex].originalDamage = boltDamage;
						}
					}
				}
				return;
			}
			bool rangedProjectile = proj.DamageType == DamageClass.Ranged || proj.CountsAsClass(DamageClass.Ranged);
			if (rangedProjectile && ArmorSetHunt && _armorHuntMarkCooldown <= 0)
			{
				// Hunt armor verb: every 8s a ranged hit automatically marks the target for 4s.
				_armorHuntMarkCooldown = 8 * 60;
				bool alreadyMarked = target.HasBuff(ModContent.BuffType<HuntMarkBuff>());
				target.AddBuff(ModContent.BuffType<HuntMarkBuff>(), 4 * 60);
				if (!alreadyMarked)
				{
					for (int i = 0; i < 6; i++)
					{
						float angle = MathHelper.TwoPi * i / 6f;
						Vector2 offset = angle.ToRotationVector2() * 14f;
						Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.PinkTorch, offset.SafeNormalize(Vector2.Zero) * -1.1f, 110, default, 0.9f);
						dust.noGravity = true;
					}
				}
			}
			if (HuntersSigil && rangedProjectile)
			{
				bool hadMark = target.HasBuff(ModContent.BuffType<HuntMarkBuff>());
				target.AddBuff(ModContent.BuffType<HuntMarkBuff>(), 6 * 60);
				if (!hadMark)
				{
					for (int i = 0; i < 8; i++)
					{
						float angle = MathHelper.TwoPi * i / 8f;
						Vector2 offset = angle.ToRotationVector2() * 14f;
						Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.PinkTorch, offset.SafeNormalize(Vector2.Zero) * -1.2f, 110, default, 1f);
						dust.noGravity = true;
					}
				}
				if (hit.Crit && hadMark && _markCritCooldown <= 0)
				{
					_markCritCooldown = HunterMarkCritCooldownTicks;
					int boltDamage = BestClassDamage(16f);
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					int boltIndex = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction * 10f,
						ModContent.ProjectileType<VeilPolishBolt>(), boltDamage, 1.5f, Player.whoAmI, target.whoAmI + 1);
					if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
					{
						Main.projectile[boltIndex].DamageType = DamageClass.Ranged;
						Main.projectile[boltIndex].originalDamage = boltDamage;
					}
				}
			}
			if (MothqueenVeilAccessory && rangedProjectile)
			{
				_mothqueenVeilCounter++;
				if (_mothqueenVeilCounter >= 5)
				{
					_mothqueenVeilCounter = 0;
					int boltDamage = BestClassDamage(20f);
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					int boltIndex = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction * 10f,
						ModContent.ProjectileType<VeilPolishBolt>(), boltDamage, 1.5f, Player.whoAmI, target.whoAmI + 1);
					if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
					{
						Main.projectile[boltIndex].DamageType = DamageClass.Ranged;
						Main.projectile[boltIndex].originalDamage = boltDamage;
					}
				}
			}
			if (NeedlefangBandAccessory && rangedProjectile)
			{
				_needlefangBandCounter++;
				if (_needlefangBandCounter >= 5)
				{
					_needlefangBandCounter = 0;
					int burstDamage = BestClassDamage(16f);
					int index = SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), target.Center, Vector2.Zero, burstDamage, 1.5f, DamageClass.Ranged);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].originalDamage = burstDamage;
					}
				}
			}
			HandleHit(target, proj.DamageType, damageDone, hit.Crit);
		}

		private void PrepareIncomingHit(Vector2 sourcePosition, ref Player.HurtModifiers modifiers)
		{
			_counterArmed = false;
			_shieldArmed = false;
			_aegisArmed = false;
			if (LoomguardCounter && _counterCooldown <= 0 && IsHoldingMeleeWeapon())
			{
				// Guard school: face-agnostic 30% block + immediate counter slash on a 6s cooldown.
				modifiers.FinalDamage *= 0.70f;
				_counterArmed = true;
			}
			if (AscendantAegisAccessory && _ascendantAegisCooldown <= 0)
			{
				// Ascendant Aegis: one charged barrier absorbs 30% of a hit and answers with a tracking bolt.
				modifiers.FinalDamage *= 0.70f;
				_aegisArmed = true;
			}
			if ((ManaOverflowMantle || ArmorSetResonance) && _manaShield > 0)
			{
				// Resonance school: overflow mana shield absorbs up to 30% of the hit and spends 8 shield on hit.
				float reduction = Math.Min(ManaShieldMaxReduction, _manaShield * 0.01f);
				modifiers.FinalDamage *= 1f - reduction;
				_shieldArmed = true;
			}
		}

		private void ResolveIncomingHit(Player.HurtInfo hurtInfo, Vector2 sourcePosition)
		{
			if (hurtInfo.Cancelled)
			{
				_counterArmed = false;
				_shieldArmed = false;
				_aegisArmed = false;
				return;
			}
			if (ColossusBeltAccessory && _colossusBeltCooldown <= 0)
			{
				_colossusBeltHits++;
				if (_colossusBeltHits >= 3)
				{
					_colossusBeltHits = 0;
					_colossusBeltCooldown = 10 * 60;
					_colossusBeltGuardTicks = 4 * 60;
					int quakeDamage = BestClassDamage(24f);
					int quakeIndex = SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), Player.Center, Vector2.Zero, quakeDamage, 3f, DamageClass.Melee);
					if (quakeIndex >= 0 && quakeIndex < Main.maxProjectiles)
					{
						Main.projectile[quakeIndex].scale = 1.4f;
						Main.projectile[quakeIndex].originalDamage = quakeDamage;
					}
					if (Player.whoAmI == Main.myPlayer)
					{
						SoundEngine.PlaySound(SoundID.Item14, Player.Center);
						for (int i = 0; i < 14; i++)
						{
							float angle = MathHelper.TwoPi * i / 14f;
							Vector2 offset = angle.ToRotationVector2() * 34f;
							Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemTopaz, offset.SafeNormalize(Vector2.Zero) * -1.7f, 110, default, 1.1f);
							dust.noGravity = true;
						}
					}
				}
			}
			if (_aegisArmed && AscendantAegisAccessory && _ascendantAegisCooldown <= 0)
			{
				_ascendantAegisCooldown = 18 * 60;
				NPC aegisTarget = FindNearestEnemy(Player.Center, 700f);
				Vector2 aegisDirection = aegisTarget != null
					? (aegisTarget.Center - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction)
					: Vector2.UnitX * Player.direction;
				int aegisDamage = BestClassDamage(24f);
				int aegisIndex = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center + aegisDirection * 16f,
					aegisDirection * 9f, ModContent.ProjectileType<VeilPolishBolt>(), aegisDamage, 1.5f, Player.whoAmI,
					aegisTarget != null ? aegisTarget.whoAmI + 1 : 0f);
				if (aegisIndex >= 0 && aegisIndex < Main.maxProjectiles)
				{
					Main.projectile[aegisIndex].DamageType = DamageClass.Magic;
					Main.projectile[aegisIndex].originalDamage = aegisDamage;
				}
				if (Player.whoAmI == Main.myPlayer)
				{
					SoundEngine.PlaySound(SoundID.Item20, Player.Center);
					for (int i = 0; i < 12; i++)
					{
						float angle = MathHelper.TwoPi * i / 12f;
						Vector2 offset = angle.ToRotationVector2() * 30f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * -1.6f, 110, default, 1.05f);
						dust.noGravity = true;
					}
				}
			}
			if (_counterArmed && LoomguardCounter && _counterCooldown <= 0)
			{
				_counterCooldown = LoomguardCounterCooldownTicks;
				Vector2 direction = (sourcePosition - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);
				int counterDamage = BestClassDamage(26f);
				int counterIndex = SpawnProjectile(ModContent.ProjectileType<VeilPolishBolt>(), Player.Center + direction * 14f, direction * 9.5f, counterDamage, 2f, DamageClass.Melee);
				if (counterIndex >= 0 && counterIndex < Main.maxProjectiles)
				{
					// Guard feedback: the counter bolt penetrates one extra target.
					Main.projectile[counterIndex].penetrate = Math.Max(2, Main.projectile[counterIndex].penetrate + 1);
					Main.projectile[counterIndex].originalDamage = counterDamage;
				}
				// Guard feedback: the successful block guarantees a crit on the next melee hit (4s window).
				Player.AddBuff(ModContent.BuffType<GuardOpeningBuff>(), 4 * 60);
				if (Player.whoAmI == Main.myPlayer)
				{
					SoundEngine.PlaySound(SoundID.Item20, Player.Center);
					for (int i = 0; i < 10; i++)
					{
						float angle = MathHelper.TwoPi * i / 10f;
						Vector2 offset = angle.ToRotationVector2() * 26f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * -1.8f, 100, default, 1.15f);
						dust.noGravity = true;
					}
				}
			}
			if (_shieldArmed && (ManaOverflowMantle || ArmorSetResonance) && _manaShield > 0)
			{
				bool fullShield = ManaOverflowMantle && _manaShield >= ManaShieldCap;
				_manaShield = Math.Max(0, _manaShield - ManaShieldHitCost);
				_manaShieldTimer = 45;
				if (Player.whoAmI == Main.myPlayer)
				{
					SoundEngine.PlaySound(SoundID.Item29, Player.Center);
					for (int i = 0; i < 12; i++)
					{
						float angle = MathHelper.TwoPi * i / 12f;
						Vector2 offset = angle.ToRotationVector2() * 34f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemSapphire, offset.SafeNormalize(Vector2.Zero) * -2f, 100, default, 1.15f);
						dust.noGravity = true;
					}
				}
				if (fullShield)
				{
					// Resonance feedback: a full overflow shield detonates a free echo burst when hit.
					NPC target = FindNearestEnemy(Player.Center, 560f);
					Vector2 burstPosition = target != null ? target.Center : Player.Center;
					int burstDamage = BestClassDamage(30f);
					int index = SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), burstPosition, Vector2.Zero, burstDamage, 2f, DamageClass.Magic);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].originalDamage = burstDamage;
					}
					if (Player.whoAmI == Main.myPlayer)
					{
						SoundEngine.PlaySound(SoundID.Item14, burstPosition);
						for (int i = 0; i < 18; i++)
						{
							float angle = MathHelper.TwoPi * i / 18f;
							Vector2 offset = angle.ToRotationVector2() * 44f;
							Dust dust = Dust.NewDustPerfect(burstPosition + offset, DustID.GemSapphire, offset.SafeNormalize(Vector2.Zero) * -1.8f, 100, default, 1.2f);
							dust.noGravity = true;
						}
					}
				}
			}
			if (FrayedCrystalRingAccessory && _crystalRingCooldown <= 0)
			{
				_crystalRingCooldown = 6 * 60;
				Vector2 direction = (sourcePosition - Player.Center).SafeNormalize(Vector2.UnitX * Player.direction);
				int burstDamage = BestClassDamage(18f);
				for (int i = -1; i <= 1; i++)
				{
					int index = SpawnProjectile(ModContent.ProjectileType<VeilPolishBolt>(), Player.Center + direction * 18f, direction.RotatedBy(i * 0.35f) * 8f, burstDamage, 1f, DamageClass.Generic);
					if (index >= 0 && index < Main.maxProjectiles)
					{
						Main.projectile[index].originalDamage = burstDamage;
					}
				}
				if (Player.whoAmI == Main.myPlayer)
				{
					for (int i = 0; i < 10; i++)
					{
						float angle = MathHelper.TwoPi * i / 10f;
						Vector2 offset = angle.ToRotationVector2() * 26f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemRuby, offset.SafeNormalize(Vector2.Zero) * -1.5f, 110, default, 1.05f);
						dust.noGravity = true;
					}
				}
			}
			_counterArmed = false;
			_shieldArmed = false;
			_aegisArmed = false;
		}

		private void UpdateManaOverflowShield()
		{
			int maxShield = ManaOverflowMantle ? ManaShieldCap : (ArmorSetResonance ? ResonanceArmorShieldCap : 0);
			if (maxShield <= 0 || Player.dead)
			{
				if (_manaShield > 0)
				{
					_manaShield = Math.Max(0, _manaShield - 2);
				}
				return;
			}
			if (Player.statMana >= Player.statManaMax2 && _manaShield < maxShield)
			{
				if (_manaShieldTimer <= 0)
				{
					_manaShield = Math.Min(maxShield, _manaShield + ManaShieldPerPulse);
					_manaShieldTimer = ManaShieldPulseTicks;
					if (Player.whoAmI == Main.myPlayer)
					{
						if (_manaShield >= maxShield)
						{
							SoundEngine.PlaySound(SoundID.Item4, Player.Center);
						}
						Dust dust = Dust.NewDustPerfect(Player.Center + Main.rand.NextVector2Circular(22f, 28f), DustID.GemSapphire, Vector2.UnitY * -0.8f, 120, default, 1f);
						dust.noGravity = true;
					}
				}
			}
			else if (_manaShield > 0 && _manaShieldTimer <= 0)
			{
				_manaShield = Math.Max(0, _manaShield - 2);
				_manaShieldTimer = 45;
			}
			if (_manaShield > 0 && Player.whoAmI == Main.myPlayer && Main.rand.NextBool(8))
			{
				float angle = Main.rand.NextFloat(MathHelper.TwoPi);
				Vector2 offset = angle.ToRotationVector2() * 36f;
				Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemSapphire, offset.SafeNormalize(Vector2.Zero) * -0.8f, 120, default, 0.95f);
				dust.noGravity = true;
			}
		}

		private bool IsHoldingMeleeWeapon()
		{
			return !Player.HeldItem.IsAir && Player.HeldItem.DamageType == DamageClass.Melee;
		}

		private void TryWeaversFocusVolley()
		{
			if (_focusCooldown > 0)
			{
				return;
			}
			NPC target = FindNearestEnemy(Main.MouseWorld, 1200f);
			target ??= FindNearestEnemy(Player.Center, 1000f);
			if (target == null)
			{
				return;
			}
			int fired = 0;
			int boltType = ModContent.ProjectileType<VeilPolishBolt>();
			int boltDamage = Math.Max(1, (int)Player.GetTotalDamage(DamageClass.Summon).ApplyTo(15f));
			for (int i = 0; i < Main.maxProjectiles && fired < 8; i++)
			{
				Projectile minion = Main.projectile[i];
				if (minion == null || !minion.active || minion.owner != Player.whoAmI)
				{
					continue;
				}
				if (!minion.minion && minion.DamageType != DamageClass.Summon)
				{
					continue;
				}
				Vector2 direction = (target.Center - minion.Center).SafeNormalize(Vector2.UnitX);
				int index = Projectile.NewProjectile(Player.GetSource_FromThis(), minion.Center, direction * 9f, boltType, boltDamage, 1f, Player.whoAmI, target.whoAmI + 1);
				if (index >= 0 && index < Main.maxProjectiles)
				{
					Main.projectile[index].DamageType = DamageClass.Summon;
					Main.projectile[index].originalDamage = boltDamage;
				}
				fired++;
			}
			if (fired == 0)
			{
				return;
			}
			_focusCooldown = WeaversFocusCooldownTicks;
			// Command feedback: after a focus order all minions attack 20% faster for 3 seconds.
			Player.AddBuff(ModContent.BuffType<CommandersOrdersBuff>(), 3 * 60);
			if (Player.whoAmI == Main.myPlayer)
			{
				SoundEngine.PlaySound(SoundID.Item4, target.Center);
				for (int i = 0; i < 12; i++)
				{
					float angle = MathHelper.TwoPi * i / 12f;
					Vector2 offset = angle.ToRotationVector2() * 30f;
					Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -1.6f, 110, default, 1.1f);
					dust.noGravity = true;
				}
			}
		}

		private void HandleHit(NPC target, DamageClass damageClass, int damageDone, bool crit)
		{
			bool meleeOrRanged = damageClass == DamageClass.Melee || damageClass == DamageClass.Ranged;
			int procDamage = BestClassDamage(18f);

			if (HeraldsEmblemAccessory && crit)
			{
				_heraldsEmblemCritCounter++;
				if (_heraldsEmblemCritCounter >= 4)
				{
					_heraldsEmblemCritCounter = 0;
					int boltDamage = BestClassDamage(18f);
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					for (int i = -1; i <= 1; i += 2)
					{
						int boltIndex = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction.RotatedBy(i * 0.22f) * 8f,
							ModContent.ProjectileType<VeilPolishBolt>(), boltDamage, 1f, Player.whoAmI, target.whoAmI + 1);
						if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
						{
							Main.projectile[boltIndex].DamageType = DamageClass.Generic;
							Main.projectile[boltIndex].originalDamage = boltDamage;
						}
					}
					if (Player.whoAmI == Main.myPlayer)
					{
						SoundEngine.PlaySound(SoundID.Item20, target.Center);
						for (int i = 0; i < 10; i++)
						{
							float angle = MathHelper.TwoPi * i / 10f;
							Vector2 offset = angle.ToRotationVector2() * 20f;
							Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.PinkTorch, offset.SafeNormalize(Vector2.Zero) * -1.2f, 110, default, 0.95f);
							dust.noGravity = true;
						}
					}
				}
			}

			if (OracleSightAccessory && crit)
			{
				_oracleSightCritCounter++;
				if (_oracleSightCritCounter >= 5)
				{
					_oracleSightCritCounter = 0;
					Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + 5);
					if (Player.whoAmI == Main.myPlayer)
					{
						Player.ManaEffect(5);
					}
					int boltDamage = BestClassDamage(20f);
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					int boltIndex = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction * 10f,
						ModContent.ProjectileType<VeilPolishBolt>(), boltDamage, 1f, Player.whoAmI, target.whoAmI + 1);
					if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
					{
						Main.projectile[boltIndex].DamageType = DamageClass.Magic;
						Main.projectile[boltIndex].originalDamage = boltDamage;
					}
					if (Player.whoAmI == Main.myPlayer)
					{
						SoundEngine.PlaySound(SoundID.Item29, Player.Center);
					}
				}
			}

			if (UnwovenCrownBandAccessory)
			{
				_unwovenCrownCounter++;
				if (_unwovenCrownCounter >= 6)
				{
					_unwovenCrownCounter = 0;
					int burstDamage = BestClassDamage(26f);
					int burstIndex = SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), target.Center, Vector2.Zero, burstDamage, 2f, DamageClass.Generic);
					if (burstIndex >= 0 && burstIndex < Main.maxProjectiles)
					{
						Main.projectile[burstIndex].scale = 1.2f;
						Main.projectile[burstIndex].originalDamage = burstDamage;
					}
					if (Player.whoAmI == Main.myPlayer)
					{
						SoundEngine.PlaySound(SoundID.Item14, target.Center);
						for (int i = 0; i < 12; i++)
						{
							float angle = MathHelper.TwoPi * i / 12f;
							Vector2 offset = angle.ToRotationVector2() * 26f;
							Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.GemAmethyst, offset.SafeNormalize(Vector2.Zero) * -1.4f, 110, default, 1.05f);
							dust.noGravity = true;
						}
					}
				}
			}

			if (FinalFrayCharmAccessory)
			{
				_finalFrayCharmCounter++;
				if (_finalFrayCharmCounter >= 8)
				{
					_finalFrayCharmCounter = 0;
					int healAmount = Math.Min(6, Player.statLifeMax2 - Player.statLife);
					if (healAmount > 0)
					{
						Player.statLife += healAmount;
						Player.HealEffect(healAmount);
					}
					int burstDamage = BestClassDamage(28f);
					int burstIndex = SpawnProjectile(ModContent.ProjectileType<VeilPolishEchoBurst>(), target.Center, Vector2.Zero, burstDamage, 2f, DamageClass.Generic);
					if (burstIndex >= 0 && burstIndex < Main.maxProjectiles)
					{
						Main.projectile[burstIndex].scale = 1.3f;
						Main.projectile[burstIndex].originalDamage = burstDamage;
					}
					if (Player.whoAmI == Main.myPlayer)
					{
						SoundEngine.PlaySound(SoundID.Item29, Player.Center);
						for (int i = 0; i < 14; i++)
						{
							float angle = MathHelper.TwoPi * i / 14f;
							Vector2 offset = angle.ToRotationVector2() * 30f;
							Dust dust = Dust.NewDustPerfect(target.Center + offset, DustID.GemDiamond, offset.SafeNormalize(Vector2.Zero) * -1.5f, 110, default, 1.1f);
							dust.noGravity = true;
						}
					}
				}
			}

			if (StarspindleFocusAccessory && damageClass == DamageClass.Magic)
			{
				_starFocusCounter++;
				if (_starFocusCounter >= 6)
				{
					_starFocusCounter = 0;
					Player.statMana = Math.Min(Player.statManaMax2, Player.statMana + 10);
					int boltDamage = BestClassDamage(18f);
					Vector2 direction = (target.Center - Player.Center).SafeNormalize(Vector2.UnitX);
					int boltIndex = Projectile.NewProjectile(Player.GetSource_FromThis(), Player.Center, direction * 9f,
						ModContent.ProjectileType<VeilPolishBolt>(), boltDamage, 1f, Player.whoAmI, target.whoAmI + 1);
					if (boltIndex >= 0 && boltIndex < Main.maxProjectiles)
					{
						Main.projectile[boltIndex].DamageType = DamageClass.Magic;
						Main.projectile[boltIndex].originalDamage = boltDamage;
					}
				}
			}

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
			if (UnravelersTear && _tearCooldown <= 0)
			{
				_tearCooldown = 60 * 90;
				Player.statLife = 1;
				Player.immune = true;
				Player.immuneTime = Math.Max(Player.immuneTime, 120);
				SuppressDeathEffects(ref playSound, ref genDust);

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

			if (Player.HasBuff(ModContent.BuffType<LastStandBuff>()))
			{
				Player.ClearBuff(ModContent.BuffType<LastStandBuff>());
				Player.statLife = 1;
				Player.immune = true;
				Player.immuneTime = Math.Max(Player.immuneTime, 100);
				SuppressDeathEffects(ref playSound, ref genDust);

				if (Player.whoAmI == Main.myPlayer)
				{
					SoundEngine.PlaySound(SoundID.Item14, Player.Center);
					int boltDamage = BestClassDamage(26f);
					int boltType = ModContent.ProjectileType<VeilPolishBolt>();
					for (int i = 0; i < 8; i++)
					{
						float angle = MathHelper.TwoPi * i / 8f + Main.rand.NextFloat(0.2f);
						SpawnProjectile(boltType, Player.Center, angle.ToRotationVector2() * 6.8f, boltDamage, 1.5f, DamageClass.Generic);
					}
					for (int i = 0; i < 28; i++)
					{
						float angle = MathHelper.TwoPi * i / 28f;
						Vector2 offset = angle.ToRotationVector2() * 42f;
						Dust dust = Dust.NewDustPerfect(Player.Center + offset, DustID.GemTopaz, offset.SafeNormalize(Vector2.Zero) * -2f, 100, default, 1.25f);
						dust.noGravity = true;
					}
				}

				return false;
			}

			return true;
		}

		private static void SuppressDeathEffects(ref bool playSound, ref bool genDust)
		{
			if (playSound)
			{
				playSound = false;
			}
			if (genDust)
			{
				genDust = false;
			}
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
