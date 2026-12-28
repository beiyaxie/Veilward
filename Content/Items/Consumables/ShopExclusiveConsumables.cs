using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Content.Items.Consumables
{
	/// <summary>
	/// Five shop-exclusive utility consumables (9AG/9AK) so each main vendor has unique, thematic stock
	/// instead of only vanilla items. Sold only by their respective NPCs.
	/// </summary>
	public class WeaversTraceChalk : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item4;
			Item.buffType = BuffID.Spelunker;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override bool? UseItem(Player player)
		{
			player.AddBuff(BuffID.Spelunker, 60 * 60 * 4);
			player.AddBuff(BuffID.Builder, 60 * 60 * 4);
			return true;
		}
	}

	public class MothkeepersLantern : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item4;
			Item.buffType = BuffID.NightOwl;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 90);
		}

		public override bool? UseItem(Player player)
		{
			player.AddBuff(BuffID.NightOwl, 60 * 60 * 4);
			player.AddBuff(BuffID.Shine, 60 * 60 * 4);
			return true;
		}
	}

	public class SpindlewrightsWhetstone : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item4;
			Item.buffType = BuffID.Sharpened;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.buyPrice(gold: 1);
		}

		public override bool? UseItem(Player player)
		{
			player.AddBuff(BuffID.Sharpened, 60 * 60 * 4);
			player.AddBuff(BuffID.Mining, 60 * 60 * 4);
			return true;
		}
	}

	public class ArchivistsFieldLens : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item4;
			Item.buffType = BuffID.Hunter;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.buyPrice(gold: 1, silver: 20);
		}

		public override bool? UseItem(Player player)
		{
			player.AddBuff(BuffID.Hunter, 60 * 60 * 4);
			player.AddBuff(BuffID.Dangersense, 60 * 60 * 4);
			return true;
		}
	}

	public class ReturnedsWaylight : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 20;
			Item.height = 20;
			Item.maxStack = 30;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.UseSound = SoundID.Item4;
			Item.buffType = BuffID.Endurance;
			Item.buffTime = 60 * 60 * 4;
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.buyPrice(gold: 1, silver: 50);
		}

		public override bool? UseItem(Player player)
		{
			player.AddBuff(BuffID.Endurance, 60 * 60 * 4);
			player.AddBuff(BuffID.Lifeforce, 60 * 60 * 4);
			return true;
		}
	}
}
