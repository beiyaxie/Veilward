using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Veilward.Content.Items.Materials;

namespace Veilward.Content.NPCs.Enemies
{
	public class SilkstormNeedlewing : ModNPC
	{
		public override void SetStaticDefaults()
		{
			Main.npcFrameCount[Type] = 1;
		}

		public override void SetDefaults()
		{
			NPC.width = 22;
			NPC.height = 22;
			NPC.aiStyle = -1;
			NPC.damage = 12;
			NPC.defense = 2;
			NPC.lifeMax = 55;
			NPC.knockBackResist = 0.5f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(copper: 80);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo)
		{
			return 0f;
		}

		public override void AI()
		{
			NPC.TargetClosest(true);
			Player target = Main.player[NPC.target];
			if (target == null || !target.active || target.dead)
			{
				NPC.velocity *= 0.96f;
				return;
			}

			Vector2 desiredVelocity = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 5.6f;
			desiredVelocity.Y += (float)System.Math.Sin((Main.GlobalTimeWrappedHourly + NPC.whoAmI) * 6f) * 1.3f;
			NPC.velocity = Vector2.Lerp(NPC.velocity, desiredVelocity, 0.06f);
			NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GossamerSilk>(), 1, 1, 2));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<MothAmber>(), 2, 1, 1));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SilkstormSpool>(), 4, 1, 1));
		}
	}
}
