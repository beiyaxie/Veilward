using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Veilward.Configs
{
	public class VeilwardServerConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		[DefaultValue(true)]
		public bool GenerateGossamerReach { get; set; }

		[DefaultValue(2)]
		public int GossamerReachPatchCount { get; set; }

		[DefaultValue(true)]
		public bool EnableMothfall { get; set; }

		[DefaultValue(0.12f)]
		public float MothfallChance { get; set; }

		[DefaultValue(true)]
		public bool GenerateLoomSanctum { get; set; }

		[DefaultValue(true)]
		public bool EnableSilkstorm { get; set; }

		[DefaultValue(true)]
		public bool GenerateUnwovenDepths { get; set; }

		[DefaultValue(2)]
		public int UnwovenDepthsPatchCount { get; set; }

		[DefaultValue(true)]
		public bool EnableUnravelingTide { get; set; }

		[DefaultValue(true)]
		public bool GenerateTapestry { get; set; }

		[DefaultValue(true)]
		public bool EnableLoomquake { get; set; }

		[DefaultValue(true)]
		public bool EnableWeftTrials { get; set; }

		[DefaultValue(true)]
		public bool EnableWorldStateChanges { get; set; }

		[DefaultValue(true)]
		public bool EnableEventAftermath { get; set; }
	}
}
