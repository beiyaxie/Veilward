using System;
using System.IO;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Veilward.Systems.Oaths;
using Veilward.Systems.Weave;

namespace Veilward.Players
{
	public class VeilwardPlayer : ModPlayer
	{
		public const int OathSlotCount = 2;
		public const int SigilSlotCount = 2;

		public float LoomTension { get; private set; }
		public float MaxLoomTension { get; private set; } = 100f;
		public int TensionDecayTimer { get; private set; }
		public bool TestWeaveBuffActive { get; set; }
		public bool HoldingWeaveItem { get; private set; }
		public bool MothlightCharmEquipped { get; set; }
		public bool GossamerArmorSet { get; set; }

		public bool[] OathUnlocked { get; } = new bool[OathDefinitions.OathCount + 1];
		public bool[] SigilUnlocked { get; } = new bool[OathDefinitions.SigilCount + 1];
		public OathId[] OathSlots { get; } = new OathId[OathSlotCount];
		public SigilId[] SigilSlots { get; } = new SigilId[SigilSlotCount];

		public VeilwardPlayer()
		{
			InitializeDefaults();
		}

		private void InitializeDefaults()
		{
			for (int i = 1; i <= OathDefinitions.OathCount; i++)
			{
				OathUnlocked[i] = OathDefinitions.IsUnlockedByDefault((OathId)i);
			}
			for (int i = 1; i <= OathDefinitions.SigilCount; i++)
			{
				SigilUnlocked[i] = OathDefinitions.IsUnlockedByDefault((SigilId)i);
			}

			OathSlots[0] = OathId.Loom;
			OathSlots[1] = OathId.Moth;
			SigilSlots[0] = SigilId.Gossamer;
			SigilSlots[1] = SigilId.None;
		}

		public void AddTension(float amount)
		{
			if (amount <= 0f)
			{
				return;
			}

			LoomTension = Math.Min(MaxLoomTension, LoomTension + amount);
			TensionDecayTimer = 300;
		}

		public bool SpendTension(float amount)
		{
			if (LoomTension + 0.001f < amount)
			{
				return false;
			}

			LoomTension = Math.Max(0f, LoomTension - amount);
			return true;
		}

		public void SetTension(float value)
		{
			LoomTension = Math.Clamp(value, 0f, MaxLoomTension);
			TensionDecayTimer = 300;
		}

		public void UnlockAllPrototypeContent()
		{
			for (int i = 1; i <= OathDefinitions.OathCount; i++)
			{
				OathUnlocked[i] = true;
			}
			for (int i = 1; i <= OathDefinitions.SigilCount; i++)
			{
				SigilUnlocked[i] = true;
			}
		}

		public void ReceiveNetworkState(float tension, byte oath0, byte oath1, byte sigil0, byte sigil1)
		{
			LoomTension = Math.Clamp(tension, 0f, MaxLoomTension);
			OathSlots[0] = NormalizeOath((OathId)oath0);
			OathSlots[1] = NormalizeOath((OathId)oath1);
			SigilSlots[0] = NormalizeSigil((SigilId)sigil0);
			SigilSlots[1] = NormalizeSigil((SigilId)sigil1);
		}

		private static OathId NormalizeOath(OathId id)
		{
			int value = (int)id;
			if (value < 0 || value > OathDefinitions.OathCount)
			{
				return OathId.None;
			}
			return id;
		}

		private static SigilId NormalizeSigil(SigilId id)
		{
			int value = (int)id;
			if (value < 0 || value > OathDefinitions.SigilCount)
			{
				return SigilId.None;
			}
			return id;
		}

		private bool HasOath(OathId id)
		{
			return OathSlots[0] == id || OathSlots[1] == id;
		}

		public void CycleOathSlot(int slot)
		{
			if (slot < 0 || slot >= OathSlotCount)
			{
				return;
			}

			int current = (int)OathSlots[slot];
			int total = OathDefinitions.OathCount;
			for (int step = 1; step <= total; step++)
			{
				int index = ((current + step - 1) % total) + 1;
				if (OathUnlocked[index])
				{
					OathSlots[slot] = (OathId)index;
					return;
				}
			}
		}

		public void CycleSigilSlot(int slot)
		{
			if (slot < 0 || slot >= SigilSlotCount)
			{
				return;
			}

			int current = (int)SigilSlots[slot];
			int total = OathDefinitions.SigilCount;
			for (int step = 1; step <= total; step++)
			{
				int index = ((current + step - 1) % total) + 1;
				if (SigilUnlocked[index])
				{
					SigilSlots[slot] = (SigilId)index;
					return;
				}
			}
		}

