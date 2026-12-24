using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Veilward.Configs;
using Veilward.Players;

namespace Veilward.Systems.UI
{
	public class VeilwardUISystem : ModSystem
	{
		private UserInterface _oathInterface;
		private OathPanelUI _oathPanel;
		private bool _isOathPanelOpen;
		private Texture2D _barTexture;

		private void EnsureUI()
		{
			if (Main.dedServ || _oathInterface != null)
			{
				return;
			}

			_oathInterface = new UserInterface();
			_oathPanel = new OathPanelUI();
			_oathPanel.Activate();
		}

		public override void OnModUnload()
		{
			_oathInterface = null;
			_oathPanel = null;
			_barTexture = null;
			_isOathPanelOpen = false;
		}

		public void ToggleOathPanel()
		{
			EnsureUI();
			if (_oathInterface == null || _oathPanel == null)
			{
				return;
			}

			if (_isOathPanelOpen)
			{
				CloseOathPanel();
			}
			else
			{
				_oathInterface.SetState(_oathPanel);
				_isOathPanelOpen = true;
			}
		}

		public void CloseOathPanel()
		{
			if (_oathInterface != null)
			{
				_oathInterface.SetState(null);
			}
			_isOathPanelOpen = false;
		}

		public override void UpdateUI(GameTime gameTime)
		{
			EnsureUI();
			if (_oathInterface != null && _isOathPanelOpen)
			{
				_oathInterface.Update(gameTime);
				Main.LocalPlayer.mouseInterface = true;
			}
		}

		public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
		{
			EnsureUI();
			int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
			if (index < 0)
			{
				index = layers.Count;
			}

			layers.Insert(index, new LegacyGameInterfaceLayer("Veilward: Weave Meter", DrawWeaveMeter, InterfaceScaleType.UI));
			layers.Insert(index + 1, new LegacyGameInterfaceLayer("Veilward: Oath Panel", DrawOathPanel, InterfaceScaleType.UI));
		}

		private bool DrawWeaveMeter()
		{
			if (Main.gameMenu || Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers || !Main.LocalPlayer.active)
			{
				return true;
			}

			VeilwardClientConfig config = ModContent.GetInstance<VeilwardClientConfig>();
			if (config == null || !config.ShowWeaveMeter)
			{
				return true;
			}

			VeilwardPlayer player = Main.LocalPlayer.GetModPlayer<VeilwardPlayer>();
			if (!player.HoldingWeaveItem && player.LoomTension <= 0f)
			{
				return true;
			}

			if (_barTexture == null)
			{
				_barTexture = ModContent.Request<Texture2D>("Veilward/Content/UI/WeaveMeterBar", AssetRequestMode.ImmediateLoad).Value;
			}

			int x = 20;
			int y = Main.screenHeight - 92;
			int width = 180;
			int height = 12;

			Main.spriteBatch.Draw(_barTexture, new Rectangle(x - 2, y - 2, width + 4, height + 4), new Color(20, 22, 50) * 0.85f);
			Main.spriteBatch.Draw(_barTexture, new Rectangle(x, y, width, height), new Color(237, 230, 214) * 0.25f);

			float ratio = Math.Clamp(player.LoomTension / Math.Max(1f, player.MaxLoomTension), 0f, 1f);
			int fill = (int)(width * ratio);
			if (fill > 0)
			{
				Main.spriteBatch.Draw(_barTexture, new Rectangle(x, y, fill, height), new Color(79, 168, 160));
			}

			string label = string.Format(
				Language.GetTextValue("Mods.Veilward.UI.WeaveMeter"),
				(int)Math.Round(player.LoomTension),
				(int)Math.Round(player.MaxLoomTension));
			Utils.DrawBorderString(Main.spriteBatch, label, new Vector2(x, y - 22), Color.White, 0.8f);
			return true;
		}

		private bool DrawOathPanel()
		{
			if (!_isOathPanelOpen || _oathInterface == null)
			{
				return true;
			}

			Main.spriteBatch.End();
			Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
			_oathInterface.Draw(Main.spriteBatch, new GameTime());
			Main.spriteBatch.End();
			Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.UIScaleMatrix);
			return true;
		}
	}
}
