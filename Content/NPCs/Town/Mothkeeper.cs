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
	public class Mothkeeper : ModNPC
	{
		public const string HeadTexturePath = "Veilward/Content/NPCs/Town/Mothkeeper_Head";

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
			NPC.damage = 12;
			NPC.defense = 15;
			NPC.lifeMax = 250;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.5f;
			NPC.value = Item.buyPrice(silver: 1);
		}

		public override ITownNPCProfile TownNPCProfile()
		{
			return new MothkeeperProfile();
		}

		public override bool CanTownNPCSpawn(int numTownNPCs)
		{
			return ModContent.GetInstance<VeilwardWorld>().DownedNeedlefang;
		}

		public override List<string> SetNPCNameList()
		{
			return new List<string> { "Mothkeeper" };
		}

		public override string GetChat()
		{
			if (Main.rand.NextBool(2))
			{
				return Language.GetTextValue("Mods.Veilward.NPCs.Mothkeeper.Chat.First");
			}
			return Language.GetTextValue("Mods.Veilward.NPCs.Mothkeeper.Chat.Mothfall");
		}

		public override void SetChatButtons(ref string button, ref string button2)
		{
			button = Language.GetTextValue("LegacyInterface.28");
			button2 = Language.GetTextValue("Mods.Veilward.NPCs.Mothkeeper.GuideButton");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (firstButton)
			{
				shopName = "Shop";
			}
			else
			{
				Main.npcChatText = Language.GetTextValue("Mods.Veilward.NPCs.Mothkeeper.GuideText");
			}
		}

		public override void AddShops()
		{
			NPCShop shop = new NPCShop(Type, "Shop");

			shop.Add(new Item(ModContent.ItemType<GossamerSilk>())
			{
				shopCustomPrice = Item.buyPrice(silver: 3)
			});
			shop.Add(new Item(ModContent.ItemType<MothAmber>())
			{
				shopCustomPrice = Item.buyPrice(silver: 5)
			});
			shop.Add(new Item(ModContent.ItemType<MothkeepersLantern>())
			{
				shopCustomPrice = Item.buyPrice(silver: 90)
			});
			shop.Add(new Item(ModContent.ItemType<MothlightBrew>())
			{
				shopCustomPrice = Item.buyPrice(silver: 80)
			});
			shop.Add(new Item(ModContent.ItemType<SilkstepDraught>())
			{
				shopCustomPrice = Item.buyPrice(silver: 80)
			});
			shop.Add(new Item(ModContent.ItemType<WeftfeatherPotion>())
			{
				shopCustomPrice = Item.buyPrice(silver: 80)
			});
			shop.Add(new Item(ModContent.ItemType<MothswarmElixir>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1, silver: 20)
			});
			shop.Add(new Item(ModContent.ItemType<ResonantCallTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1, silver: 50)
			}, VeilwardShopConditions.P2);
			shop.Add(new Item(ItemID.Bottle)
			{
				shopCustomPrice = Item.buyPrice(silver: 10)
			});
			shop.Add(new Item(ItemID.Campfire)
			{
				shopCustomPrice = Item.buyPrice(silver: 60)
			});
			shop.Add(new Item(ItemID.FireflyinaBottle)
			{
				shopCustomPrice = Item.buyPrice(silver: 75)
			}, VeilwardShopConditions.P2);
			shop.Add(ItemID.Torch);
			shop.Add(ItemID.Rope);

			shop.Register();
		}

		public override void TownNPCAttackStrength(ref int damage, ref float knockback)
		{
			damage = 14;
			knockback = 2f;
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

	public class MothkeeperProfile : ITownNPCProfile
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
			return NPCHeadLoader.GetHeadSlot(Mothkeeper.HeadTexturePath);
		}
	}
}
