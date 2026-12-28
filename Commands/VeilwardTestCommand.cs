using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Veilward.Content.Items.Accessories;
using Veilward.Content.Items.Armor;
using Veilward.Content.Items.Consumables;
using Veilward.Content.Items.Materials;
using Veilward.Content.Items.Placeables;
using Veilward.Content.Items.Tools;
using Veilward.Content.Items.Vanity;
using Veilward.Content.Items.Weapons;
using Veilward.Content.NPCs.Bosses;
using Veilward.Content.NPCs.Minibosses;
using Veilward.Content.NPCs.Town;
using Veilward.Content.Tiles;
using Veilward.Systems.Events;
using Veilward.Systems.Progression;
using Veilward.Systems.Testing;

namespace Veilward.Commands
{
	public class VeilwardTestCommand : ModCommand
	{
		public override string Command => "vtest";

		public override CommandType Type => CommandType.Chat;

		public override string Usage => "/vtest <kit|gear|gear2|gear3|gear4|gear5|gear6|gear7|gear8|gear9|gear10|gear11|gear12|gear13|gear14|gear15|gear16|boss|boss2|boss3|boss4|boss5|boss6|boss7|boss8|boss9|boss10|boss11|boss12|boss13|boss14|boss15|boss16|stalker|mimic|knight|matriarch|echo|prime|weaver|mothkeeper|spindlewright|archivist|returned|mothfall|silkstorm|tide|loomquake|weft|weft2|weft3|weft4|weft5|extra|armor|bags|pity|token|cycle|markers|rules|bossphase|eventwave|resetevents|craft|site|cheat|testblade|house|fixarena|hardmode|moonlord|allprogress|worldcheck|spawn|status|progress|progress2|progress3|progress4|progress5|progress6|progress7|progress8|progress9|progress10|progress11|progress12|progress13|progress14|progress15|progress16|reach|sanctum|depths|tapestry|help>";

		public override string Description => "Veilward developer testing commands.";

