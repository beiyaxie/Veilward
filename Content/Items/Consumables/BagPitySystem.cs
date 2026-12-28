using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Veilward.Content.Items.Consumables
{
	/// <summary>
	/// Per-player boss-bag weapon pity (9AJ):
	/// each bag has a 1/3 chance for a bonus weapon; after 2 consecutive misses the next bag is guaranteed.
	/// </summary>
	public class BagPityPlayer : ModPlayer
	{
		public int WeaponMissStreak;

		public override void SaveData(TagCompound tag)
		{
			if (WeaponMissStreak > 0)
			{
				tag["veilwardBagMissStreak"] = WeaponMissStreak;
			}
		}

		public override void LoadData(TagCompound tag)
		{
			WeaponMissStreak = tag.GetInt("veilwardBagMissStreak");
		}
	}

	public class PityWeaponDropRule : IItemDropRule
	{
		public const int ChanceNumerator = 1;
		public const int ChanceDenominator = 3;
		public const int PityMissesBeforeGuarantee = 2;

		private readonly int _bossSlot;
		private readonly int[] _dropIds;

		public List<IItemDropRuleChainAttempt> ChainedRules { get; } = new List<IItemDropRuleChainAttempt>();

		public PityWeaponDropRule(int bossSlot)
		{
			_bossSlot = bossSlot;
			_dropIds = BossWeaponChoices.GetOptions(bossSlot);
		}

		public bool CanDrop(DropAttemptInfo info)
		{
			return true;
		}

		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			if (_dropIds == null || _dropIds.Length == 0)
			{
				return;
			}
			float parentChance = ratesInfo.parentDroprateChance;
			if (parentChance <= 0f)
			{
				parentChance = 1f;
			}
			float rate = parentChance * ((float)ChanceNumerator / ChanceDenominator);
			foreach (int id in _dropIds)
			{
				drops.Add(new DropRateInfo
				{
					itemId = id,
					stackMin = 1,
					stackMax = 1,
					dropRate = rate
				});
			}
		}

		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			if (_dropIds == null || _dropIds.Length == 0)
			{
				return new ItemDropAttemptResult { State = ItemDropAttemptResultState.DidNotRunCode };
			}

			BagPityPlayer pity = info.player != null && !info.IsInSimulation ? info.player.GetModPlayer<BagPityPlayer>() : null;
			bool dropped = info.rng.Next(ChanceDenominator) < ChanceNumerator;
			if (!dropped && pity != null && pity.WeaponMissStreak >= PityMissesBeforeGuarantee)
			{
				dropped = true;
			}

			if (!dropped)
			{
				if (pity != null)
				{
					pity.WeaponMissStreak++;
				}
				return new ItemDropAttemptResult { State = ItemDropAttemptResultState.FailedRandomRoll };
			}

			if (!info.IsInSimulation)
			{
				SpawnToken(info);
			}
			if (pity != null)
			{
				pity.WeaponMissStreak = 0;
			}
			return new ItemDropAttemptResult { State = ItemDropAttemptResultState.Success };
		}

		private void SpawnToken(DropAttemptInfo info)
		{
			Item tokenItem = new Item(ModContent.ItemType<BossWeaponToken>());
			if (tokenItem.ModItem is BossWeaponToken token)
			{
				token.BossSlot = _bossSlot;
			}
			IEntitySource source;
			Vector2 position;
			if (info.player != null)
			{
				source = info.player.GetSource_FromThis();
				position = info.player.Center;
			}
			else if (info.npc != null)
			{
				source = new EntitySource_WorldEvent();
				position = info.npc.Center;
			}
			else
			{
				source = new EntitySource_WorldEvent();
				position = Vector2.Zero;
			}
			int index = Item.NewItem(source, position, tokenItem);
			if (index >= 0 && Main.netMode != NetmodeID.SinglePlayer)
			{
				NetMessage.SendData(MessageID.SyncItem, -1, -1, null, index, 1f);
			}
		}
	}
}
