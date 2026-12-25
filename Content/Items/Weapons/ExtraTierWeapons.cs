using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.Items.Weapons
{
	public class GossamerLongbow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 30;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 22;
			Item.useTime = 22;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 22;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 3f;
			Item.useAmmo = AmmoID.Arrow;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.shootSpeed = 9f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 70);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothlightDust>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 4)
				.AddIngredient(ModContent.ItemType<GossamerCloth>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class NeedlefangGlaive : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 44;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.damage = 34;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 6f;
			Item.scale = 1.25f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<NeedleFang>(), 1)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class WardensScepter : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 28;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 10;
			Item.knockBack = 3f;
			Item.shoot = ProjectileID.MagicMissile;
			Item.shootSpeed = 11f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<WardensWeft>(), 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class FrayedHandCrossbow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 38;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.useAmmo = AmmoID.Bullet;
			Item.shoot = ProjectileID.Bullet;
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 2);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnraveledKnot>(), 1)
				.AddIngredient(ModContent.ItemType<FrayedCrystal>(), 4)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 2)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}

	public class WraithsGlaive : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 48;
			Item.height = 48;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.damage = 70;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 7f;
			Item.scale = 1.35f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpindleWraithCore>(), 1)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class SpoolwyrmLauncher : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 38;
			Item.height = 28;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 60;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 4f;
			Item.useAmmo = AmmoID.Arrow;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.shootSpeed = 13f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 3);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<SpoolwyrmScale>(), 1)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class ChoirHymnStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 34;
			Item.height = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 80;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 22;
			Item.knockBack = 4f;
			Item.shoot = ProjectileID.WaterBolt;
			Item.shootSpeed = 11f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 4);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ChoirShard>(), 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class ColossusWarhammer : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 50;
			Item.height = 50;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 40;
			Item.useTime = 40;
			Item.autoReuse = true;
			Item.damage = 115;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 10f;
			Item.scale = 1.5f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 5);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<ColossusStitch>(), 1)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 4)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class HeraldsRiftStaff : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 36;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 95;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 24;
			Item.knockBack = 5f;
			Item.shoot = ProjectileID.MagicMissile;
			Item.shootSpeed = 12f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Pink;
			Item.value = Item.buyPrice(gold: 6);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<HeraldsFray>(), 1)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 4)
				.AddIngredient(ModContent.ItemType<SpoolsteelBar>(), 3)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}

	public class AscendantShardBow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 40;
			Item.height = 34;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 22;
			Item.useTime = 22;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 135;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 5f;
			Item.useAmmo = AmmoID.Arrow;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.shootSpeed = 16f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 12);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 3)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class MothqueenGlaive : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 54;
			Item.height = 54;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.damage = 190;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 9f;
			Item.scale = 1.5f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 16);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothqueenScale>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 3)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class StarspindleWand : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 38;
			Item.height = 38;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 24;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 150;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 30;
			Item.knockBack = 6f;
			Item.shoot = ProjectileID.MagicMissile;
			Item.shootSpeed = 14f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 18);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<StarSpindleCore>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 4)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 3)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class OracleDuskBlade : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 56;
			Item.height = 56;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.damage = 230;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 10f;
			Item.scale = 1.55f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 22);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<OraclesEye>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 4)
				.AddIngredient(ModContent.ItemType<PrismThread>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class EchoingLongbow : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 44;
			Item.height = 36;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 18;
			Item.useTime = 18;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 170;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 5f;
			Item.useAmmo = AmmoID.Arrow;
			Item.shoot = ProjectileID.WoodenArrowFriendly;
			Item.shootSpeed = 18f;
			Item.UseSound = SoundID.Item5;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 26);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<EchoingFray>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 4)
				.AddIngredient(ModContent.ItemType<TapestryThread>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class UnwovenKingsHalberd : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 60;
			Item.height = 60;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 28;
			Item.useTime = 28;
			Item.autoReuse = true;
			Item.damage = 270;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 12f;
			Item.scale = 1.65f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 30);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<UnwovenCrownShard>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 5)
				.AddIngredient(ModContent.ItemType<TrialThread>(), 2)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class TapestryBreaker : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 62;
			Item.height = 62;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 26;
			Item.useTime = 26;
			Item.autoReuse = true;
			Item.damage = 300;
			Item.DamageType = DamageClass.Melee;
			Item.knockBack = 12f;
			Item.scale = 1.7f;
			Item.UseSound = SoundID.Item1;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 40);
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TheFinalFray>(), 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 6)
				.AddIngredient(ModContent.ItemType<TrialThread>(), 6)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}
}
