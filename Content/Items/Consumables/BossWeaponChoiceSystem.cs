using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Weapons;
using Veilward.Content.NPCs.Bosses;

namespace Veilward.Content.Items.Consumables
{
	/// <summary>
	/// 9AL boss bag three-choice table: each boss offers its original two bag weapons
	/// plus the summon staff from the same tier (slot 1-16).
	/// </summary>
	public static class BossWeaponChoices
	{
		public static int[] GetOptions(int bossSlot)
		{
			return bossSlot switch
			{
				1 => new[] { ModContent.ItemType<MothlightBlade>(), ModContent.ItemType<LuminousCocoon>(), ModContent.ItemType<MothlingStaff>() },
				2 => new[] { ModContent.ItemType<Fangpiercer>(), ModContent.ItemType<NeedleShardStaff>(), ModContent.ItemType<BurrowFangStaff>() },
				3 => new[] { ModContent.ItemType<WardensLoomblade>(), ModContent.ItemType<WardensWarp>(), ModContent.ItemType<LoomSentinelStaff>() },
				4 => new[] { ModContent.ItemType<HandOfSeverance>(), ModContent.ItemType<UnravelingRay>(), ModContent.ItemType<HandshardSummon>() },
				5 => new[] { ModContent.ItemType<WraithSpindleblade>(), ModContent.ItemType<WraithSpindleStaff>(), ModContent.ItemType<SpindleWispStaff>() },
				6 => new[] { ModContent.ItemType<SpoolCannon>(), ModContent.ItemType<SpoolwyrmCoilStaff>(), ModContent.ItemType<SpoolwormStaff>() },
				7 => new[] { ModContent.ItemType<ChoirbreakerBlade>(), ModContent.ItemType<Hymnbow>(), ModContent.ItemType<ChoirlingStaff>() },
				8 => new[] { ModContent.ItemType<StitchworkCannon>(), ModContent.ItemType<StitchworkSigilStaff>(), ModContent.ItemType<StitchedGuardianStaff>() },
				9 => new[] { ModContent.ItemType<HeraldsLongbow>(), ModContent.ItemType<HeraldsWarp>(), ModContent.ItemType<HeraldsEnvoyStaff>() },
				10 => new[] { ModContent.ItemType<AscendantLoomblade>(), ModContent.ItemType<AscendantWarpStaff>(), ModContent.ItemType<LoomguardSentinelStaff>() },
				11 => new[] { ModContent.ItemType<MothqueenNeedlebow>(), ModContent.ItemType<MothqueenWingStaff>(), ModContent.ItemType<MothqueenBroodStaff>() },
				12 => new[] { ModContent.ItemType<StarspindleBlade>(), ModContent.ItemType<StarweftBow>(), ModContent.ItemType<StarlingStaff>() },
				13 => new[] { ModContent.ItemType<OraclesSeveringEdge>(), ModContent.ItemType<OraclesProphecyStaff>(), ModContent.ItemType<OraclesEchoStaff>() },
				14 => new[] { ModContent.ItemType<EchoingVolley>(), ModContent.ItemType<EchoingThreadStaff>(), ModContent.ItemType<EchoingSummons>() },
				15 => new[] { ModContent.ItemType<UnwovenKingsArbalest>(), ModContent.ItemType<UnwovenCrownStaff>(), ModContent.ItemType<UnwovenKingsCourt>() },
				16 => new[] { ModContent.ItemType<UnravelersEnd>(), ModContent.ItemType<LastThreadBow>(), ModContent.ItemType<FinalTapestryStaff>() },
				_ => Array.Empty<int>()
			};
		}

		public static int GetBossSlotForMaterial(int materialType)
		{
			if (materialType == ModContent.ItemType<MothlightDust>()) return 1;
			if (materialType == ModContent.ItemType<NeedleFang>()) return 2;
			if (materialType == ModContent.ItemType<WardensWeft>()) return 3;
			if (materialType == ModContent.ItemType<UnraveledKnot>()) return 4;
			if (materialType == ModContent.ItemType<SpindleWraithCore>()) return 5;
			if (materialType == ModContent.ItemType<SpoolwyrmScale>()) return 6;
			if (materialType == ModContent.ItemType<ChoirShard>()) return 7;
			if (materialType == ModContent.ItemType<ColossusStitch>()) return 8;
			if (materialType == ModContent.ItemType<HeraldsFray>()) return 9;
			if (materialType == ModContent.ItemType<AscendantLoomcore>()) return 10;
			if (materialType == ModContent.ItemType<MothqueenScale>()) return 11;
			if (materialType == ModContent.ItemType<StarSpindleCore>()) return 12;
			if (materialType == ModContent.ItemType<OraclesEye>()) return 13;
			if (materialType == ModContent.ItemType<EchoingFray>()) return 14;
			if (materialType == ModContent.ItemType<UnwovenCrownShard>()) return 15;
			if (materialType == ModContent.ItemType<TheFinalFray>()) return 16;
			return 0;
		}

