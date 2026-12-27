using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class LoomSentinelStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 30;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 36;
			Item.useTime = 36;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 18;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 12;
			Item.knockBack = 2.5f;
			Item.buffType = ModContent.BuffType<LoomSentinelMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<LoomSentinelMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
