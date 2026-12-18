using System;
using System.Runtime.CompilerServices;

namespace App
{
	public class ChapterData : StructData<ChapterData>
	{
		[Flags]
		public enum Flags
		{
			Sally = 1,
			CanBack = 2,
			Sight = 4,
			Kizuna = 8,
			Hub = 0x10,
			Gmap = 0x20,
			Continue = 0x40,
			Serious = 0x80,
			Casual = 0x100,
			Challenge = 0x200,
			Relay = 0x400,
			Versus = 0x800,
			TestMap = 0x1000,
			Opposition = 0x2000,
			HighRankItem = 0x4000,
			CanSlope = 0x8000,
			SideStory = 0x40000000,
			Scenario = int.MinValue
		}

		public string Cid { get; private set; }
		public string Name { get; private set; }
		public float Alpha { get; private set; }
		public string Mess { get; private set; }
		public string Event { get; private set; }
		public string Field { get; private set; }
		public string ScriptBmap { get; private set; }
		public string ScriptEncount { get; private set; }
		public string ScriptKizuna { get; private set; }
		public string ChapterTitle { get; private set; }
		public string Terrain { get; private set; }
		public string Dispos { get; private set; }
		public string NextChapter { get; private set; }
		public string GmapSpot { get; private set; }
		public GmapSpot.State GmapSpotState { get; private set; }
		public string GmapSpotOpenCondition { get; private set; }
		public GmapSpot.EncountType GmapSpotEncount { get; private set; }
		public string[] EncountJobs { get; private set; }
		public string Reward { get; private set; }
		public byte HoldLevel { get; private set; }
		public byte Progress { get; private set; }
		public Flags Flag { get; private set; }
		public string SoundFieldSituation { get; private set; }
		public string PlayerPhaseBgm { get; private set; }
		public string EnemyPhaseBgm { get; private set; }
		public string AllyPhaseBgm { get; private set; }
		public string PlayerEncountBgm { get; private set; }
		public string EnemyEncountBgm { get; private set; }
		public string SortieBgm { get; private set; }
		public string KizunaBgm { get; private set; }
		public string Help { get; private set; }
		public byte RecommendedLevel { get; private set; }
		public string Nation { get; private set; }
		public string NationName { get; private set; }
		public byte NetKillBonusIndex { get; private set; }
		public byte NetRankingIndex { get; private set; }
		public string Hub { get; private set; }

		private string m_PrefixlessCid;
		private string m_ClearedFlagName;
		private string m_GmapSpotFlagName;
		private string m_PlaceName;
		public static void Load()
		{
			StructData<ChapterData>.Load("Chapter", "チャプター");
		}

		public ChapterData()
		{
			;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsFlag(Flags flags)
		{
			return (Flag & flags) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public string GetClearedFlagName()
		{
			return m_ClearedFlagName;
		}

		private string ReplaceLabel(string name)
		{
			if (!string.IsNullOrEmpty(name) && name.IndexOf("*") >= 0)
			{
				return name.Replace("*", Cid.Replace("CID_", ""));
			}

			return name;
		}

		public override void OnBuild()
		{
			Name = ReplaceLabel(Name);
			Mess = ReplaceLabel(Mess);
			Event = ReplaceLabel(Event);
			Field = ReplaceLabel(Field);
			ScriptBmap = ReplaceLabel(ScriptBmap);
			ScriptEncount = ReplaceLabel(ScriptEncount);
			ScriptKizuna = ReplaceLabel(ScriptKizuna);
			Terrain = ReplaceLabel(Terrain);
			Dispos = ReplaceLabel(Dispos);
			m_PlaceName = Name + "_PLACE";
			m_PrefixlessCid = Cid.Substring(4);
			m_ClearedFlagName = "G_Cleared_" + m_PrefixlessCid;
			if (string.IsNullOrEmpty(GmapSpot))
			{
				m_GmapSpotFlagName = null;
			}
			else
			{
				m_GmapSpotFlagName = "G_GmapSpot_" + GmapSpot;
			}

			if (Cid.StartsWith("CID_M"))
			{
				Flag |= Flags.Scenario;
			}

			if (Cid.StartsWith("CID_S"))
			{
				Flag |= Flags.SideStory;
			}
		}
	}
}
