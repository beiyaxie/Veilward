using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class HandshardSummon : VeilwardSummonWeapon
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
			Item.damage = 22;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 14;
			Item.knockBack = 2.5f;
			Item.buffType = ModContent.BuffType<HandshardMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<HandshardMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnraveledKnot>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 3)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
