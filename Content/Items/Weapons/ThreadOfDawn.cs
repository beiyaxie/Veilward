using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Projectiles;
using Veilward.Systems.Weave;

namespace Veilward.Content.Items.Weapons
{
	public class ThreadOfDawn : ModItem, IWeaveItem
	{
		public int WovenStacksOnHit => 1;
		public float TensionOnHit => 8f;

		public override void SetStaticDefaults()
		{
			ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
		}

		public override void SetDefaults()
		{
			Item.width = 26;
			Item.height = 26;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.autoReuse = true;
			Item.noMelee = true;
			Item.damage = 15;
			Item.DamageType = DamageClass.Magic;
			Item.mana = 5;
			Item.knockBack = 2.5f;
			Item.shoot = ModContent.ProjectileType<ThreadOfDawnProjectile>();
			Item.shootSpeed = 11f;
			Item.UseSound = SoundID.Item20;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 60);
		}

		public override bool AltFunctionUse(Player player)
		{
			return true;
		}

		public override bool? UseItem(Player player)
		{
			if (player.altFunctionUse == 2)
			{
				WeaveHelper.TrySever(player);
				return true;
			}
			return null;
		}

		public override void AddRecipes()
		{
			CreateRecipe()
				.AddIngredient(ModContent.ItemType<MothlightDust>(), 1)
				.AddIngredient(ModContent.ItemType<GossamerSilk>(), 2)
				.AddIngredient(ModContent.ItemType<MothAmber>(), 1)
				.AddTile(TileID.Anvils)
				.Register();
		}
	}
}