		public static string GetBossName(int bossSlot)
		{
			int npcType = BossSpectacleGlobalNPC.GetBossNpcType(bossSlot);
			return npcType > 0 ? Lang.GetNPCNameValue(npcType) : "Veilward Boss";
		}
	}

	public class BossWeaponToken : ModItem
	{
		public int BossSlot;

		public override void SetDefaults()
		{
			Item.width = 26;
			Item.height = 26;
			Item.maxStack = 1;
			Item.consumable = false;
			Item.rare = ItemRarityID.Purple;
			Item.value = 0;
			Item.ResearchUnlockCount = 1;
		}

		public override bool CanRightClick()
		{
			return BossSlot >= 1 && BossSlot <= 16;
		}

		public override bool ConsumeItem(Player player)
		{
			return false;
		}

		public override void RightClick(Player player)
		{
			if (BossSlot >= 1 && BossSlot <= 16 && player.whoAmI == Main.myPlayer)
			{
				BossChoiceUISystem.Open(BossSlot, player);
			}
		}

		public override void SaveData(TagCompound tag)
		{
			if (BossSlot > 0)
			{
				tag["bossSlot"] = BossSlot;
			}
		}

		public override void LoadData(TagCompound tag)
		{
			BossSlot = tag.GetInt("bossSlot");
		}

		public override void NetSend(BinaryWriter writer)
		{
			writer.Write((byte)Math.Clamp(BossSlot, 0, 16));
		}

		public override void NetReceive(BinaryReader reader)
		{
			BossSlot = reader.ReadByte();
		}
	}

	public class BossChoiceUISystem : ModSystem
	{
		private UserInterface _ui;
		private BossChoiceUIState _state;

		public override void Load()
		{
			if (!Main.dedServ)
			{
				_ui = new UserInterface();
			}
		}

		public override void Unload()
		{
			_ui = null;
			_state = null;
		}

		public static void Open(int bossSlot, Player player)
		{
			if (Main.dedServ || Main.netMode == NetmodeID.Server)
			{
				return;
			}
			BossChoiceUISystem system = ModContent.GetInstance<BossChoiceUISystem>();
			system?.OpenInternal(bossSlot, player);
		}

		private void OpenInternal(int bossSlot, Player player)
		{
			if (_ui == null)
			{
				return;
			}
			_state = new BossChoiceUIState(bossSlot, player, Close);
			_state.Activate();
			_ui.SetState(_state);
		}

		private void Close()
		{
			_ui?.SetState(null);
			_state = null;
		}

		public override void UpdateUI(GameTime gameTime)
		{
			if (_ui?.CurrentState != null)
			{
				_ui.Update(gameTime);
			}
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
			if (index < 0)
			{
				index = layers.Count;
			}
			layers.Insert(index, new LegacyGameInterfaceLayer(
				"Veilward: Boss Weapon Choice",
				() =>
				{
					if (_ui?.CurrentState != null)
					{
						_ui.Draw(Main.spriteBatch, new GameTime());
					}
					return true;
				},
				InterfaceScaleType.UI));
		}
	}

	public class BossChoiceUIState : UIState
	{
		private readonly int _bossSlot;
		private readonly Player _player;
		private readonly int[] _options;
		private readonly Action _close;