		public override void Action(CommandCaller caller, string input, string[] args)
		{
			Player player = caller.Player;
			string sub = args.Length == 0 ? "help" : args[0].ToLowerInvariant();

			if (sub.StartsWith("site", StringComparison.Ordinal) && sub.Length > 4 && int.TryParse(sub.Substring(4), out int siteFromSuffix))
			{
				TeleportToBossSite(player, caller, siteFromSuffix);
				return;
			}

			switch (sub)
			{
				case "kit":
					GiveItem(player, ModContent.ItemType<MothswarmElixir>(), 5);
					GiveItem(player, ModContent.ItemType<LoomResonanceTonic>(), 5);
					GiveItem(player, ModContent.ItemType<LastStandTonic>(), 5);
					GiveItem(player, ModContent.ItemType<ResonantCallTonic>(), 5);
					GiveItem(player, ModContent.ItemType<EventFocusTonic>(), 5);
					GiveItem(player, ModContent.ItemType<WeaversTraceChalk>(), 5);
					GiveItem(player, ModContent.ItemType<MothkeepersLantern>(), 5);
					GiveItem(player, ModContent.ItemType<SpindlewrightsWhetstone>(), 5);
					GiveItem(player, ModContent.ItemType<ArchivistsFieldLens>(), 5);
					GiveItem(player, ModContent.ItemType<ReturnedsWaylight>(), 5);
					GiveItem(player, ModContent.ItemType<GossamerLure>(), 5);
					GiveItem(player, ModContent.ItemType<SerratedLure>(), 5);
					GiveItem(player, ModContent.ItemType<GossamerSilk>(), 30);
					GiveItem(player, ModContent.ItemType<MothAmber>(), 10);
					GiveItem(player, ModContent.ItemType<Veilbloom>(), 10);
					GiveItem(player, ModContent.ItemType<MothlightDust>(), 10);
					GiveItem(player, ModContent.ItemType<NeedleFang>(), 10);
					GiveItem(player, ModContent.ItemType<SilkLure>(), 5);
					GiveItem(player, ModContent.ItemType<Spoolstone>(), 10);
					GiveItem(player, ModContent.ItemType<MimicSpool>(), 5);
					GiveItem(player, ModContent.ItemType<WardensWeft>(), 10);
					GiveItem(player, ModContent.ItemType<LoomSeal>(), 5);
					GiveItem(player, ModContent.ItemType<UnraveledKnot>(), 10);
					GiveItem(player, ModContent.ItemType<FrayedOffering>(), 5);
					GiveItem(player, ModContent.ItemType<SpindleWraithCore>(), 10);
					GiveItem(player, ModContent.ItemType<WraithSpindle>(), 5);
					GiveItem(player, ModContent.ItemType<FrayedCrystal>(), 10);
					GiveItem(player, ModContent.ItemType<FrayedSilk>(), 10);
					GiveItem(player, ModContent.ItemType<SpoolwyrmScale>(), 10);
					GiveItem(player, ModContent.ItemType<SpoolwyrmBait>(), 5);
					GiveItem(player, ModContent.ItemType<ChoirShard>(), 10);
					GiveItem(player, ModContent.ItemType<HymnalOfFraying>(), 5);
					GiveItem(player, ModContent.ItemType<ColossusStitch>(), 10);
					GiveItem(player, ModContent.ItemType<StitchworkIdol>(), 5);
					GiveItem(player, ModContent.ItemType<HeraldsFray>(), 10);
					GiveItem(player, ModContent.ItemType<HeraldToken>(), 5);
					GiveItem(player, ModContent.ItemType<StitchboundSigil>(), 5);
					GiveItem(player, ModContent.ItemType<StitchboundPlate>(), 10);
					GiveItem(player, ModContent.ItemType<TornTapestryPage>(), 5);
					GiveItem(player, ModContent.ItemType<LoomCodex>(), 1);
					GiveItem(player, ModContent.ItemType<Tidecaller>(), 5);
					GiveItem(player, ModContent.ItemType<TideboundWeft>(), 5);
					GiveItem(player, ModContent.ItemType<AscendantLoomcore>(), 10);
					GiveItem(player, ModContent.ItemType<AscendantSigil>(), 5);
					GiveItem(player, ModContent.ItemType<MothqueenScale>(), 10);
					GiveItem(player, ModContent.ItemType<MothqueenCrown>(), 5);
					GiveItem(player, ModContent.ItemType<StarSpindleCore>(), 10);
					GiveItem(player, ModContent.ItemType<StarSpindleKey>(), 5);
					GiveItem(player, ModContent.ItemType<OraclesEye>(), 10);
					GiveItem(player, ModContent.ItemType<FrayedEye>(), 5);
					GiveItem(player, ModContent.ItemType<EchoingFray>(), 10);
					GiveItem(player, ModContent.ItemType<EchoChime>(), 5);
					GiveItem(player, ModContent.ItemType<UnwovenCrownShard>(), 10);
					GiveItem(player, ModContent.ItemType<UnwovenCrown>(), 5);
					GiveItem(player, ModContent.ItemType<TheFinalFray>(), 10);
					GiveItem(player, ModContent.ItemType<LastSpindle>(), 5);
					GiveItem(player, ModContent.ItemType<TapestryThread>(), 10);
					GiveItem(player, ModContent.ItemType<StarWeft>(), 10);
					GiveItem(player, ModContent.ItemType<ReturnedsCharm>(), 1);
					GiveItem(player, ModContent.ItemType<LastThreadTonic>(), 5);
					GiveItem(player, ModContent.ItemType<EchoShard>(), 5);
					GiveItem(player, ModContent.ItemType<PrimeLoomKey>(), 5);
					GiveItem(player, ModContent.ItemType<FrayedEchoCore>(), 10);
					GiveItem(player, ModContent.ItemType<LoomCore>(), 10);
					GiveItem(player, ModContent.ItemType<EchoCoreBand>(), 1);
					GiveItem(player, ModContent.ItemType<LoomPulse>(), 5);
					GiveItem(player, ModContent.ItemType<QuakeThread>(), 10);
					GiveItem(player, ModContent.ItemType<TrialSigil1>(), 1);
					GiveItem(player, ModContent.ItemType<TrialSigil2>(), 1);
					GiveItem(player, ModContent.ItemType<TrialSigil3>(), 1);
					GiveItem(player, ModContent.ItemType<TrialSigil4>(), 1);
					GiveItem(player, ModContent.ItemType<TrialSigil5>(), 1);
					GiveItem(player, ModContent.ItemType<TrialThread>(), 10);
					GiveItem(player, ModContent.ItemType<WeftboundEmblem>(), 1);
					GiveItem(player, ModContent.ItemType<WeaversThread>(), 10);
					GiveItem(player, ModContent.ItemType<LoomPrimer>(), 1);
					GiveItem(player, ItemID.TargetDummy, 1);
					caller.Reply("Veilward test kit granted.", Color.LightGreen);
					WarnIfInventoryFull(player, caller);
					break;

				case "gear":
					GiveItem(player, ModContent.ItemType<MothlightBlade>(), 1);
					GiveItem(player, ModContent.ItemType<MatronsSpindle>(), 1);
					GiveItem(player, ModContent.ItemType<LuminousCocoon>(), 1);
					GiveItem(player, ModContent.ItemType<MothlingStaff>(), 1);
					GiveItem(player, ModContent.ItemType<ThreadOfDawn>(), 1);
					GiveItem(player, ModContent.ItemType<MothlightCharm>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerHood>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerCowl>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerRobe>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<LoomPrimer>(), 1);
					caller.Reply("P1 Mothlight Matron gear granted.", Color.LightGreen);
					break;

				case "gear2":
					GiveItem(player, ModContent.ItemType<Fangpiercer>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangRepeater>(), 1);
					GiveItem(player, ModContent.ItemType<NeedleShardStaff>(), 1);
					GiveItem(player, ModContent.ItemType<BurrowFangStaff>(), 1);
					GiveItem(player, ModContent.ItemType<TensionWire>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangPendant>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangMask>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangVisor>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangGreaves>(), 1);
					caller.Reply("P2 Needlefang gear granted.", Color.LightGreen);
					break;

				case "gear3":
					GiveItem(player, ModContent.ItemType<WardensLoomblade>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleVolley>(), 1);
					GiveItem(player, ModContent.ItemType<WardensWarp>(), 1);
					GiveItem(player, ModContent.ItemType<LoomSentinelStaff>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardensThread>(), 1);
					GiveItem(player, ModContent.ItemType<OathAnchor>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardenHelm>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardenBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardenGreaves>(), 1);
					caller.Reply("P3 Loomwarden gear granted.", Color.LightGreen);
					break;

				case "gear4":
					GiveItem(player, ModContent.ItemType<HandOfSeverance>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedBoltLauncher>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelingRay>(), 1);
					GiveItem(player, ModContent.ItemType<HandshardSummon>(), 1);
					GiveItem(player, ModContent.ItemType<SeveringThread>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelingBand>(), 1);
					caller.Reply("P4 Unraveling Hand gear granted.", Color.LightGreen);
					break;

				case "gear5":
					GiveItem(player, ModContent.ItemType<WraithSpindleblade>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithBow>(), 1);
					GiveItem(player, ModContent.ItemType<WraithSpindleStaff>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWispStaff>(), 1);
					GiveItem(player, ModContent.ItemType<WraithThread>(), 1);
					GiveItem(player, ModContent.ItemType<WraithsTension>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithMask>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithHood>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithGreaves>(), 1);
					caller.Reply("H1 Spindle Wraith gear granted.", Color.LightGreen);
					break;

				case "gear6":
					GiveItem(player, ModContent.ItemType<SpoolwyrmFangs>(), 1);
					GiveItem(player, ModContent.ItemType<SpoolCannon>(), 1);
					GiveItem(player, ModContent.ItemType<SpoolwyrmCoilStaff>(), 1);
					GiveItem(player, ModContent.ItemType<SpoolwormStaff>(), 1);
					GiveItem(player, ModContent.ItemType<SpoolChain>(), 1);
					GiveItem(player, ModContent.ItemType<SpoolwyrmSash>(), 1);
					caller.Reply("H2 Spoolwyrm gear granted.", Color.LightGreen);
					break;

				case "gear7":
					GiveItem(player, ModContent.ItemType<ChoirbreakerBlade>(), 1);
					GiveItem(player, ModContent.ItemType<Hymnbow>(), 1);
					GiveItem(player, ModContent.ItemType<RequiemStaff>(), 1);
					GiveItem(player, ModContent.ItemType<ChoirlingStaff>(), 1);
					GiveItem(player, ModContent.ItemType<DissonantThread>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedChoirBell>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedMask>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedCirclet>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedRobe>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedLeggings>(), 1);
					caller.Reply("H3 Frayed Choir gear granted.", Color.LightGreen);
					break;

				case "gear8":
					GiveItem(player, ModContent.ItemType<ColossusNeedle>(), 1);
					GiveItem(player, ModContent.ItemType<StitchworkCannon>(), 1);
					GiveItem(player, ModContent.ItemType<StitchworkSigilStaff>(), 1);
					GiveItem(player, ModContent.ItemType<StitchedGuardianStaff>(), 1);
					GiveItem(player, ModContent.ItemType<ColossusAnchor>(), 1);
					GiveItem(player, ModContent.ItemType<ColossusCarapace>(), 1);
					caller.Reply("H4 Stitchwork Colossus gear granted.", Color.LightGreen);
					break;

				case "gear9":
					GiveItem(player, ModContent.ItemType<HeraldsSeverance>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldsLongbow>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldsUnraveling>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldsEnvoyStaff>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldsWarp>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldsSeal>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldHelm>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldGreaves>(), 1);
					caller.Reply("H5 Unraveling Herald gear granted.", Color.LightGreen);
					break;

				case "gear10":
					GiveItem(player, ModContent.ItemType<AscendantLoomblade>(), 1);
					GiveItem(player, ModContent.ItemType<LoomguardRepeater>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantWarpStaff>(), 1);
					GiveItem(player, ModContent.ItemType<LoomguardSentinelStaff>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantThread>(), 1);
					GiveItem(player, ModContent.ItemType<LoomguardCrest>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantHelm>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantGreaves>(), 1);
					caller.Reply("PM1 Loomguard Ascendant gear granted.", Color.LightGreen);
					break;

				case "gear11":
					GiveItem(player, ModContent.ItemType<MothqueenTalons>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenNeedlebow>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenWingStaff>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenBroodStaff>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenSilk>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantMothwing>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenVisor>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenCowl>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenGreaves>(), 1);
					caller.Reply("PM2 Mothqueen Ascendant gear granted.", Color.LightGreen);
					break;

				case "gear12":
					GiveItem(player, ModContent.ItemType<StarspindleBlade>(), 1);
					GiveItem(player, ModContent.ItemType<StarweftBow>(), 1);
					GiveItem(player, ModContent.ItemType<StarspindleStaff>(), 1);
					GiveItem(player, ModContent.ItemType<StarlingStaff>(), 1);
					GiveItem(player, ModContent.ItemType<StarThread>(), 1);
					GiveItem(player, ModContent.ItemType<StarspindleCharm>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaveHood>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaveRobe>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaveLeggings>(), 1);
					caller.Reply("PM3 The Spindle of Stars gear granted.", Color.LightGreen);
					break;

				case "gear13":
					GiveItem(player, ModContent.ItemType<OraclesSeveringEdge>(), 1);
					GiveItem(player, ModContent.ItemType<OraclesGaze>(), 1);
					GiveItem(player, ModContent.ItemType<OraclesProphecyStaff>(), 1);
					GiveItem(player, ModContent.ItemType<OraclesEchoStaff>(), 1);
					GiveItem(player, ModContent.ItemType<OraclesWeave>(), 1);
					GiveItem(player, ModContent.ItemType<OraclesThirdEye>(), 1);
					caller.Reply("PM4 The Frayed Oracle gear granted.", Color.LightGreen);
					break;

				case "gear14":
					GiveItem(player, ModContent.ItemType<EchoingSeverance>(), 1);
					GiveItem(player, ModContent.ItemType<EchoingVolley>(), 1);
					GiveItem(player, ModContent.ItemType<EchoingThreadStaff>(), 1);
					GiveItem(player, ModContent.ItemType<EchoingSummons>(), 1);
					GiveItem(player, ModContent.ItemType<EchoingWeft>(), 1);
					GiveItem(player, ModContent.ItemType<EchoingHeart>(), 1);
					caller.Reply("PM5 Echo of the Unraveler gear granted.", Color.LightGreen);
					break;

				case "gear15":
					GiveItem(player, ModContent.ItemType<UnwovenKingsEdge>(), 1);
					GiveItem(player, ModContent.ItemType<UnwovenKingsArbalest>(), 1);
					GiveItem(player, ModContent.ItemType<UnwovenCrownStaff>(), 1);
					GiveItem(player, ModContent.ItemType<UnwovenKingsCourt>(), 1);
					GiveItem(player, ModContent.ItemType<UnwovenThread>(), 1);
					GiveItem(player, ModContent.ItemType<UnwovenKingsMantle>(), 1);
					caller.Reply("PM6 The Unwoven King gear granted.", Color.LightGreen);
					break;

				case "gear16":
					GiveItem(player, ModContent.ItemType<UnravelersEnd>(), 1);
					GiveItem(player, ModContent.ItemType<LastThreadBow>(), 1);
					GiveItem(player, ModContent.ItemType<TheUnravelersStaff>(), 1);
					GiveItem(player, ModContent.ItemType<FinalTapestryStaff>(), 1);
					GiveItem(player, ModContent.ItemType<EndOfTheTapestry>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelersTear>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelerHood>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelerRobe>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelerLeggings>(), 1);
					caller.Reply("PM7 The Unraveler gear granted.", Color.LightGreen);
					break;

				case "testblade":
					Item testBlade = new Item(ModContent.ItemType<UnravelersEnd>());
					testBlade.damage = 8000;
					testBlade.useTime = 8;
					testBlade.useAnimation = 8;
					testBlade.autoReuse = true;
					testBlade.crit = 50;
					testBlade.ArmorPenetration = 100;
					testBlade.knockBack = 10f;
					testBlade.scale = 2f;
					testBlade.shootSpeed = 20f;
					player.QuickSpawnItem(player.GetSource_FromThis(), testBlade);
					caller.Reply("Test blade granted: supercharged Unraveler's End (8000 damage, fast swing, 50% crit, 100 armor pen).", Color.LightGreen);
					break;

				case "boss":
					int bossIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<MothlightMatron>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, bossIndex);
					}
					caller.Reply("Spawned Mothlight Matron.", Color.LightGreen);
					break;

