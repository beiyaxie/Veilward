using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Veilward.Players;
using Veilward.Systems.Oaths;

namespace Veilward.Systems.UI
{
	public class OathPanelUI : UIState
	{
		private readonly UIPanel _panel;
		private readonly UIText _title;
		private readonly UIText _oathHeader;
		private readonly UIText _sigilHeader;
		private readonly UIText[] _oathTexts = new UIText[VeilwardPlayer.OathSlotCount];
		private readonly UIText[] _sigilTexts = new UIText[VeilwardPlayer.SigilSlotCount];
		private readonly UIText _hint;
		private readonly UIText _effectsHint;
		private readonly UIText _closeText;

		public OathPanelUI()
		{
			_panel = new UIPanel();
			_panel.Width.Set(540f, 0f);
			_panel.Height.Set(440f, 0f);
			_panel.HAlign = 0.5f;
			_panel.VAlign = 0.5f;
			_panel.BackgroundColor = new Color(43, 45, 91) * 0.92f;
			Append(_panel);

			_title = new UIText("", 1.1f, true);
			_title.HAlign = 0.5f;
			_title.Top.Set(12f, 0f);
			_title.TextOriginX = 0.5f;
			_title.TextOriginY = 0f;
			_panel.Append(_title);

			_oathHeader = CreateHeader(56f);
			_sigilHeader = CreateHeader(190f);

			for (int i = 0; i < _oathTexts.Length; i++)
			{
				int slot = i;
				CreateRow(82f + i * 52f, () =>
				{
					Main.LocalPlayer.GetModPlayer<VeilwardPlayer>().CycleOathSlot(slot);
					Refresh();
				}, out _oathTexts[i]);
			}

			for (int i = 0; i < _sigilTexts.Length; i++)
			{
				int slot = i;
				CreateRow(216f + i * 52f, () =>
				{
					Main.LocalPlayer.GetModPlayer<VeilwardPlayer>().CycleSigilSlot(slot);
					Refresh();
				}, out _sigilTexts[i]);
			}

			_hint = new UIText("", 0.75f);
			_hint.HAlign = 0.5f;
			_hint.Top.Set(326f, 0f);
			_hint.TextOriginX = 0.5f;
			_hint.TextOriginY = 0f;
			_panel.Append(_hint);

			_effectsHint = new UIText("", 0.7f);
			_effectsHint.HAlign = 0.5f;
			_effectsHint.Top.Set(350f, 0f);
			_effectsHint.TextOriginX = 0.5f;
			_effectsHint.TextOriginY = 0f;
			_panel.Append(_effectsHint);

			_closeText = CreateCloseButton();
		}

		private UIText CreateHeader(float top)
		{
			UIText header = new UIText("", 0.9f);
			header.Left.Set(28f, 0f);
			header.Top.Set(top, 0f);
			header.TextOriginX = 0f;
			header.TextOriginY = 0f;
			_panel.Append(header);
			return header;
		}

		private void CreateRow(float top, Action onClick, out UIText text)
		{
			UIPanel row = new UIPanel();
			row.Width.Set(500f, 0f);
			row.Height.Set(46f, 0f);
			row.HAlign = 0.5f;
			row.Top.Set(top, 0f);
			row.BackgroundColor = new Color(63, 82, 151) * 0.65f;
			row.OnLeftClick += (evt, element) => onClick();
			_panel.Append(row);

			UIText rowText = new UIText("", 0.85f);
			rowText.Left.Set(14f, 0f);
			rowText.Top.Set(10f, 0f);
			rowText.Width.Set(470f, 0f);
			rowText.Height.Set(26f, 0f);
			rowText.TextOriginX = 0f;
			rowText.TextOriginY = 0.5f;
			row.Append(rowText);
			text = rowText;
		}

		private UIText CreateCloseButton()
		{
			UIPanel close = new UIPanel();
			close.Width.Set(140f, 0f);
			close.Height.Set(34f, 0f);
			close.HAlign = 0.5f;
			close.Top.Set(382f, 0f);
			close.BackgroundColor = new Color(79, 168, 160) * 0.75f;
			close.OnLeftClick += (evt, element) => ModContent.GetInstance<VeilwardUISystem>().CloseOathPanel();
			_panel.Append(close);

			UIText closeText = new UIText("", 0.9f);
			closeText.HAlign = 0.5f;
			closeText.VAlign = 0.5f;
			closeText.TextOriginX = 0.5f;
			closeText.TextOriginY = 0.5f;
			close.Append(closeText);
			return closeText;
		}

		public override void OnActivate()
		{
			base.OnActivate();
			Refresh();
		}

		public void Refresh()
		{
			VeilwardPlayer player = Main.LocalPlayer.GetModPlayer<VeilwardPlayer>();

			_title.SetText(Language.GetTextValue("Mods.Veilward.UI.OathPanel.Title"));
			_oathHeader.SetText(Language.GetTextValue("Mods.Veilward.UI.OathPanel.Oaths"));
			_sigilHeader.SetText(Language.GetTextValue("Mods.Veilward.UI.OathPanel.Sigils"));
			_hint.SetText(Language.GetTextValue("Mods.Veilward.UI.OathPanel.Hint"));
			_effectsHint.SetText(Language.GetTextValue("Mods.Veilward.UI.OathPanel.EffectsHint"));
			_closeText.SetText(Language.GetTextValue("Mods.Veilward.UI.Close"));

			for (int i = 0; i < _oathTexts.Length; i++)
			{
				string name = GetOathName(player.OathSlots[i]);
				_oathTexts[i].SetText(string.Format(Language.GetTextValue("Mods.Veilward.UI.OathSlot"), i + 1, name));
			}

			for (int i = 0; i < _sigilTexts.Length; i++)
			{
				string name = GetSigilName(player.SigilSlots[i]);
				_sigilTexts[i].SetText(string.Format(Language.GetTextValue("Mods.Veilward.UI.SigilSlot"), i + 1, name));
			}
		}

		private static string GetOathName(OathId id)
		{
			if (id == OathId.None)
			{
				return Language.GetTextValue("Mods.Veilward.UI.None");
			}
			return Language.GetTextValue(OathDefinitions.GetOathNameKey(id));
		}

		private static string GetSigilName(SigilId id)
		{
			if (id == SigilId.None)
			{
				return Language.GetTextValue("Mods.Veilward.UI.None");
			}
			return Language.GetTextValue(OathDefinitions.GetSigilNameKey(id));
		}
	}
}
