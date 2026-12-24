using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.NPCs;

namespace Veilward.Content.Items
{
	public class TestSpiritLure : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 999;
			Item.consumable = true;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.UseSound = SoundID.Item2;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(silver: 5);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI == Main.myPlayer)
			{
				int index = NPC.NewNPC(
					player.GetSource_ItemUse(Item),
					(int)Main.MouseWorld.X,
					(int)Main.MouseWorld.Y,
					ModContent.NPCType<TestWeaveSpirit>());
				if (Main.netMode != NetmodeID.SinglePlayer)
				{
					NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, index);
				}
			}
			return true;
		}

		public override void AddRecipes()
		{
			CreateRecipe(5)
				.AddIngredient(ItemID.Gel, 5)
				.AddIngredient(ItemID.Wood, 5)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