		public BossChoiceUIState(int bossSlot, Player player, Action close)
		{
			_bossSlot = bossSlot;
			_player = player;
			_close = close;
			_options = BossWeaponChoices.GetOptions(bossSlot);

			UIPanel backdrop = new UIPanel();
			backdrop.Width.Set(0f, 1f);
			backdrop.Height.Set(0f, 1f);
			backdrop.BackgroundColor = new Color(8, 12, 24, 170);
			backdrop.BorderColor = Color.Transparent;
			backdrop.OnLeftClick += (evt, element) => _close();
			Append(backdrop);

			UIPanel panel = new UIPanel();
			panel.Width.Set(540f, 0f);
			panel.Height.Set(332f, 0f);
			panel.HAlign = 0.5f;
			panel.VAlign = 0.5f;
			panel.SetPadding(12f);
			Append(panel);

			string bossName = BossWeaponChoices.GetBossName(bossSlot);
			UIText title = new UIText(Language.GetTextValue("Mods.Veilward.BossChoice.Title", bossName), 1.05f, true);
			title.Left.Set(12f, 0f);
			title.Top.Set(10f, 0f);
			title.Width.Set(450f, 0f);
			title.Height.Set(34f, 0f);
			panel.Append(title);

			UIPanel closeButton = new UIPanel();
			closeButton.Width.Set(30f, 0f);
			closeButton.Height.Set(30f, 0f);
			closeButton.Left.Set(490f, 0f);
			closeButton.Top.Set(8f, 0f);
			closeButton.OnLeftClick += (evt, element) => _close();
			UIText closeText = new UIText("X", 0.9f, true);
			closeText.HAlign = 0.5f;
			closeText.VAlign = 0.5f;
			closeButton.Append(closeText);
			panel.Append(closeButton);

			UIText hint = new UIText(Language.GetTextValue("Mods.Veilward.BossChoice.Hint"), 0.78f, true);
			hint.Left.Set(12f, 0f);
			hint.Top.Set(46f, 0f);
			hint.Width.Set(490f, 0f);
			hint.Height.Set(26f, 0f);
			panel.Append(hint);

			for (int i = 0; i < _options.Length && i < 3; i++)
			{
				int optionIndex = i;
				int optionType = _options[i];
				UIPanel card = new UIPanel();
				card.Width.Set(154f, 0f);
				card.Height.Set(196f, 0f);
				card.Left.Set(13f + i * 168f, 0f);
				card.Top.Set(76f, 0f);
				card.OnLeftClick += (evt, element) => Pick(optionIndex);
				panel.Append(card);

				UIImage icon = new UIImage(TextureAssets.Item[optionType]);
				icon.Width.Set(64f, 0f);
				icon.Height.Set(64f, 0f);
				icon.Left.Set(39f, 0f);
				icon.Top.Set(18f, 0f);
				icon.ScaleToFit = true;
				icon.AllowResizingDimensions = true;
				card.Append(icon);

				string itemName = Lang.GetItemNameValue(optionType);
				UIText nameText = new UIText(itemName, 0.82f, true);
				nameText.Left.Set(4f, 0f);
				nameText.Top.Set(96f, 0f);
				nameText.Width.Set(134f, 0f);
				nameText.Height.Set(48f, 0f);
				card.Append(nameText);

				UIText pickText = new UIText(Language.GetTextValue("Mods.Veilward.BossChoice.Pick"), 0.75f, true);
				pickText.Left.Set(4f, 0f);
				pickText.Top.Set(154f, 0f);
				pickText.Width.Set(134f, 0f);
				pickText.Height.Set(24f, 0f);
				pickText.TextColor = new Color(255, 224, 150);
				card.Append(pickText);
			}

			UIText footer = new UIText(Language.GetTextValue("Mods.Veilward.BossChoice.Footer"), 0.72f, true);
			footer.Left.Set(12f, 0f);
			footer.Top.Set(284f, 0f);
			footer.Width.Set(490f, 0f);
			footer.Height.Set(28f, 0f);
			footer.TextColor = new Color(180, 220, 214);
			panel.Append(footer);
		}

		private void Pick(int optionIndex)
		{
			if (optionIndex < 0 || optionIndex >= _options.Length)
			{
				return;
			}
			if (_player == null || !_player.active || _player.dead)
			{
				_close();
				return;
			}
			if (!ConsumeToken(_player, _bossSlot))
			{
				Main.NewText(Language.GetTextValue("Mods.Veilward.BossChoice.NoToken"), new Color(255, 190, 140));
				_close();
				return;
			}
			int chosen = _options[optionIndex];
			_player.QuickSpawnItem(_player.GetSource_FromThis(), chosen, 1);
			SoundEngine.PlaySound(SoundID.Item4, _player.Center);
			_close();
		}

		private static bool ConsumeToken(Player player, int bossSlot)
		{
			int tokenType = ModContent.ItemType<BossWeaponToken>();
			for (int i = 0; i < player.inventory.Length; i++)
			{
				Item item = player.inventory[i];
				if (item != null && item.active && item.type == tokenType && item.ModItem is BossWeaponToken token && token.BossSlot == bossSlot)
				{
					item.stack--;
					if (item.stack <= 0)
					{
						item.TurnToAir();
					}
					return true;
				}
			}
			return false;
		}
	}
}
