using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Accessories;
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Town
{
	[AutoloadHead]
	public class Archivist : ModNPC
	{
		public const string HeadTexturePath = "Veilward/Content/NPCs/Town/Archivist_Head";

		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 25;
			NPCID.Sets.ExtraFramesCount[Type] = 9;
			NPCID.Sets.AttackFrameCount[Type] = 4;
			NPCID.Sets.DangerDetectRange[Type] = 700;
			NPCID.Sets.AttackType[Type] = 0;
			NPCID.Sets.AttackTime[Type] = 90;
			NPCID.Sets.AttackAverageChance[Type] = 30;
			NPCID.Sets.HatOffsetY[Type] = 4;
		}

		public override void SetDefaults()
		{
			NPC.width = 18;
			NPC.height = 40;
			NPC.friendly = true;
			NPC.townNPC = true;
			NPC.aiStyle = NPCAIStyleID.Passive;
			NPC.damage = 16;
			NPC.defense = 15;
			NPC.lifeMax = 320;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.5f;
			NPC.value = Item.buyPrice(silver: 1);
		}

		public override ITownNPCProfile TownNPCProfile()
		{
			return new ArchivistProfile();
		}

		public override bool CanTownNPCSpawn(int numTownNPCs)
		{
			return ModContent.GetInstance<VeilwardWorld>().DownedFrayedChoir;
		}

		public override List<string> SetNPCNameList()
		{
			return new List<string> { Language.GetTextValue("Mods.Veilward.NPCs.Archivist.Name") };
		}

		public override string GetChat()
		{
			switch (Main.rand.Next(3))
			{
				case 0:
					return Language.GetTextValue("Mods.Veilward.NPCs.Archivist.Chat.Lore");
				case 1:
					return Language.GetTextValue("Mods.Veilward.NPCs.Archivist.Chat.Tide");
				default:
					return Language.GetTextValue("Mods.Veilward.NPCs.Archivist.Chat.MiniBoss");
			}
		}

		public override void SetChatButtons(ref string button, ref string button2)
		{
			button = Language.GetTextValue("LegacyInterface.28");
			button2 = Language.GetTextValue("Mods.Veilward.NPCs.Archivist.GuideButton");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (firstButton)
			{
				shopName = "Shop";
			}
			else
			{
				Main.npcChatText = Language.GetTextValue("Mods.Veilward.NPCs.Archivist.GuideText");
			}
		}

		public override void AddShops()
		{
			NPCShop shop = new NPCShop(Type, "Shop");

			shop.Add(new Item(ModContent.ItemType<LoomCodex>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<TornTapestryPage>())
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ModContent.ItemType<ArchivistsFieldLens>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1, silver: 20)
			});
			shop.Add(new Item(ModContent.ItemType<ArchivistLens>())
			{
				shopCustomPrice = Item.buyPrice(gold: 3)
			});
			shop.Add(new Item(ModContent.ItemType<FrayedCrystal>())
			{
				shopCustomPrice = Item.buyPrice(silver: 4)
			});
			shop.Add(new Item(ModContent.ItemType<FrayedSilk>())
			{
				shopCustomPrice = Item.buyPrice(silver: 2)
			});
			shop.Add(new Item(ModContent.ItemType<StarfinderDraught>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<SummonersDraught>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<AmmoReserveTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<LoomResonanceTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ModContent.ItemType<LastStandTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			}, VeilwardShopConditions.H3);
			shop.Add(new Item(ModContent.ItemType<EventFocusTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1, silver: 50)
			}, VeilwardShopConditions.H3);
			shop.Add(new Item(ItemID.RecallPotion)
			{
				shopCustomPrice = Item.buyPrice(silver: 60)
			});
			shop.Add(new Item(ItemID.SpelunkerGlowstick)
			{
				shopCustomPrice = Item.buyPrice(silver: 20)
			});
			shop.Add(new Item(ItemID.WizardHat)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ItemID.DepthMeter)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			}, VeilwardShopConditions.H3);
			shop.Add(new Item(ItemID.Radar)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			}, VeilwardShopConditions.H4);
			shop.Add(new Item(ItemID.Stopwatch)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			}, VeilwardShopConditions.H4);
			shop.Add(ItemID.Book);
			shop.Add(ItemID.Torch);

			shop.Register();
		}

		public override void TownNPCAttackStrength(ref int damage, ref float knockback)
		{
			damage = 20;
			knockback = 2.5f;
		}

		public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
		{
			cooldown = 30;
			randExtraCooldown = 30;
		}

		public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
		{
			projType = ProjectileID.MagicMissile;
			attackDelay = 10;
		}

		public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
		{
			multiplier = 8f;
		}
	}

	public class ArchivistProfile : ITownNPCProfile
	{
		public int RollVariation()
		{
			return 0;
		}

		public string GetNameForVariant(NPC npc)
		{
			return string.IsNullOrEmpty(npc.GivenName) ? npc.TypeName : npc.GivenName;
		}

		public Asset<Texture2D> GetTextureNPCShouldUse(NPC npc)
		{
			return TextureAssets.Npc[npc.type];
		}

		public int GetHeadTextureIndex(NPC npc)
		{
			return NPCHeadLoader.GetHeadSlot(Archivist.HeadTexturePath);
		}
	}
}
