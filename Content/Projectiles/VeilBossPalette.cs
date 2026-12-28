using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Projectiles
{
	/// <summary>
	/// Shared boss colour palette used to tint the four generic supplemental projectile types
	/// (spiral bolt, homing mote, serpent bolt, thread mine) per boss theme.
	/// </summary>
	public static class VeilBossPalette
	{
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

		public static Color GetProjectileColor(Projectile projectile)
		{
			int slot = (int)projectile.ai[2];
			if (slot <= 0)
			{
				slot = 1;
			}
			return GetColor(slot);
		}

		public static int GetProjectileDust(Projectile projectile)
		{
			int slot = (int)projectile.ai[2];
			if (slot <= 0)
			{
				slot = 1;
			}
			return GetDust(slot);
		}
	}
}