		public override void ResetEffects()
		{
			TestWeaveBuffActive = false;
			HoldingWeaveItem = false;
			MothlightCharmEquipped = false;
			GossamerArmorSet = false;
		}

		public override void PostUpdateEquips()
		{
			HoldingWeaveItem = Player.HeldItem?.ModItem is IWeaveItem;
			MaxLoomTension = 100f;

			if (MothlightCharmEquipped)
			{
				MaxLoomTension += 10f;
			}
			if (HasOath(OathId.Loom))
			{
				MaxLoomTension += 20f;
			}
			if (HasOath(OathId.Moth))
			{
				Player.moveSpeed += 0.1f;
			}
			if (HasOath(OathId.Warden))
			{
				Player.statDefense += 4;
			}

			if (TensionDecayTimer > 0)
			{
				TensionDecayTimer--;
			}
			else if (LoomTension > 0f)
			{
				LoomTension = Math.Max(0f, LoomTension - 0.08f);
			}

			LoomTension = Math.Clamp(LoomTension, 0f, MaxLoomTension);
		}

		public override void SaveData(TagCompound tag)
		{
			tag["oathMask"] = ToMask(OathUnlocked);
			tag["sigilMask"] = ToMask(SigilUnlocked);
			tag["oathSlot0"] = (int)OathSlots[0];
			tag["oathSlot1"] = (int)OathSlots[1];
			tag["sigilSlot0"] = (int)SigilSlots[0];
			tag["sigilSlot1"] = (int)SigilSlots[1];
		}

		public override void LoadData(TagCompound tag)
		{
			InitializeDefaults();

			if (tag.ContainsKey("oathMask"))
			{
				FromMask(tag.GetInt("oathMask"), OathUnlocked);
			}
			if (tag.ContainsKey("sigilMask"))
			{
				FromMask(tag.GetInt("sigilMask"), SigilUnlocked);
			}
			if (tag.ContainsKey("oathSlot0"))
			{
				OathSlots[0] = NormalizeOath((OathId)tag.GetInt("oathSlot0"));
			}
			if (tag.ContainsKey("oathSlot1"))
			{
				OathSlots[1] = NormalizeOath((OathId)tag.GetInt("oathSlot1"));
			}
			if (tag.ContainsKey("sigilSlot0"))
			{
				SigilSlots[0] = NormalizeSigil((SigilId)tag.GetInt("sigilSlot0"));
			}
			if (tag.ContainsKey("sigilSlot1"))
			{
				SigilSlots[1] = NormalizeSigil((SigilId)tag.GetInt("sigilSlot1"));
			}
		}

		private static int ToMask(bool[] values)
		{
			int mask = 0;
			for (int i = 0; i < values.Length; i++)
			{
				if (values[i])
				{
					mask |= 1 << i;
				}
			}
			return mask;
		}

		private static void FromMask(int mask, bool[] values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				values[i] = (mask & (1 << i)) != 0;
			}
		}

		public override void CopyClientState(ModPlayer targetCopy)
		{
			if (targetCopy is not VeilwardPlayer clone)
			{
				return;
			}

			clone.LoomTension = LoomTension;
			for (int i = 0; i < OathSlotCount; i++)
			{
				clone.OathSlots[i] = OathSlots[i];
			}
			for (int i = 0; i < SigilSlotCount; i++)
			{
				clone.SigilSlots[i] = SigilSlots[i];
			}
		}

		public override void SendClientChanges(ModPlayer clientPlayer)
		{
			if (Main.netMode == NetmodeID.SinglePlayer || clientPlayer is not VeilwardPlayer previous)
			{
				return;
			}

			bool changed = Math.Abs(previous.LoomTension - LoomTension) > 0.5f;
			for (int i = 0; i < OathSlotCount; i++)
			{
				changed |= previous.OathSlots[i] != OathSlots[i];
			}
			for (int i = 0; i < SigilSlotCount; i++)
			{
				changed |= previous.SigilSlots[i] != SigilSlots[i];
			}

			if (!changed)
			{
				return;
			}

			ModPacket packet = Mod.GetPacket();
			packet.Write(global::Veilward.Veilward.PacketSyncPlayerState);
			packet.Write((byte)Player.whoAmI);
			packet.Write(LoomTension);
			packet.Write((byte)OathSlots[0]);
			packet.Write((byte)OathSlots[1]);
			packet.Write((byte)SigilSlots[0]);
			packet.Write((byte)SigilSlots[1]);
			packet.Send();
		}
	}
}