				case "boss2":
					int boss2Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheNeedlefang>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss2Index);
					}
					caller.Reply("Spawned The Needlefang.", Color.LightGreen);
					break;

				case "boss3":
					int boss3Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<Loomwarden>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss3Index);
					}
					caller.Reply("Spawned Loomwarden.", Color.LightGreen);
					break;

				case "boss4":
					int boss4Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheUnravelingHand>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss4Index);
					}
					caller.Reply("Spawned The Unraveling Hand.", Color.LightGreen);
					break;

				case "boss5":
					int boss5Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<SpindleWraith>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss5Index);
					}
					caller.Reply("Spawned Spindle Wraith.", Color.LightGreen);
					break;

				case "boss6":
					int boss6Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheSpoolwyrm>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss6Index);
					}
					caller.Reply("Spawned The Spoolwyrm.", Color.LightGreen);
					break;

				case "boss7":
					int boss7Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheFrayedChoir>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss7Index);
					}
					caller.Reply("Spawned The Frayed Choir.", Color.LightGreen);
					break;

				case "boss8":
					int boss8Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<StitchworkColossus>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss8Index);
					}
					caller.Reply("Spawned Stitchwork Colossus.", Color.LightGreen);
					break;

				case "boss9":
					int boss9Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheUnravelingHerald>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss9Index);
					}
					caller.Reply("Spawned The Unraveling Herald.", Color.LightGreen);
					break;

				case "boss10":
					int boss10Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<LoomguardAscendant>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss10Index);
					}
					caller.Reply("Spawned Loomguard Ascendant.", Color.LightGreen);
					break;

				case "boss11":
					int boss11Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<MothqueenAscendant>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss11Index);
					}
					caller.Reply("Spawned Mothqueen Ascendant.", Color.LightGreen);
					break;

				case "boss12":
					int boss12Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheSpindleOfStars>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss12Index);
					}
					caller.Reply("Spawned The Spindle of Stars.", Color.LightGreen);
					break;

				case "boss13":
					int boss13Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheFrayedOracle>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss13Index);
					}
					caller.Reply("Spawned The Frayed Oracle.", Color.LightGreen);
					break;

				case "boss14":
					int boss14Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<EchoOfTheUnraveler>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss14Index);
					}
					caller.Reply("Spawned Echo of the Unraveler.", Color.LightGreen);
					break;

				case "boss15":
					int boss15Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheUnwovenKing>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss15Index);
					}
					caller.Reply("Spawned The Unwoven King.", Color.LightGreen);
					break;

				case "boss16":
					int boss16Index = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheUnraveler>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, boss16Index);
					}
					caller.Reply("Spawned The Unraveler.", Color.LightGreen);
					break;

				case "stalker":
					int stalkerIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<GossamerStalker>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, stalkerIndex);
					}
					caller.Reply("Spawned Gossamer Stalker.", Color.LightGreen);
					break;

				case "mimic":
					int mimicIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<SpoolMimic>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, mimicIndex);
					}
					caller.Reply("Spawned Spool Mimic.", Color.LightGreen);
					break;

				case "knight":
					int knightIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<StitchboundKnight>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, knightIndex);
					}
					caller.Reply("Spawned Stitchbound Knight.", Color.LightGreen);
					break;

				case "matriarch":
					int matriarchIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<NeedlewingMatriarch>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, matriarchIndex);
					}
					caller.Reply("Spawned Needlewing Matriarch.", Color.LightGreen);
					break;

				case "echo":
					int echoIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<FrayedEcho>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, echoIndex);
					}
					caller.Reply("Spawned Frayed Echo.", Color.LightGreen);
					break;

				case "prime":
					int primeIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<LoomguardPrime>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, primeIndex);
					}
					caller.Reply("Spawned Loomguard Prime.", Color.LightGreen);
					break;

				case "weaver":
					int weaverIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<TheWeaver>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, weaverIndex);
					}
					caller.Reply("Spawned The Weaver.", Color.LightGreen);
					break;

				case "mothkeeper":
					int mothkeeperIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<Mothkeeper>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, mothkeeperIndex);
					}
					caller.Reply("Spawned Mothkeeper.", Color.LightGreen);
					break;

				case "spindlewright":
					int spindlewrightIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<Spindlewright>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, spindlewrightIndex);
					}
					caller.Reply("Spawned Spindlewright.", Color.LightGreen);
					break;

				case "archivist":
					int archivistIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<Archivist>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, archivistIndex);
					}
					caller.Reply("Spawned The Archivist.", Color.LightGreen);
					break;

				case "returned":
					int returnedIndex = NPC.NewNPC(player.GetSource_FromThis(), (int)Main.MouseWorld.X, (int)Main.MouseWorld.Y, ModContent.NPCType<Returned>());
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, returnedIndex);
					}
					caller.Reply("Spawned The Returned.", Color.LightGreen);
					break;

				case "mothfall":
					ModContent.GetInstance<MothfallSystem>().ForceStart();
					caller.Reply("Forced Mothfall event to start.", Color.LightGreen);
					break;

				case "silkstorm":
					ModContent.GetInstance<SilkstormSystem>().ForceStart();
					caller.Reply("Forced Silkstorm event to start.", Color.LightGreen);
					break;

				case "tide":
					ModContent.GetInstance<UnravelingTideSystem>().ForceStart();
					caller.Reply("Forced Unraveling Tide event to start.", Color.LightGreen);
					break;

				case "loomquake":
					ModContent.GetInstance<LoomquakeSystem>().ForceStart();
					caller.Reply("Forced Loomquake event to start.", Color.LightGreen);
					break;

				case "weft":
				case "weft2":
				case "weft3":
				case "weft4":
				case "weft5":
					int weftTier = sub == "weft" ? 1 : sub[4] - '0';
					ModContent.GetInstance<WeftTrialSystem>().ForceStart(weftTier);
					caller.Reply($"Forced Weft Trial Tier {weftTier} to start.", Color.LightGreen);
					break;

				case "extra":
					GiveItem(player, ModContent.ItemType<SpoolsteelBar>(), 20);
					GiveItem(player, ModContent.ItemType<GossamerCloth>(), 20);
					GiveItem(player, ModContent.ItemType<StarwovenCloth>(), 20);
					GiveItem(player, ModContent.ItemType<PrismThread>(), 20);
					GiveItem(player, ModContent.ItemType<StarWeftLure>(), 10);
					GiveItem(player, ModContent.ItemType<StarforgedPickaxe>(), 1);
					GiveItem(player, ModContent.ItemType<StarforgedHammer>(), 1);
					GiveItem(player, ModContent.ItemType<VeilbloomCharm>(), 1);
					GiveItem(player, ModContent.ItemType<SpoolstoneGuard>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedCrystalRing>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangBand>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithCharm>(), 1);
					GiveItem(player, ModContent.ItemType<ChoirHarmonic>(), 1);
					GiveItem(player, ModContent.ItemType<LoomguardCounter>(), 1);
					GiveItem(player, ModContent.ItemType<HuntersSigil>(), 1);
					GiveItem(player, ModContent.ItemType<ManaOverflowMantle>(), 1);
					GiveItem(player, ModContent.ItemType<WeaversCommandWhistle>(), 1);
					GiveItem(player, ModContent.ItemType<ColossusBelt>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldsEmblem>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantAegis>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenVeil>(), 1);
					GiveItem(player, ModContent.ItemType<StarspindleFocus>(), 1);
					GiveItem(player, ModContent.ItemType<ReturnedsWaylight>(), 5);
					GiveItem(player, ModContent.ItemType<OracleSight>(), 1);
					GiveItem(player, ModContent.ItemType<UnwovenCrownBand>(), 1);
					GiveItem(player, ModContent.ItemType<FinalFrayCharm>(), 1);
					GiveItem(player, ModContent.ItemType<DowsingLens>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerLongbow>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangGlaive>(), 1);
					GiveItem(player, ModContent.ItemType<WardensScepter>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedHandCrossbow>(), 1);
					GiveItem(player, ModContent.ItemType<WraithsGlaive>(), 1);
					GiveItem(player, ModContent.ItemType<SpoolwyrmLauncher>(), 1);
					GiveItem(player, ModContent.ItemType<ChoirHymnStaff>(), 1);
					GiveItem(player, ModContent.ItemType<ColossusWarhammer>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldsRiftStaff>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantShardBow>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenGlaive>(), 1);
					GiveItem(player, ModContent.ItemType<StarspindleWand>(), 1);
					GiveItem(player, ModContent.ItemType<OracleDuskBlade>(), 1);
					GiveItem(player, ModContent.ItemType<EchoingLongbow>(), 1);
					GiveItem(player, ModContent.ItemType<UnwovenKingsHalberd>(), 1);
					GiveItem(player, ModContent.ItemType<TapestryBreaker>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerSalve>(), 3);
					GiveItem(player, ModContent.ItemType<TapestryElixir>(), 3);
					GiveItem(player, ModContent.ItemType<MothlightBrew>(), 2);
					GiveItem(player, ModContent.ItemType<SilkstepDraught>(), 2);
					GiveItem(player, ModContent.ItemType<StitchworkTonic>(), 2);
					GiveItem(player, ModContent.ItemType<FrayedWrathPotion>(), 2);
					GiveItem(player, ModContent.ItemType<LoomragePotion>(), 2);
					GiveItem(player, ModContent.ItemType<StarweaveElixir>(), 2);
					GiveItem(player, ModContent.ItemType<PrismManaTonic>(), 2);
					GiveItem(player, ModContent.ItemType<QuakeguardTonic>(), 2);
					GiveItem(player, ModContent.ItemType<StarfinderDraught>(), 2);
					GiveItem(player, ModContent.ItemType<WeftfeatherPotion>(), 2);
					GiveItem(player, ModContent.ItemType<SummonersDraught>(), 2);
					GiveItem(player, ModContent.ItemType<AmmoReserveTonic>(), 2);
					GiveItem(player, ModContent.ItemType<MothwhisperMask>(), 1);
					GiveItem(player, ModContent.ItemType<MothwhisperRobe>(), 1);
					GiveItem(player, ModContent.ItemType<MothwhisperLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<LoomtenderMask>(), 1);
					GiveItem(player, ModContent.ItemType<LoomtenderRobe>(), 1);
					GiveItem(player, ModContent.ItemType<LoomtenderLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaverHood>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaverRobe>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaverLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<TrialboundMask>(), 1);
					GiveItem(player, ModContent.ItemType<TrialboundBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<TrialboundGreaves>(), 1);
					caller.Reply("Veilward 9C extra item kit granted.", Color.LightGreen);
					WarnIfInventoryFull(player, caller);
					break;

				case "bags":
					GiveItem(player, ModContent.ItemType<MothlightMatronBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheNeedlefangBag>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardenBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheUnravelingHandBag>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheSpoolwyrmBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheFrayedChoirBag>(), 1);
					GiveItem(player, ModContent.ItemType<StitchworkColossusBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheUnravelingHeraldBag>(), 1);
					GiveItem(player, ModContent.ItemType<LoomguardAscendantBag>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenAscendantBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheSpindleOfStarsBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheFrayedOracleBag>(), 1);
					GiveItem(player, ModContent.ItemType<EchoOfTheUnravelerBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheUnwovenKingBag>(), 1);
					GiveItem(player, ModContent.ItemType<TheUnravelerBag>(), 1);
					caller.Reply("All 16 boss treasure bags granted (right-click to open). Each bag guarantees its main material (4 Classic / 6 Expert, PM7 6/8); bonus weapon rolls 1/3 with 2-miss pity and drops a Boss Weapon Pattern (3-way choice incl. summon staff); trophy 10%, mask 1/7 (~14.3%) per bag.", Color.LightGreen);
					WarnIfInventoryFull(player, caller);
					break;

				case "pity":
				{
					BagPityPlayer pity = player.GetModPlayer<BagPityPlayer>();
					if (args.Length >= 2 && int.TryParse(args[1], out int streak))
					{
						streak = Math.Clamp(streak, 0, PityWeaponDropRule.PityMissesBeforeGuarantee);
						pity.WeaponMissStreak = streak;
						caller.Reply(streak >= PityWeaponDropRule.PityMissesBeforeGuarantee
							? $"Bag pity miss streak set to {streak}/{PityWeaponDropRule.PityMissesBeforeGuarantee}: the next opened boss bag is guaranteed to drop a bonus weapon."
							: $"Bag pity miss streak set to {streak}/{PityWeaponDropRule.PityMissesBeforeGuarantee}.", Color.LightGreen);
					}
					else
					{
						caller.Reply($"Bag pity miss streak: {pity.WeaponMissStreak}/{PityWeaponDropRule.PityMissesBeforeGuarantee} (bonus weapon 1/3; guaranteed when streak reaches {PityWeaponDropRule.PityMissesBeforeGuarantee}). Use /vtest pity <0-2> to set it.", Color.LightYellow);
					}
					break;
				}

				case "token":
				{
					int tokenSlot = 1;
					if (args.Length >= 2 && int.TryParse(args[1], out int parsedSlot))
					{
						tokenSlot = Math.Clamp(parsedSlot, 1, 16);
					}
					Item token = new Item(ModContent.ItemType<BossWeaponToken>());
					if (token.ModItem is BossWeaponToken bossToken)
					{
						bossToken.BossSlot = tokenSlot;
					}
					player.QuickSpawnItem(player.GetSource_FromThis(), token);
					caller.Reply($"Granted a Boss Weapon Pattern for slot {tokenSlot}. Right-click it to choose 1 of 3 weapons.", Color.LightGreen);
					break;
				}

				case "cycle":
				{
					int listed = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC npc = Main.npc[i];
						if (npc == null || !npc.active)
						{
							continue;
						}
						BossSpectacleGlobalNPC spectacle = npc.GetGlobalNPC<BossSpectacleGlobalNPC>();
						if (spectacle == null || spectacle.BossSlot <= 0 || spectacle.BossSlot > 16)
						{
							continue;
						}
						int slot = spectacle.BossSlot;
						int phase = Math.Clamp(spectacle.LastPhase, 0, 2);
						int nextPattern = BossSpectacleGlobalNPC.GetPatternForPhase(slot, phase, spectacle.PatternIndex);
						int cycleLength = BossSpectacleGlobalNPC.GetBossPatternCycleLength(slot);
						string[] cycleParts = new string[cycleLength];
						for (int c = 0; c < cycleLength; c++)
						{
							cycleParts[c] = PatternDisplayName(BossSpectacleGlobalNPC.GetBossPatternCycleEntry(slot, c));
						}
						string bossName = Lang.GetNPCNameValue(npc.type);
						float seconds = Math.Max(0f, spectacle.PatternTimer / 60f);
						caller.Reply($"{bossName} (slot {slot}, phase {phase + 1}, phase loop index {spectacle.PatternIndex}): next = {PatternDisplayName(nextPattern)} in {seconds:0.0}s (telegraph at {BossSpectacleGlobalNPC.PatternTelegraphTicks / 60f:0.0}s) | loop: {string.Join(" > ", cycleParts)}", Color.LightGreen);
						listed++;
					}
					if (listed == 0)
					{
						caller.Reply("No active Veilward boss found. Summon a boss first to inspect its fixed pattern loop.", Color.Orange);
					}
					break;
				}

				case "markers":
				{
					EventMarkerKind[] kinds =
					{
						EventMarkerKind.Silkstorm,
						EventMarkerKind.Tide,
						EventMarkerKind.Loomquake,
						EventMarkerKind.Mothfall,
						EventMarkerKind.GossamerShift,
						EventMarkerKind.DepthsShift,
						EventMarkerKind.TapestryShift
					};
					int placed = 0;
					int baseTileX = (int)(player.Center.X / 16f);
					int baseTileY = (int)(player.Center.Y / 16f);
					for (int i = 0; i < kinds.Length; i++)
					{
						int tx = baseTileX + (i - 3) * 4;
						if (EventWorldMarkers.TryPlaceNear(kinds[i], tx, baseTileY, out _, out _, 12, 60))
						{
							placed++;
						}
					}
					caller.Reply($"Placed {placed}/7 world marker tiles near you (right-click them to interact).", Color.LightGreen);
					break;
				}

				case "rules":
				{
					int modified = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC npc = Main.npc[i];
						if (npc == null || !npc.active)
						{
							continue;
						}
						float ratio = 0f;
						if (npc.type == ModContent.NPCType<TheSpoolwyrm>())
						{
							ratio = 0.49f;
						}
						else if (npc.type == ModContent.NPCType<EchoOfTheUnraveler>())
						{
							ratio = 0.54f;
						}
						else if (npc.type == ModContent.NPCType<TheUnraveler>())
						{
							ratio = 0.29f;
						}
						else if (npc.type == ModContent.NPCType<TheUnravelingHand>()
							|| npc.type == ModContent.NPCType<TheFrayedChoir>()
							|| npc.type == ModContent.NPCType<StitchworkColossus>()
							|| npc.type == ModContent.NPCType<LoomguardAscendant>()
							|| npc.type == ModContent.NPCType<TheFrayedOracle>()
							|| npc.type == ModContent.NPCType<TheUnravelingHerald>())
						{
							ratio = 0.49f;
						}
						if (ratio <= 0f)
						{
							continue;
						}
						npc.life = System.Math.Max(1, (int)(npc.lifeMax * ratio));
						npc.netUpdate = true;
						if (Main.netMode == NetmodeID.Server)
						{
							NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, i);
						}
						modified++;
					}
					caller.Reply(modified > 0
						? $"Pushed {modified} active rule boss(es) to just below their trigger threshold (H4/P4/H3/H2/PM1/PM4/H5 50% / PM5 55% / PM7 30%)."
						: "No active rule boss found (summon H4/P4/H3/H2/PM1/PM4/H5/PM5/PM7 first).", modified > 0 ? Color.LightGreen : Color.Orange);
					break;
				}

				case "bossphase":
				{
					float ratio = args.Length >= 2 && args[1] == "30" ? 0.29f : 0.59f;
					int modified = 0;
					for (int i = 0; i < Main.maxNPCs; i++)
					{
						NPC npc = Main.npc[i];
						if (npc == null || !npc.active || npc.life <= 0)
						{
							continue;
						}
						BossSpectacleGlobalNPC spectacle = npc.GetGlobalNPC<BossSpectacleGlobalNPC>();
						if (spectacle == null || spectacle.BossSlot <= 0 || spectacle.BossSlot > 16)
						{
							continue;
						}
						npc.life = Math.Max(1, (int)(npc.lifeMax * ratio));
						npc.netUpdate = true;
						if (Main.netMode == NetmodeID.Server)
						{
							NetMessage.SendData(MessageID.SyncNPC, -1, -1, null, i);
						}
						modified++;
					}
					caller.Reply(modified > 0
						? $"Pushed {modified} active Veilward boss(es) to {ratio * 100f:0}% life (60%/30% phase test; use /vtest bossphase 30 for the 30% finale)."
						: "No active Veilward boss found.", modified > 0 ? Color.LightGreen : Color.Orange);
					break;
				}

				case "eventwave":
				{
					int wave = 2;
					if (args.Length >= 2 && int.TryParse(args[1], out int parsedWave))
					{
						wave = parsedWave;
					}
					SilkstormSystem silk = ModContent.GetInstance<SilkstormSystem>();
					UnravelingTideSystem tide = ModContent.GetInstance<UnravelingTideSystem>();
					LoomquakeSystem loom = ModContent.GetInstance<LoomquakeSystem>();
					if (silk.Active)
					{
						silk.SetWaveForTesting(wave);
						caller.Reply($"Silkstorm wave set to {Math.Clamp(wave, 1, SilkstormSystem.WaveCount)}/{SilkstormSystem.WaveCount}.", Color.LightGreen);
					}
					else if (tide.Active)
					{
						tide.SetWaveForTesting(wave);
						caller.Reply($"Unraveling Tide wave set to {Math.Clamp(wave, 1, UnravelingTideSystem.WaveCount)}/{UnravelingTideSystem.WaveCount}.", Color.LightGreen);
					}
					else if (loom.Active)
					{
						loom.SetWaveForTesting(wave);
						caller.Reply($"Loomquake wave set to {Math.Clamp(wave, 1, LoomquakeSystem.WaveCount)}/{LoomquakeSystem.WaveCount}.", Color.LightGreen);
					}
					else
					{
						caller.Reply("No wave event is active. Start Silkstorm, Unraveling Tide or Loomquake first.", Color.Orange);
					}
					break;
				}

				case "resetevents":
				{
					if (Main.netMode == NetmodeID.MultiplayerClient)
					{
						caller.Reply("Run /vtest resetevents in singleplayer or on the server.", Color.Orange);
						break;
					}
					ModContent.GetInstance<MothfallSystem>().ResetForTesting();
					ModContent.GetInstance<SilkstormSystem>().ResetForTesting();
					ModContent.GetInstance<UnravelingTideSystem>().ResetForTesting();
					ModContent.GetInstance<LoomquakeSystem>().ResetForTesting();
					ModContent.GetInstance<WeftTrialSystem>().ResetForTesting();
					ModContent.GetInstance<EventProgressHudSystem>().ResetForTesting();
					ModContent.GetInstance<VeilwardWorld>().ResetEventProgressForTesting();
					ModContent.GetInstance<WorldShiftSystem>().ResetEventTrackingForTesting();
					caller.Reply("Event states, cooldowns, first-clear flags, marker coordinates and Weft Trials records reset. Existing marker tiles remain in the world.", Color.LightGreen);
					break;
				}

				case "craft":
					BuildCraftingStash(player, caller);
					break;

				case "site":
					if (args.Length < 2 || !int.TryParse(args[1], out int siteBoss))
					{
						TeleportToBossSite(player, caller, 0);
						break;
					}
					TeleportToBossSite(player, caller, siteBoss);
					break;

				case "armor":
					GiveItem(player, ModContent.ItemType<FrayedMask>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedCirclet>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedRobe>(), 1);
					GiveItem(player, ModContent.ItemType<FrayedLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerCowl>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerHood>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerRobe>(), 1);
					GiveItem(player, ModContent.ItemType<GossamerLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldHelm>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<HeraldGreaves>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantHelm>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<AscendantGreaves>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardenHelm>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardenBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<LoomwardenGreaves>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenVisor>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenCowl>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<MothqueenGreaves>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangMask>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangVisor>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<NeedlefangGreaves>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithMask>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithHood>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithBreastplate>(), 1);
					GiveItem(player, ModContent.ItemType<SpindleWraithGreaves>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaveHood>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaveRobe>(), 1);
					GiveItem(player, ModContent.ItemType<StarweaveLeggings>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelerHood>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelerRobe>(), 1);
					GiveItem(player, ModContent.ItemType<UnravelerLeggings>(), 1);
					caller.Reply("All 35 armor pieces granted.", Color.LightGreen);
					WarnIfInventoryFull(player, caller);
					break;

				case "cheat":
					TestCheatPlayer cheatPlayer = player.GetModPlayer<TestCheatPlayer>();
					cheatPlayer.TestCheats = !cheatPlayer.TestCheats;
					if (cheatPlayer.TestCheats)
					{
						player.statLife = player.statLifeMax2 + 5000;
						caller.Reply("Test cheats ON: 5x move speed, fast mining/placing, +5000 max life, ~0.5s respawn, no fall damage, bright glow, Night Owl, Spelunker, Mining buffs.", Color.LightGreen);
					}
					else
					{
						caller.Reply("Test cheats OFF.", Color.LightGreen);
					}
					break;

				case "hardmode":
					Main.hardMode = true;
					caller.Reply("Hardmode flag enabled for testing.", Color.LightGreen);
					break;

				case "moonlord":
					Main.hardMode = true;
					NPC.downedMoonlord = true;
					caller.Reply("Hardmode and Moon Lord defeat flagged for testing.", Color.LightGreen);
					break;

				case "allprogress":
					Main.hardMode = true;
					NPC.downedMoonlord = true;
					VeilwardWorld allWorld = ModContent.GetInstance<VeilwardWorld>();
					allWorld.MarkMothlightMatronDefeated();
					allWorld.MarkGossamerStalkerDefeated();
					allWorld.MarkNeedlefangDefeated();
					allWorld.MarkLoomwardenDefeated();
					allWorld.MarkUnravelingHandDefeated();
					allWorld.MarkSpindleWraithDefeated();
					allWorld.MarkSpoolwyrmDefeated();
					allWorld.MarkFrayedChoirDefeated();
					allWorld.MarkStitchworkColossusDefeated();
					allWorld.MarkUnravelingHeraldDefeated();
					allWorld.MarkLoomguardAscendantDefeated();
					allWorld.MarkMothqueenAscendantDefeated();
					allWorld.MarkSpindleOfStarsDefeated();
					allWorld.MarkFrayedOracleDefeated();
					allWorld.MarkEchoOfTheUnravelerDefeated();
					allWorld.MarkUnwovenKingDefeated();
					allWorld.MarkUnravelerDefeated();
					caller.Reply("All Veilward boss flags, Hardmode and Moon Lord defeat marked.", Color.LightGreen);
					break;

				case "status":
					VeilwardWorld statusWorld = ModContent.GetInstance<VeilwardWorld>();
					WeftTrialSystem trialSystem = ModContent.GetInstance<WeftTrialSystem>();
					string flags = string.Concat(
						statusWorld.DownedMothlightMatron ? "P1 " : "",
						statusWorld.DownedNeedlefang ? "P2 " : "",
						statusWorld.DownedLoomwarden ? "P3 " : "",
						statusWorld.DownedUnravelingHand ? "P4 " : "",
						statusWorld.DownedSpindleWraith ? "H1 " : "",
						statusWorld.DownedSpoolwyrm ? "H2 " : "",
						statusWorld.DownedFrayedChoir ? "H3 " : "",
						statusWorld.DownedStitchworkColossus ? "H4 " : "",
						statusWorld.DownedUnravelingHerald ? "H5 " : "",
						statusWorld.DownedLoomguardAscendant ? "PM1 " : "",
						statusWorld.DownedMothqueenAscendant ? "PM2 " : "",
						statusWorld.DownedSpindleOfStars ? "PM3 " : "",
						statusWorld.DownedFrayedOracle ? "PM4 " : "",
						statusWorld.DownedEchoOfTheUnraveler ? "PM5 " : "",
						statusWorld.DownedUnwovenKing ? "PM6 " : "",
						statusWorld.DownedUnraveler ? "PM7 " : "");
					caller.Reply($"Progress: {(flags.Length == 0 ? "(none)" : flags.Trim())}", Color.LightYellow);
					bool cheatOn = player.GetModPlayer<TestCheatPlayer>().TestCheats;
					caller.Reply($"World flags: hardMode={Main.hardMode} downedMoonlord={NPC.downedMoonlord} cheat={cheatOn}", Color.LightYellow);
					int trialTotal = trialSystem.Active && trialSystem.Tier >= 1 ? WeftTrialSystem.GetTierBosses(trialSystem.Tier).Length : 0;
					string trialStep = trialSystem.Active ? $"{trialSystem.Step + 1}/{Math.Max(1, trialTotal)}" : "0/0";
					caller.Reply($"Weft Trials: active={trialSystem.Active} tier={trialSystem.Tier} step={trialStep} highestCleared={trialSystem.HighestClearedTier}/5", Color.LightYellow);
					for (int tier = 1; tier <= WeftTrialSystem.TierCount; tier++)
					{
						int best = trialSystem.GetBestTicks(tier);
						caller.Reply($"  Tier {tier} best: {(best > 0 ? WeftTrialSystem.FormatTime(best) : "--:--")}", Color.LightYellow);
					}
					MothfallSystem statusMothfall = ModContent.GetInstance<MothfallSystem>();
					SilkstormSystem statusSilkstorm = ModContent.GetInstance<SilkstormSystem>();
					UnravelingTideSystem statusTide = ModContent.GetInstance<UnravelingTideSystem>();
					LoomquakeSystem statusLoomquake = ModContent.GetInstance<LoomquakeSystem>();
					string mothfallText = statusMothfall.Active ? $"True(timeLeft={FormatEventTime(statusMothfall.TimeLeft)}{(statusMothfall.Forced ? " forced" : "")})" : "False";
					string silkstormText = statusSilkstorm.Active ? $"True(wave={statusSilkstorm.Wave}/{SilkstormSystem.WaveCount} timeLeft={FormatEventTime(statusSilkstorm.WaveTimeLeft)})" : "False";
					string tideText = statusTide.Active ? $"True(wave={statusTide.Wave}/{UnravelingTideSystem.WaveCount} timeLeft={FormatEventTime(statusTide.WaveTimeLeft)})" : "False";
					string loomquakeText = statusLoomquake.Active ? $"True(wave={statusLoomquake.Wave}/{LoomquakeSystem.WaveCount} timeLeft={FormatEventTime(statusLoomquake.WaveTimeLeft)})" : "False";
					caller.Reply($"Events: Mothfall={mothfallText} Silkstorm={silkstormText} Tide={tideText} Loomquake={loomquakeText}", Color.LightYellow);
					break;

				case "progress":
					ModContent.GetInstance<VeilwardWorld>().MarkMothlightMatronDefeated();
					caller.Reply("Marked Mothlight Matron as defeated (Weaver unlocked).", Color.LightGreen);
					break;

				case "progress2":
					ModContent.GetInstance<VeilwardWorld>().MarkNeedlefangDefeated();
					caller.Reply("Marked The Needlefang as defeated (Mothkeeper unlocked).", Color.LightGreen);
					break;

				case "progress3":
					ModContent.GetInstance<VeilwardWorld>().MarkLoomwardenDefeated();
					caller.Reply("Marked Loomwarden as defeated.", Color.LightGreen);
					break;

				case "progress4":
					ModContent.GetInstance<VeilwardWorld>().MarkUnravelingHandDefeated();
					caller.Reply("Marked The Unraveling Hand as defeated.", Color.LightGreen);
					break;

				case "progress5":
					ModContent.GetInstance<VeilwardWorld>().MarkSpindleWraithDefeated();
					caller.Reply("Marked Spindle Wraith as defeated.", Color.LightGreen);
					break;

				case "progress6":
					ModContent.GetInstance<VeilwardWorld>().MarkSpoolwyrmDefeated();
					caller.Reply("Marked The Spoolwyrm as defeated.", Color.LightGreen);
					break;

				case "progress7":
					ModContent.GetInstance<VeilwardWorld>().MarkFrayedChoirDefeated();
					caller.Reply("Marked The Frayed Choir as defeated.", Color.LightGreen);
					break;

				case "progress8":
					ModContent.GetInstance<VeilwardWorld>().MarkStitchworkColossusDefeated();
					caller.Reply("Marked Stitchwork Colossus as defeated.", Color.LightGreen);
					break;

				case "progress9":
					ModContent.GetInstance<VeilwardWorld>().MarkUnravelingHeraldDefeated();
					caller.Reply("Marked The Unraveling Herald as defeated.", Color.LightGreen);
					break;

				case "progress10":
					ModContent.GetInstance<VeilwardWorld>().MarkLoomguardAscendantDefeated();
					caller.Reply("Marked Loomguard Ascendant as defeated.", Color.LightGreen);
					break;

				case "progress11":
					ModContent.GetInstance<VeilwardWorld>().MarkMothqueenAscendantDefeated();
					caller.Reply("Marked Mothqueen Ascendant as defeated.", Color.LightGreen);
					break;

				case "progress12":
					ModContent.GetInstance<VeilwardWorld>().MarkSpindleOfStarsDefeated();
					caller.Reply("Marked The Spindle of Stars as defeated.", Color.LightGreen);
					break;

				case "progress13":
					ModContent.GetInstance<VeilwardWorld>().MarkFrayedOracleDefeated();
					caller.Reply("Marked The Frayed Oracle as defeated.", Color.LightGreen);
					break;

				case "progress14":
					ModContent.GetInstance<VeilwardWorld>().MarkEchoOfTheUnravelerDefeated();
					caller.Reply("Marked Echo of the Unraveler as defeated.", Color.LightGreen);
					break;

				case "progress15":
					ModContent.GetInstance<VeilwardWorld>().MarkUnwovenKingDefeated();
					caller.Reply("Marked The Unwoven King as defeated.", Color.LightGreen);
					break;

				case "progress16":
					ModContent.GetInstance<VeilwardWorld>().MarkUnravelerDefeated();
					caller.Reply("Marked The Unraveler as defeated.", Color.LightGreen);
					break;

				case "reach":
					TryTeleportToGossamerReach(player, caller);
					break;

				case "sanctum":
					TryTeleportToLoomSanctum(player, caller);
					break;

				case "depths":
					TryTeleportToUnwovenDepths(player, caller);
					break;

				case "tapestry":
					TryTeleportToTapestry(player, caller);
					break;

				case "worldcheck":
					ReportWorldGeneration(caller);
					break;

				case "spawn":
					TeleportToGround(player, Main.spawnTileX, Main.spawnTileY);
					caller.Reply($"Teleported back to world spawn at ({Main.spawnTileX}, {Main.spawnTileY}).", Color.LightGreen);
					break;

				case "house":
					BuildNpcMansion(player, caller);
					break;

				case "fixarena":
					FixTapestryArena(caller);
					break;

				case "help":
				default:
					caller.Reply(Usage, Color.Yellow);
					break;
			}
		}

		private static string PatternDisplayName(int pattern)
		{
			return pattern switch
			{
				0 => Language.GetTextValue("Mods.Veilward.BossPatterns.Spiral"),
				1 => Language.GetTextValue("Mods.Veilward.BossPatterns.Fan"),
				2 => Language.GetTextValue("Mods.Veilward.BossPatterns.Snake"),
				_ => Language.GetTextValue("Mods.Veilward.BossPatterns.Mines")
			};
		}

		private static void BuildCraftingStash(Player player, CommandCaller caller)
		{
			int centerX = Math.Clamp((int)(player.Center.X / 16f), 30, Main.maxTilesX - 31);
			int floorY = Math.Clamp((int)((player.Bottom.Y + 4f) / 16f), 60, Main.maxTilesY - 30);

			// Small clearing + flat wooden platform so chests always have valid support.
			const int width = 11;
			int left = centerX - 2;
			ClearRect(left, floorY - 5, width, 5);
			for (int x = left; x < left + width; x++)
			{
				SetBlock(x, floorY, TileID.WoodBlock);
			}

			(int type, int stack)[] chestOneItems =
			{
				(ModContent.ItemType<GossamerSilk>(), 999),
				(ModContent.ItemType<MothAmber>(), 999),
				(ModContent.ItemType<Veilbloom>(), 999),
				(ModContent.ItemType<MothlightDust>(), 999),
				(ModContent.ItemType<NeedleFang>(), 999),
				(ModContent.ItemType<WardensWeft>(), 999),
				(ModContent.ItemType<UnraveledKnot>(), 999),
				(ModContent.ItemType<StalkersThread>(), 999),
				(ModContent.ItemType<MimicSpool>(), 999),
				(ModContent.ItemType<Spoolstone>(), 999),
				(ModContent.ItemType<FrayedCrystal>(), 999),
				(ModContent.ItemType<FrayedSilk>(), 999),
				(ModContent.ItemType<GossamerCloth>(), 999),
				(ModContent.ItemType<SpoolsteelBar>(), 999),
				(ModContent.ItemType<PrismThread>(), 999),
				(ModContent.ItemType<LoomCore>(), 999),
				(ModContent.ItemType<ArchivistLens>(), 999),
				(ModContent.ItemType<TapestryStoneItem>(), 999),
				(ModContent.ItemType<MothfallWing>(), 999),
				(ModContent.ItemType<SilkstormSpool>(), 999),
				(ItemID.Cobweb, 999),
				(ItemID.Bone, 999),
				(ItemID.BottledWater, 999)
			};

			(int type, int stack)[] chestTwoItems =
			{
				(ModContent.ItemType<SpindleWraithCore>(), 999),
				(ModContent.ItemType<SpoolwyrmScale>(), 999),
				(ModContent.ItemType<ChoirShard>(), 999),
				(ModContent.ItemType<ColossusStitch>(), 999),
				(ModContent.ItemType<HeraldsFray>(), 999),
				(ModContent.ItemType<TideboundWeft>(), 999),
				(ModContent.ItemType<StitchboundPlate>(), 999),
				(ModContent.ItemType<FrayedEchoCore>(), 999),
				(ModContent.ItemType<QuakeThread>(), 999),
				(ModContent.ItemType<TrialThread>(), 999),
				(ModContent.ItemType<AscendantLoomcore>(), 999),
				(ModContent.ItemType<MothqueenScale>(), 999),
				(ModContent.ItemType<StarSpindleCore>(), 999),
				(ModContent.ItemType<OraclesEye>(), 999),
				(ModContent.ItemType<EchoingFray>(), 999),
				(ModContent.ItemType<UnwovenCrownShard>(), 999),
				(ModContent.ItemType<TheFinalFray>(), 999),
				(ModContent.ItemType<StarWeft>(), 999),
				(ModContent.ItemType<TapestryThread>(), 999),
				(ModContent.ItemType<StarwovenCloth>(), 999)
			};

			bool firstChestPlaced = PlaceCraftChest(centerX + 1, floorY, chestOneItems);
			bool secondChestPlaced = PlaceCraftChest(centerX + 4, floorY, chestTwoItems);

			if (firstChestPlaced && secondChestPlaced)
			{
				caller.Reply($"Placed 2 crafting chests with all {chestOneItems.Length + chestTwoItems.Length} recipe ingredients next to you (999 stacks; Bottled Water uses its max stack).", Color.LightGreen);
			}
			else
			{
				caller.Reply("Could not place both crafting chests here; materials for the missing chest(s) were granted directly instead.", Color.Orange);
				if (!firstChestPlaced)
				{
					foreach ((int type, int stack) entry in chestOneItems)
					{
						GiveItem(player, entry.type, entry.stack);
					}
				}
				if (!secondChestPlaced)
				{
					foreach ((int type, int stack) entry in chestTwoItems)
					{
						GiveItem(player, entry.type, entry.stack);
					}
				}
			}

			int[] stationItems =
			{
				ItemID.WorkBench,
				ItemID.IronAnvil,
				ItemID.MythrilAnvil,
				ItemID.Furnace,
				ItemID.Loom,
				ItemID.TinkerersWorkshop,
				ItemID.AlchemyTable,
				ItemID.LunarCraftingStation
			};
			foreach (int stationType in stationItems)
			{
				GiveItem(player, stationType, 1);
			}
			caller.Reply("Crafting stations granted: Work Bench, Iron Anvil, Mythril Anvil, Furnace, Loom, Tinkerer's Workshop, Alchemy Table, Ancient Manipulator (place them near the chests to craft).", Color.LightGreen);
			WarnIfInventoryFull(player, caller);
		}

		private static bool PlaceCraftChest(int x, int floorY, (int type, int stack)[] items)
		{
			int chestIndex = WorldGen.PlaceChest(x, floorY - 1, TileID.Containers, false, 1);
			if (chestIndex < 0 || chestIndex >= Main.maxChests || Main.chest[chestIndex] == null)
			{
				return false;
			}

			Chest chest = Main.chest[chestIndex];
			for (int i = 0; i < items.Length && i < chest.item.Length; i++)
			{
				chest.item[i].SetDefaults(items[i].type);
				chest.item[i].stack = Math.Min(items[i].stack, chest.item[i].maxStack);
			}
			return true;
		}

		private static void TeleportToBossSite(Player player, CommandCaller caller, int bossNumber)
		{
			if (bossNumber < 1 || bossNumber > 16)
			{
				caller.Reply("Usage: /vtest site <1-16> (same numbering as /vtest boss / bossN; /vtest site5 also works).", Color.Yellow);
				caller.Reply("1/4 Gossamer Reach | 2/5 Unwoven Depths (cavern) | 3/9 Loom Sanctum altar | 6-8 Unwoven Depths | 10-16 Tapestry Great Loom Core", Color.Yellow);
				return;
			}

			switch (bossNumber)
			{
				case 1:
				case 4:
					caller.Reply($"Boss {bossNumber} test site: Gossamer Reach.", Color.LightYellow);
					TryTeleportToGossamerReach(player, caller);
					break;

				case 2:
				case 5:
					caller.Reply($"Boss {bossNumber} test site: Unwoven Depths (underground/cavern layer).", Color.LightYellow);
					TryTeleportToUnwovenDepths(player, caller);
					break;

				case 3:
				case 9:
					caller.Reply($"Boss {bossNumber} test site: Loom Sanctum altar.", Color.LightYellow);
					TryTeleportToLoomSanctum(player, caller);
					break;

				case 6:
				case 7:
				case 8:
					caller.Reply($"Boss {bossNumber} test site: Unwoven Depths.", Color.LightYellow);
					TryTeleportToUnwovenDepths(player, caller);
					break;

				default:
					caller.Reply($"Boss {bossNumber} test site: The Tapestry Great Loom Core.", Color.LightYellow);
					if (!NPC.downedMoonlord)
					{
						caller.Reply("Tip: /vtest allprogress marks all boss flags/prerequisites for summon testing.", Color.Yellow);
					}
					TryTeleportToTapestry(player, caller);
					break;
			}
		}

		private static void TryTeleportToGossamerReach(Player player, CommandCaller caller)
		{
			int grassType = ModContent.TileType<GossamerGrass>();
			int minY = Math.Max(4, 60);
			int maxY = Math.Min(Main.maxTilesY - 100, (int)(Main.maxTilesY * 0.45));
			int fallbackX = -1;
			int fallbackY = -1;

			// Full-world scan: GossamerGrass is a single-tile-thick surface layer, so step through every y.
			for (int x = 100; x < Main.maxTilesX - 100; x += 2)
			{
				for (int y = minY; y < maxY; y++)
				{
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile || tile.TileType != grassType)
					{
						continue;
					}
					if (fallbackX < 0)
					{
						fallbackX = x;
						fallbackY = y;
					}
					if (!Main.tile[x, y - 1].HasTile && !Main.tile[x, y - 2].HasTile && !Main.tile[x, y - 3].HasTile)
					{
						TeleportToGround(player, x, y);
						caller.Reply($"Teleported to Gossamer Reach at ({x}, {y}).", Color.LightGreen);
						return;
					}
				}
			}

			if (fallbackX >= 0)
			{
				TeleportToGround(player, fallbackX, fallbackY);
				caller.Reply($"Teleported to Gossamer Reach at ({fallbackX}, {fallbackY}).", Color.LightGreen);
				return;
			}

			caller.Reply("No Gossamer Reach found in this world. Use a NEW world generated with Veilward enabled (or check /vtest worldcheck).", Color.OrangeRed);
		}

		private static void TryTeleportToLoomSanctum(Player player, CommandCaller caller)
		{
			int minY = Math.Max(80, (int)(Main.maxTilesY * 0.25));
			int maxY = Math.Min(Main.maxTilesY - 80, (int)(Main.maxTilesY * 0.70));
			int altarType = ModContent.TileType<LoomAltar>();

			// Scan every tile: the altar is only 2x2 and step-4 scans could miss it.
			for (int x = 100; x < Main.maxTilesX - 100; x++)
			{
				for (int y = minY; y < maxY; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == altarType)
					{
						// First altar tile found is the top row; support floor is 2 tiles below it.
						TeleportToGround(player, x, y + 2);
						caller.Reply($"Teleported to Loom Sanctum altar at ({x}, {y}).", Color.LightGreen);
						return;
					}
				}
			}

			caller.Reply("No Loom Sanctum found in this world. Use a NEW world generated with Veilward enabled (or check /vtest worldcheck).", Color.OrangeRed);
		}

		private static void TryTeleportToUnwovenDepths(Player player, CommandCaller caller)
		{
			int minY = Math.Max(100, (int)(Main.maxTilesY * 0.30));
			int maxY = Math.Min(Main.maxTilesY - 100, (int)(Main.maxTilesY * 0.85));
			int stoneType = ModContent.TileType<UnwovenStone>();
			int fallbackX = -1;
			int fallbackY = -1;

			// Search the whole world: Unwoven Depths patches can be far from spawn.
			for (int x = 100; x < Main.maxTilesX - 100; x += 2)
			{
				for (int y = minY; y < maxY; y += 2)
				{
					Tile tile = Main.tile[x, y];
					if (!tile.HasTile || tile.TileType != stoneType)
					{
						continue;
					}
					if (fallbackX < 0)
					{
						fallbackX = x;
						fallbackY = y;
					}
					if (!Main.tile[x, y - 1].HasTile && !Main.tile[x, y - 2].HasTile && !Main.tile[x, y - 3].HasTile)
					{
						TeleportToGround(player, x, y);
						caller.Reply($"Teleported to Unwoven Depths at ({x}, {y}).", Color.LightGreen);
						return;
					}
				}
			}

			if (fallbackX >= 0)
			{
				TeleportToGround(player, fallbackX, fallbackY);
				caller.Reply($"Teleported to Unwoven Depths at ({fallbackX}, {fallbackY}).", Color.LightGreen);
				return;
			}

			caller.Reply("No Unwoven Depths found in this world. Use a NEW world generated with Veilward enabled (or check /vtest worldcheck).", Color.OrangeRed);
		}

		private static void TryTeleportToTapestry(Player player, CommandCaller caller)
		{
			if (GreatLoomCore.TryFind(out int tileX, out int tileY))
			{
				// First core tile found is the top row; arena floor is 2 tiles below it.
				TeleportToGround(player, tileX, tileY + 2);
				caller.Reply($"Teleported to The Tapestry Great Loom Core at ({tileX}, {tileY}).", Color.LightGreen);
				return;
			}

			if (LoomAltar.TryFindTapestrySurface(out tileX, out tileY))
			{
				TeleportToGround(player, tileX, tileY);
				caller.Reply($"Teleported to The Tapestry island at ({tileX}, {tileY}).", Color.LightGreen);
				return;
			}

			caller.Reply("No Tapestry island found in this world. Use a NEW world generated with Veilward enabled (or check /vtest worldcheck).", Color.OrangeRed);
		}

		private static void TeleportToGround(Player player, int tileX, int groundTileY)
		{
			float x = tileX * 16f + 8f - player.width / 2f;
			float y = groundTileY * 16f - player.height;
			player.Teleport(new Vector2(x, y), TeleportationStyleID.TeleportationPotion);
			player.velocity = Vector2.Zero;
		}

		private static void SetBlock(int x, int y, int type)
		{
			if (WorldGen.InWorld(x, y))
			{
				WorldGen.PlaceTile(x, y, type, mute: true, forced: true);
			}
		}

		private static void SetHouseWall(int x, int y, int wallType)
		{
			if (WorldGen.InWorld(x, y))
			{
				WorldGen.PlaceWall(x, y, wallType, mute: true);
			}
		}

		private static void ClearRect(int x, int y, int width, int height)
		{
			for (int cx = x; cx < x + width; cx++)
			{
				for (int cy = y; cy < y + height; cy++)
				{
					if (!WorldGen.InWorld(cx, cy))
					{
						continue;
					}
					Tile tile = Main.tile[cx, cy];
					tile.HasTile = false;
					tile.LiquidAmount = 0;
					tile.WallType = WallID.None;
				}
			}
		}

		private static bool HasTileInRect(int x, int y, int width, int height, int tileType)
		{
			for (int cx = x; cx < x + width; cx++)
			{
				for (int cy = y; cy < y + height; cy++)
				{
					if (!WorldGen.InWorld(cx, cy))
					{
						return false;
					}
					Tile tile = Main.tile[cx, cy];
					if (!tile.HasTile || tile.TileType != tileType)
					{
						return false;
					}
				}
			}
			return true;
		}

		private static void BuildNpcMansion(Player player, CommandCaller caller)
		{
			const int roomsPerFloor = 8;
			const int floors = 8; // 64 rooms, enough for vanilla + Veilward + most other modded town NPCs
			const int roomW = 8;
			const int roomH = 8;
			const int cellW = roomW + 1;
			const int cellH = roomH + 1;
			int totalWidth = roomsPerFloor * cellW + 1;
			int totalHeight = floors * cellH + 1;

			int spawnX = Main.spawnTileX;
			int surfaceY = Main.spawnTileY;
			for (int y = 80; y < Main.maxTilesY - 220; y++)
			{
				if (!WorldGen.InWorld(spawnX, y))
				{
					continue;
				}
				Tile tile = Main.tile[spawnX, y];
				if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
				{
					surfaceY = y;
					break;
				}
			}

			int baseY = surfaceY - 12;
			int top = baseY - (totalHeight - 1);
			if (top < 40)
			{
				baseY += 40 - top;
				top = 40;
			}
			int left = Math.Clamp(spawnX - totalWidth / 2, 20, Main.maxTilesX - 20 - totalWidth);

			ClearRect(left - 2, top - 2, totalWidth + 4, totalHeight + 4);

			int woodType = TileID.WoodBlock;
			int wallType = WallID.Wood;

			// Floors and ceilings.
			for (int f = 0; f <= floors; f++)
			{
				int floorY = baseY - f * cellH;
				for (int x = left; x < left + totalWidth; x++)
				{
					SetBlock(x, floorY, woodType);
				}
			}

			// Vertical walls (including outer walls).
			for (int f = 0; f < floors; f++)
			{
				int floorY = baseY - f * cellH;
				for (int i = 0; i <= roomsPerFloor; i++)
				{
					int wallX = left + i * cellW;
					for (int y = floorY - roomH; y <= floorY; y++)
					{
						SetBlock(wallX, y, woodType);
					}
				}
			}

			// Furnish every room: background wall, closed door, table, chair, torch.
			for (int f = 0; f < floors; f++)
			{
				int floorY = baseY - f * cellH;
				for (int i = 0; i < roomsPerFloor; i++)
				{
					int wallX = left + i * cellW;
					for (int x = wallX + 1; x <= wallX + roomW; x++)
					{
						for (int y = floorY - roomH; y <= floorY - 1; y++)
						{
							SetHouseWall(x, y, wallType);
						}
					}

					// Closed door in the left wall of each room (room 0 uses the outer entrance).
					for (int y = floorY - 3; y <= floorY - 1; y++)
					{
						if (WorldGen.InWorld(wallX, y))
						{
							Tile doorTile = Main.tile[wallX, y];
							doorTile.HasTile = false;
						}
					}
					WorldGen.PlaceDoor(wallX, floorY - 2, TileID.ClosedDoor, 0);

					// Table (3x2) centered in the room.
					WorldGen.Place3x2(wallX + 4, floorY - 1, (ushort)TileID.Tables, 0);
					// Chair (1x2).
					WorldGen.Place1x2(wallX + 2, floorY - 1, (ushort)TileID.Chairs, 0);
					// Torch (counts as light source).
					WorldGen.PlaceTile(wallX + 7, floorY - 1, TileID.Torches, mute: true, forced: true, style: 0);
				}
			}

			// Teleport the player into the first room so they can inspect/use the mansion immediately.
			TeleportToGround(player, left + 6, baseY);
			caller.Reply($"Built NPC mansion: {roomsPerFloor * floors} valid rooms ({roomsPerFloor}x{floors}), footprint ({left}, {top})..({left + totalWidth - 1}, {baseY}).", Color.LightGreen);
		}

		private static void FixTapestryArena(CommandCaller caller)
		{
			int stoneType = ModContent.TileType<TapestryStone>();
			int oreType = ModContent.TileType<StarWeftOre>();
			int coreType = ModContent.TileType<GreatLoomCore>();
			int pillarType = ModContent.TileType<GreatLoomPillar>();
			int scanMaxY = Math.Min(Main.maxTilesY - 10, 360);

			int minX = int.MaxValue;
			int maxX = -1;
			for (int x = 100; x < Main.maxTilesX - 100; x++)
			{
				for (int y = 40; y < scanMaxY; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && (tile.TileType == stoneType || tile.TileType == oreType))
					{
						if (x < minX) minX = x;
						if (x > maxX) maxX = x;
						break;
					}
				}
			}
			if (maxX < 0)
			{
				caller.Reply("No Tapestry island found in this world; cannot restore arena.", Color.OrangeRed);
				return;
			}

			int centerX = (minX + maxX) / 2;
			int arenaY = -1;
			for (int offset = 10; offset >= -12 && arenaY < 0; offset--)
			{
				if (Math.Abs(offset) <= 2)
				{
					continue;
				}
				int x = centerX + offset;
				if (!WorldGen.InWorld(x, 40))
				{
					continue;
				}
				for (int y = 40; y < scanMaxY; y++)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && (tile.TileType == stoneType || tile.TileType == oreType))
					{
						arenaY = y;
						break;
					}
				}
			}
			if (arenaY < 0)
			{
				caller.Reply("Could not locate the Tapestry arena floor.", Color.OrangeRed);
				return;
			}

			bool restoredCore = false;
			bool restoredLeft = false;
			bool restoredRight = false;

			if (!HasTileInRect(centerX - 1, arenaY - 2, 2, 2, coreType))
			{
				RestoreArenaFloor(centerX - 1, arenaY, 2, stoneType);
				ClearRect(centerX - 1, arenaY - 2, 2, 2);
				WorldGen.PlaceObject(centerX - 1, arenaY - 1, coreType, mute: true);
				restoredCore = true;
			}
			if (!HasTileInRect(centerX - 25, arenaY - 2, 2, 2, pillarType))
			{
				RestoreArenaFloor(centerX - 25, arenaY, 2, stoneType);
				ClearRect(centerX - 25, arenaY - 2, 2, 2);
				WorldGen.PlaceObject(centerX - 25, arenaY - 1, pillarType, mute: true);
				restoredLeft = true;
			}
			if (!HasTileInRect(centerX + 23, arenaY - 2, 2, 2, pillarType))
			{
				RestoreArenaFloor(centerX + 23, arenaY, 2, stoneType);
				ClearRect(centerX + 23, arenaY - 2, 2, 2);
				WorldGen.PlaceObject(centerX + 23, arenaY - 1, pillarType, mute: true);
				restoredRight = true;
			}

			if (!restoredCore && !restoredLeft && !restoredRight)
			{
				caller.Reply($"Tapestry arena already intact at ({centerX}, {arenaY}).", Color.LightGreen);
			}
			else
			{
				caller.Reply($"Restored Tapestry arena at ({centerX}, {arenaY}): core={restoredCore}, leftPillar={restoredLeft}, rightPillar={restoredRight}.", Color.LightGreen);
			}
		}

		private static void RestoreArenaFloor(int startX, int floorY, int width, int stoneType)
		{
			for (int x = startX; x < startX + width; x++)
			{
				for (int y = floorY; y <= floorY + 1; y++)
				{
					if (WorldGen.InWorld(x, y))
					{
						SetBlock(x, y, stoneType);
					}
				}
			}
		}

		private static void ReportWorldGeneration(CommandCaller caller)
		{
			int grass = CountTileInRange(ModContent.TileType<GossamerGrass>(), 2, 2, 60, (int)(Main.maxTilesY * 0.45));
			int trees = CountTileInRange(ModContent.TileType<MothwoodTree>(), 1, 2, 60, (int)(Main.maxTilesY * 0.45));
			int brick = CountTileInRange(ModContent.TileType<LoomSanctumBrick>(), 2, 2, (int)(Main.maxTilesY * 0.25), (int)(Main.maxTilesY * 0.70));
			int altar = CountTileInRange(ModContent.TileType<LoomAltar>(), 2, 2, (int)(Main.maxTilesY * 0.25), (int)(Main.maxTilesY * 0.70));
			int unwoven = CountTileInRange(ModContent.TileType<UnwovenStone>(), 2, 2, (int)(Main.maxTilesY * 0.30), (int)(Main.maxTilesY * 0.85));
			int spoolOre = CountTileInRange(ModContent.TileType<SpoolstoneOre>(), 2, 2, (int)(Main.maxTilesY * 0.30), (int)(Main.maxTilesY * 0.85));
			int crystalOre = CountTileInRange(ModContent.TileType<FrayedCrystalOre>(), 2, 2, (int)(Main.maxTilesY * 0.30), (int)(Main.maxTilesY * 0.85));
			int tapestry = CountTileInRange(ModContent.TileType<TapestryStone>(), 2, 2, 40, Math.Min(600, Main.maxTilesY - 10));
			int starWeft = CountTileInRange(ModContent.TileType<StarWeftOre>(), 2, 2, 40, Math.Min(600, Main.maxTilesY - 10));
			int core = CountTileInRange(ModContent.TileType<GreatLoomCore>(), 2, 2, 40, Math.Min(600, Main.maxTilesY - 10));
			int pillar = CountTileInRange(ModContent.TileType<GreatLoomPillar>(), 2, 2, 40, Math.Min(600, Main.maxTilesY - 10));
			int bloom = CountTileInRange(ModContent.TileType<TapestryBloom>(), 1, 1, 40, Math.Min(600, Main.maxTilesY - 10));

			caller.Reply($"Gossamer Reach: GossamerGrass={grass} MothwoodTree={trees}", Color.LightYellow);
			caller.Reply($"Loom Sanctum: LoomSanctumBrick={brick} LoomAltar={altar}", Color.LightYellow);
			caller.Reply($"Unwoven Depths: UnwovenStone={unwoven} SpoolstoneOre={spoolOre} FrayedCrystalOre={crystalOre}", Color.LightYellow);
			caller.Reply($"The Tapestry: TapestryStone={tapestry} StarWeftOre={starWeft} GreatLoomCore={core} GreatLoomPillar={pillar} TapestryBloom={bloom}", Color.LightYellow);

			bool allOk = grass > 0 && trees > 0 && brick > 0 && altar > 0 && unwoven > 0 && spoolOre > 0 && crystalOre > 0 &&
				tapestry > 0 && starWeft > 0 && core > 0 && pillar > 0 && bloom > 0;
			caller.Reply(allOk ? "Worldgen check: all Veilward areas are present." : "Worldgen check: at least one area or key feature is missing. This world may be old or generation was disabled.", allOk ? Color.LightGreen : Color.OrangeRed);
		}

		private static int CountTileInRange(int tileType, int xStep, int yStep, int minY, int maxY)
		{
			int count = 0;
			minY = Math.Max(1, minY);
			maxY = Math.Min(Main.maxTilesY - 1, maxY);
			for (int x = 100; x < Main.maxTilesX - 100; x += xStep)
			{
				for (int y = minY; y < maxY; y += yStep)
				{
					Tile tile = Main.tile[x, y];
					if (tile.HasTile && tile.TileType == tileType)
					{
						count++;
					}
				}
			}
			return count;
		}

		private static void GiveItem(Player player, int type, int stack)
		{
			player.QuickSpawnItem(player.GetSource_FromThis(), type, stack);
		}

		private static string FormatEventTime(int ticks)
		{
			int totalSeconds = Math.Max(0, (int)Math.Ceiling(ticks / 60f));
			return $"{totalSeconds / 60}:{totalSeconds % 60:00}";
		}

		private static void WarnIfInventoryFull(Player player, CommandCaller caller)
		{
			for (int i = 0; i < 50; i++)
			{
				Item item = player.inventory[i];
				if (item == null || item.IsAir)
				{
					return;
				}
				if (item.maxStack > 1 && item.stack < item.maxStack)
				{
					return;
				}
			}
			caller.Reply("Main inventory (50 slots) appears full: excess items were dropped at your feet and cannot be picked up until you free a slot (or drop/trash test junk).", Color.Orange);
		}
	}
}
