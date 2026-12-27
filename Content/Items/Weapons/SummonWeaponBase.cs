using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Weapons
{
	/// <summary>
	/// Common summon staff base: spawns the minion projectile with originalDamage preserved so Terraria
	/// scales minion damage from the weapon's base damage, and applies the minion buff.
	/// </summary>
	public abstract class VeilwardSummonWeapon : ModItem
	{
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			player.AddBuff(Item.buffType, Item.buffTime);
			Projectile minion = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
			minion.originalDamage = Item.damage;
			return false;
		}
	}
}
