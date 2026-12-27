using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class MothlingStaff : VeilwardSummonWeapon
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
			Item.damage = 11;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 10;
			Item.knockBack = 2f;
			Item.buffType = ModContent.BuffType<MothlingMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<MothlingMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 60);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothlightDust>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 4)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
