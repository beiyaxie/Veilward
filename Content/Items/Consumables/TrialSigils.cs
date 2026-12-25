using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;
using Veilward.Content.Tiles;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;

namespace Veilward.Content.Items.Consumables
{
	public abstract class TrialSigilBase : ModItem
	{
		protected abstract int TrialTier { get; }

		public override string Texture => "Veilward/Content/Items/Consumables/TrialSigil";

		public override void SetDefaults()
		{
			Item.width = 24;
			Item.height = 24;
			Item.maxStack = 1;
			Item.consumable = false;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.UseSound = SoundID.Item2;
			Item.rare = ItemRarityID.Red;
			Item.value = Item.buyPrice(gold: 10);
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return false;
			}

			WeftTrialSystem system = ModContent.GetInstance<WeftTrialSystem>();
			VeilwardWorld world = ModContent.GetInstance<VeilwardWorld>();

			if (!world.DownedLoomguardAscendant)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WeftTrials.NeedsAscendant"), new Color(180, 230, 230));
				return false;
			}

			if (system.Active)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WeftTrials.AlreadyActive"), new Color(180, 230, 230));
				return false;
			}

			if (TrialTier > system.HighestClearedTier + 1)
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WeftTrials.TierLocked"), new Color(180, 230, 230));
				return false;
			}

			if (!LoomAltar.IsNear(player) && !GreatLoomCore.IsNear(player))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.Events.WeftTrials.NeedsCore"), new Color(180, 230, 230));
				return false;
			}

			if (Main.netMode == NetmodeID.SinglePlayer)
			{
				system.StartTrial(TrialTier, player.Center);
			}
			else if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				ModPacket packet = Mod.GetPacket();
				packet.Write(global::Veilward.Veilward.PacketStartWeftTrial);
				packet.Write((byte)TrialTier);
				packet.Send();
			}

			return true;
		}

		public override void AddRecipes()
		{
			if (TrialTier == 1)
			{
				CreateRecipe()
					.AddIngredient(ModContent.ItemType<AscendantLoomcore>(), 1)
					.AddIngredient(ModContent.ItemType<TapestryThread>(), 4)
					.AddIngredient(ModContent.ItemType<StarWeft>(), 4)
					.AddTile(TileID.LunarCraftingStation)
					.Register();
				return;
			}

			CreateRecipe()
				.AddIngredient(ModContent.ItemType<TrialThread>(), TrialTier + 1)
				.AddIngredient(ModContent.ItemType<StarWeft>(), 4)
				.AddTile(TileID.LunarCraftingStation)
				.Register();
		}
	}

	public class TrialSigil1 : TrialSigilBase
	{
		protected override int TrialTier => 1;
	}

	public class TrialSigil2 : TrialSigilBase
	{
		protected override int TrialTier => 2;
	}

	public class TrialSigil3 : TrialSigilBase
	{
		protected override int TrialTier => 3;
	}

	public class TrialSigil4 : TrialSigilBase
	{
		protected override int TrialTier => 4;
	}

	public class TrialSigil5 : TrialSigilBase
	{
		protected override int TrialTier => 5;
	}
}
