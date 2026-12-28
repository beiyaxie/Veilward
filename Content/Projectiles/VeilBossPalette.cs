using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	/// <summary>
	/// Shared boss colour palette used to tint the four generic supplemental projectile types
	/// (spiral bolt, homing mote, serpent bolt, thread mine) per boss theme.
	/// Slot values can carry an optional finale flag (slot + FinaleSlotOffset) so the final
	/// 30% phase can visually deepen supplemental projectiles as a clear danger signal.
	/// </summary>
	public static class VeilBossPalette
	{
		public const int FinaleSlotOffset = 100;

		public static int EncodeSlot(int slot, bool finale)
		{
			slot = Math.Clamp(slot, 1, 16);
			return finale ? slot + FinaleSlotOffset : slot;
		}

		public static int DecodeSlot(int encoded)
		{
			if (encoded <= 0)
			{
				return 1;
			}
			int slot = encoded % FinaleSlotOffset;
			return slot <= 0 ? 1 : Math.Clamp(slot, 1, 16);
		}

		public static bool IsFinaleEncoded(int encoded)
		{
			return encoded >= FinaleSlotOffset;
		}

		public static Color GetColor(int slot)
		{
			return slot switch
			{
				1 => new Color(255, 220, 120),
				2 => new Color(180, 230, 255),
				3 => new Color(130, 170, 255),
				4 => new Color(255, 130, 190),
				5 => new Color(120, 255, 190),
				6 => new Color(255, 190, 110),
				7 => new Color(210, 150, 255),
				8 => new Color(255, 150, 110),
				9 => new Color(245, 150, 255),
				10 => new Color(255, 235, 160),
				11 => new Color(255, 180, 110),
				12 => new Color(140, 220, 255),
				13 => new Color(255, 160, 220),
				14 => new Color(200, 160, 255),
				15 => new Color(255, 215, 130),
				16 => new Color(235, 210, 255),
				_ => new Color(220, 180, 255)
			};
		}

		public static int GetDust(int slot)
		{
			return slot switch
			{
				1 => DustID.GemTopaz,
				2 => DustID.GemDiamond,
				3 => DustID.GemSapphire,
				4 => DustID.GemRuby,
				5 => DustID.GemEmerald,
				6 => DustID.GoldCoin,
				7 => DustID.GemAmethyst,
				8 => DustID.Torch,
				9 => DustID.PinkTorch,
				10 => DustID.GemDiamond,
				11 => DustID.GemEmerald,
				12 => DustID.GemSapphire,
				13 => DustID.GemRuby,
				14 => DustID.GemAmethyst,
				15 => DustID.GoldCoin,
				_ => DustID.GemAmethyst
			};
		}

		public static Color GetColorFromEncoded(int encoded)
		{
			Color color = GetColor(DecodeSlot(encoded));
			if (IsFinaleEncoded(encoded))
			{
				// Final-phase supplemental projectiles are visibly darker and more saturated.
				color = new Color((int)(color.R * 0.78f), (int)(color.G * 0.78f), (int)(color.B * 0.84f));
			}
			return color;
		}

		public static Color GetProjectileColor(Projectile projectile)
		{
			return GetColorFromEncoded((int)projectile.ai[2]);
		}

		public static int GetProjectileDust(Projectile projectile)
		{
			return GetDust(DecodeSlot((int)projectile.ai[2]));
		}
	}
}
