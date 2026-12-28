using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Materials;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Town
{
	[AutoloadHead]
	public class Spindlewright : ModNPC
	{
		public const string HeadTexturePath = "Veilward/Content/NPCs/Town/Spindlewright_Head";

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
			NPC.lifeMax = 300;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.5f;
			NPC.value = Item.buyPrice(silver: 1);
		}

		public override ITownNPCProfile TownNPCProfile()
		{
			return new SpindlewrightProfile();
		}

		public override bool CanTownNPCSpawn(int numTownNPCs)
		{
			return ModContent.GetInstance<VeilwardWorld>().DownedSpindleWraith;
		}

		public override List<string> SetNPCNameList()
		{
			return new List<string> { "Spindlewright" };
		}

		public override string GetChat()
		{
			if (Main.rand.NextBool(2))
			{
				return Language.GetTextValue("Mods.Veilward.NPCs.Spindlewright.Chat.First");
			}
			return Language.GetTextValue("Mods.Veilward.NPCs.Spindlewright.Chat.Depths");
		}

		public override void SetChatButtons(ref string button, ref string button2)
		{
			button = Language.GetTextValue("LegacyInterface.28");
			button2 = Language.GetTextValue("Mods.Veilward.NPCs.Spindlewright.GuideButton");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (firstButton)
			{
				shopName = "Shop";
			}
			else
			{
				Main.npcChatText = Language.GetTextValue("Mods.Veilward.NPCs.Spindlewright.GuideText");
			}
		}

		public override void AddShops()
		{
			NPCShop shop = new NPCShop(Type, "Shop");

			shop.Add(new Item(ModContent.ItemType<Spoolstone>())
			{
				shopCustomPrice = Item.buyPrice(silver: 1)
			});
			shop.Add(new Item(ModContent.ItemType<FrayedSilk>())
			{
				shopCustomPrice = Item.buyPrice(silver: 1)
			});
			shop.Add(new Item(ModContent.ItemType<FrayedCrystal>())
			{
				shopCustomPrice = Item.buyPrice(silver: 2)
			});
			shop.Add(new Item(ModContent.ItemType<SpoolsteelBar>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<SpindlewrightsWhetstone>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<StitchworkTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<FrayedWrathPotion>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<LoomragePotion>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<PrismManaTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ItemID.Wrench)
			{
				shopCustomPrice = Item.buyPrice(silver: 80)
			});
			shop.Add(new Item(ItemID.WireCutter)
			{
				shopCustomPrice = Item.buyPrice(silver: 80)
			});
			shop.Add(new Item(ItemID.Toolbelt)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ItemID.Toolbox)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ItemID.MechanicalLens)
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			}, VeilwardShopConditions.H2);
			shop.Add(new Item(ItemID.LaserRuler)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			}, VeilwardShopConditions.H2);
			shop.Add(new Item(ItemID.TinkerersWorkshop)
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			}, VeilwardShopConditions.H3);
			shop.Add(ItemID.Torch);
			shop.Add(ItemID.Rope);

			shop.Register();
		}

		public override void TownNPCAttackStrength(ref int damage, ref float knockback)
		{
			damage = 18;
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

	public class SpindlewrightProfile : ITownNPCProfile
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
			return NPCHeadLoader.GetHeadSlot(Spindlewright.HeadTexturePath);
		}
	}
}
