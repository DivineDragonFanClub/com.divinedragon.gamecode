using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public class RingData : StructData<RingData>
	{
		public enum Kinds
		{
			Common,
			Emblem,
			Color,
			Num
		}

		public enum Ranks
		{
			C,
			B,
			A,
			S,
			Max
		}

		public string Rnid { get; private set; }
		public string Name { get; private set; }
		public string Help { get; private set; }
		public string Gid { get; private set; }
		public string RingModel { get; private set; }
		public Kinds Kind { get; private set; }
		public Ranks Rank { get; private set; }
		public string Icon { get; private set; }
		public CapabilitySbyte Enhance { get; private set; }
		public string[] EquipSids { get; private set; }
		public SkillArray EquipSkills { get; private set; }
		public bool IsSingleRank { get; private set; }
		public byte JewelColorR { get; private set; }
		public byte JewelColorG { get; private set; }
		public byte JewelColorB { get; private set; }
		public byte RimColorR { get; private set; }
		public byte RimColorG { get; private set; }
		public byte RimColorB { get; private set; }

		private string m_Group;
		private string m_FlagName;
		private Color m_JewelColor;
		private Color m_RimColor;
		public string Group
		{
			get
			{
				return m_Group;
			}
		}

		public string FlagName
		{
			get
			{
				return m_FlagName;
			}
		}

		public Color JewelColor
		{
			get
			{
				return m_JewelColor;
			}
		}

		public Color RimColor
		{
			get
			{
				return m_RimColor;
			}
		}

		public static void Load()
		{
			StructData<RingData>.Load("Ring", "指輪", null);
		}

		public RingData()
		{
			Enhance = new CapabilitySbyte(0);
			EquipSkills = new SkillArray();
		}

		public override void OnBuild()
		{
			EquipSkills.Clear();
			if (EquipSids != null)
			{
				bool added = false;
				foreach (string sid in EquipSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						added |= EquipSkills.AddWithoutUpdate(StructData<SkillData>.Get(sid), SkillData.Categorys.Ring);
					}
				}

				if (added)
				{
					EquipSkills.Update();
				}
			}

			m_Group = Rnid.Substring(5, Rnid.Length - 7);
			m_FlagName = string.Concat("G_指輪_", m_Group);
			m_JewelColor = new Color((float)(int)JewelColorR / 255f, (float)(int)JewelColorG / 255f, (float)(int)JewelColorB / 255f, 1f);
			m_RimColor = new Color((float)(int)RimColorR / 255f, (float)(int)RimColorG / 255f, (float)(int)RimColorB / 255f, 1f);
			if (m_JewelColor == Color.black && m_RimColor == Color.black)
			{
				CopyRingColor();
			}

			if (Rnid.StartsWith("RNID_金属カラー"))
			{
				Kind = Kinds.Color;
			}
		}

		private void CopyRingColor()
		{
			if (Kind != Kinds.Common)
			{
				return;
			}

			string[] suffixes = new string[4]
			{
				"C",
				"B",
				"A",
				"S"
			};
			foreach (string suffix in suffixes)
			{
				RingData ring = StructData<RingData>.TryGet(Rnid.Substring(0, Rnid.Length - 1) + suffix);
				if (ring != null)
				{
					m_JewelColor = ring.m_JewelColor;
					m_RimColor = ring.m_RimColor;
					return;
				}
			}
		}

		public override void OnRelease()
		{
			EquipSkills.Clear();
		}
	}
}
