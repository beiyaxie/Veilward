using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Buffs;
using Veilward.Players;

namespace Veilward.Systems.Weave
{
	public static class WeaveHelper
	{
		public const int MaxWovenStacks = 5;
		public const int WovenDuration = 480;
		public const float SeverCost = 20f;
		public const float SeverRadius = 300f;

		public static void ApplyWoven(NPC npc, int stacks, int time)
		{
			if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.life <= 0 || npc.immortal || npc.dontTakeDamage)
			{
				return;
			}

			VeilwardGlobalNPC globalNpc = npc.GetGlobalNPC<VeilwardGlobalNPC>();
			globalNpc.AddWoven(stacks, time);
			npc.AddBuff(ModContent.BuffType<Woven>(), time);
			if (Main.netMode == NetmodeID.Server)
			{
				npc.netUpdate = true;
			}
		}

		public static void OnWeaveHit(Player owner, NPC target, int stacks, float tensionGain)
		{
			if (owner == null || !owner.active || owner.dead || target == null || !target.active || target.friendly || target.townNPC || target.life <= 0)
			{
				return;
			}

			bool alreadyWoven = target.GetGlobalNPC<VeilwardGlobalNPC>().WovenStacks > 0;
			int duration = WovenDuration + (owner.GetModPlayer<VeilwardPlayer>().MothlightCharmEquipped ? 120 : 0);
			ApplyWoven(target, stacks, duration);

			if (owner.whoAmI == Main.myPlayer)
			{
				owner.GetModPlayer<VeilwardPlayer>().AddTension(tensionGain);
			}

			if (alreadyWoven)
			{
				Vector2 pull = owner.Center - target.Center;
				if (pull.LengthSquared() > 1f)
				{
					pull.Normalize();
					target.velocity += pull * 1.2f;
				}
			}
		}

		public static bool TrySever(Player player)
		{
			if (player == null || !player.active || player.dead)
			{
				return false;
			}

			VeilwardPlayer modPlayer = player.GetModPlayer<VeilwardPlayer>();
			if (modPlayer.LoomTension < SeverCost)
			{
				return false;
			}

			int found = 0;
			float radiusSquared = SeverRadius * SeverRadius;

			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc == null || !npc.active || npc.friendly || npc.townNPC || npc.life <= 0 || npc.immortal || npc.dontTakeDamage)
				{
					continue;
				}

				if (Vector2.DistanceSquared(npc.Center, player.Center) > radiusSquared)
				{
					continue;
				}

				VeilwardGlobalNPC globalNpc = npc.GetGlobalNPC<VeilwardGlobalNPC>();
				if (globalNpc.WovenStacks <= 0)
				{
					continue;
				}

				int stacks = globalNpc.WovenStacks;
				int baseDamage = 18 + stacks * 10;
				int damage = (int)player.GetTotalDamage(DamageClass.Generic).ApplyTo(baseDamage);
				int hitDirection = npc.Center.X < player.Center.X ? -1 : 1;

				npc.SimpleStrikeNPC(damage, hitDirection, false, 3f, DamageClass.Generic, false, 0f, false);
				globalNpc.ClearWoven();
				found++;

				if (Main.netMode == NetmodeID.Server)
				{
					npc.netUpdate = true;
				}
			}

			if (found <= 0)
			{
				return false;
			}

			modPlayer.SpendTension(SeverCost);
			return true;
		}
	}
}
