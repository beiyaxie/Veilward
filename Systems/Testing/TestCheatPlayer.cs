using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Veilward.Systems.Testing
{
	public class TestCheatPlayer : ModPlayer
	{
		public bool TestCheats;

		public override void PostUpdateEquips()
		{
			if (!TestCheats)
			{
				return;
			}

			Player.moveSpeed += 4f;
			Player.jumpSpeedBoost += 4f;
			Player.pickSpeed = System.Math.Min(Player.pickSpeed, 0.15f);
			Player.tileSpeed += 2f;
			Player.wallSpeed += 2f;
			Player.statLifeMax2 += 5000;
			Player.noFallDmg = true;
			Player.AddBuff(BuffID.NightOwl, 5);
			Player.AddBuff(BuffID.Spelunker, 5);
			Player.AddBuff(BuffID.Mining, 5);
			// Keep local light below Spelunker's golden tint clamp (200/170) so ore highlights stay visible up close.
			Lighting.AddLight(Player.Center, 0.45f, 0.42f, 0.38f);
		}

		public override void UpdateDead()
		{
			if (!TestCheats)
			{
				return;
			}

			if (Player.respawnTimer > 30)
			{
				Player.respawnTimer = 30;
			}
		}
	}
}
