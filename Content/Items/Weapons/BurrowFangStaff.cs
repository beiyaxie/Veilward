using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class BurrowFangStaff : VeilwardSummonWeapon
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
			Item.damage = 14;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 10;
			Item.knockBack = 2f;
			Item.buffType = ModContent.BuffType<BurrowFangMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<BurrowFangMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 4)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
