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
using Veilward.Content.Items.Accessories;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Tools;
using Veilward.Systems.Progression;

namespace Veilward.Content.NPCs.Town
{
	[AutoloadHead]
	public class Returned : ModNPC
	{
		public const string HeadTexturePath = "Veilward/Content/NPCs/Town/Returned_Head";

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
			NPC.damage = 24;
			NPC.defense = 20;
			NPC.lifeMax = 400;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.knockBackResist = 0.5f;
			NPC.value = Item.buyPrice(silver: 2);
		}

		public override ITownNPCProfile TownNPCProfile()
		{
			return new ReturnedProfile();
		}

		public override bool CanTownNPCSpawn(int numTownNPCs)
		{
			return ModContent.GetInstance<VeilwardWorld>().DownedEchoOfTheUnraveler;
		}

		public override List<string> SetNPCNameList()
		{
			return new List<string> { Language.GetTextValue("Mods.Veilward.NPCs.Returned.Name") };
		}

		public override string GetChat()
		{
			switch (Main.rand.Next(3))
			{
				case 0:
					return Language.GetTextValue("Mods.Veilward.NPCs.Returned.Chat.Lore");
				case 1:
					return Language.GetTextValue("Mods.Veilward.NPCs.Returned.Chat.Unraveler");
				default:
					return Language.GetTextValue("Mods.Veilward.NPCs.Returned.Chat.Trials");
			}
		}

		public override void SetChatButtons(ref string button, ref string button2)
		{
			button = Language.GetTextValue("LegacyInterface.28");
			button2 = Language.GetTextValue("Mods.Veilward.NPCs.Returned.GuideButton");
		}

		public override void OnChatButtonClicked(bool firstButton, ref string shopName)
		{
			if (firstButton)
			{
				shopName = "Shop";
			}
			else
			{
				Main.npcChatText = Language.GetTextValue("Mods.Veilward.NPCs.Returned.GuideText");
			}
		}

		public override void AddShops()
		{
			NPCShop shop = new NPCShop(Type, "Shop");

			shop.Add(new Item(ModContent.ItemType<TapestryThread>())
			{
				shopCustomPrice = Item.buyPrice(silver: 2)
			});
			shop.Add(new Item(ModContent.ItemType<StarWeft>())
			{
				shopCustomPrice = Item.buyPrice(silver: 5)
			});
			shop.Add(new Item(ModContent.ItemType<ReturnedsCharm>())
			{
				shopCustomPrice = Item.buyPrice(gold: 5)
			});
			shop.Add(new Item(ModContent.ItemType<LastThreadTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ModContent.ItemType<StarwovenCloth>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<TapestryElixir>())
			{
				shopCustomPrice = Item.buyPrice(gold: 3)
			});
			shop.Add(new Item(ModContent.ItemType<StarweaveElixir>())
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ModContent.ItemType<QuakeguardTonic>())
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ModContent.ItemType<StarWeftLure>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1)
			});
			shop.Add(new Item(ModContent.ItemType<ReturnedsWaylight>())
			{
				shopCustomPrice = Item.buyPrice(gold: 1, silver: 50)
			});
			shop.Add(new Item(ItemID.TopHat)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ItemID.TuxedoShirt)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ItemID.TuxedoPants)
			{
				shopCustomPrice = Item.buyPrice(gold: 2)
			});
			shop.Add(new Item(ItemID.GoldenFishingRod)
			{
				shopCustomPrice = Item.buyPrice(gold: 5)
			}, VeilwardShopConditions.PM5);
			shop.Add(new Item(ItemID.SuperAbsorbantSponge)
			{
				shopCustomPrice = Item.buyPrice(gold: 4)
			}, VeilwardShopConditions.PM5);
			shop.Add(new Item(ItemID.CellPhone)
			{
				shopCustomPrice = Item.buyPrice(gold: 15)
			}, VeilwardShopConditions.PM5);
			shop.Add(new Item(ItemID.RodofDiscord)
			{
				shopCustomPrice = Item.buyPrice(gold: 25)
			}, VeilwardShopConditions.PM7);
			shop.Add(ItemID.GreaterHealingPotion);
			shop.Add(ItemID.Torch);

			shop.Register();
		}

		public override void TownNPCAttackStrength(ref int damage, ref float knockback)
		{
			damage = 28;
			knockback = 3f;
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
			multiplier = 9f;
		}
	}

	public class ReturnedProfile : ITownNPCProfile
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
			return NPCHeadLoader.GetHeadSlot(Returned.HeadTexturePath);
		}
	}
}
