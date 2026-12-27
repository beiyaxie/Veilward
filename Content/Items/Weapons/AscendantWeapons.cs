using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;

namespace Veilward.Content.Items.Weapons
{
	public class AscendantLoomblade : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 52;
			Item.height = 52;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.damage = 140;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 9f;
			Item.scale = 1.4f;
			Item.shoot = ModContent.ProjectileType<AscendantSlashProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 15);
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			Vector2 direction = velocity.SafeNormalize(Vector2.UnitX * player.direction);
			Projectile.NewProjectile(source, position, direction * 14f, ModContent.ProjectileType<AscendantSlashProjectile>(), (int)(damage * 0.7f), knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class LoomguardRepeater : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 46;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 15;
			Item.useTime = 15;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 90;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.shoot = ModContent.ProjectileType<AscendantBoltProjectile>();
			Item.shootSpeed = 18f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 15);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class AscendantWarpStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 42;
			Item.height = 42;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 110;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 28;
			Item.knockBack = 5f;
			Item.shoot = ModContent.ProjectileType<AscendantWarpLanceProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 15);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class LoomguardSentinelStaff : VeilwardSummonWeapon
	{
		public override void SetDefaults()
		{
			Item.width = 42;
			Item.height = 42;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 38;
			Item.useTime = 38;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 66;
			Item.DamageType = DamageClass.Summon;
			Item.mana = 28;
			Item.knockBack = 4f;
			Item.buffType = ModContent.BuffType<LoomguardSentinelMinionBuff>();
			Item.buffTime = 3600;
			Item.shoot = ModContent.ProjectileType<LoomguardSentinelMinionProjectile>();
			Item.shootSpeed = 10f;
			Item.UseSound = SoundID.Item44;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 15);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<Spoolstone>(), 5)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 5)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class AscendantThread : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 42;
			Item.height = 42;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 22;
			Item.useTime = 22;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 72;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.shoot = ModContent.ProjectileType<AscendantThreadProjectile>();
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 15);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedSilk>(), 4)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
