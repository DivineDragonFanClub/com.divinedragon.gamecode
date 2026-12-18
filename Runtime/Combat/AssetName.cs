using System.Runtime.InteropServices;

namespace Combat
{
	public static class AssetName
	{
		private enum SplitMode
		{
			Underscore,
			UnderscoreAndHyphen,
			DiscardHyphen
		}

		public static string MakeAddressablesPath(string name)
		{
			if (Kaneko.IsNull(name))
			{
				return "";
			}

			if (name == "--")
			{
				return "";
			}

			string m_Prefix = "";
			string m_Stem = "";
			string m_Suffix = "";
			if (name.StartsWith("uBody_") || name.StartsWith("uDress_") || name.StartsWith("uHair_") || name.StartsWith("uHead_") || name.StartsWith("uRig_"))
			{
				MakePrefabName("Unit/Model/", SplitMode.Underscore, 0, 0);
			}
			else if (name.StartsWith("uAcc_"))
			{
				MakePrefabName("Item/Acc/", SplitMode.Underscore, 0, 0);
			}
			else if (name.StartsWith("uWep_"))
			{
				MakePrefabName("Item/Wep/", SplitMode.DiscardHyphen, 0, 0);
			}
			else if (name.StartsWith("wAnim_"))
			{
				MakeRaw("Item/Wep/", SplitMode.Underscore, 0, 1);
			}
			else if (name.StartsWith("AOC_"))
			{
				if (name.Contains("_Hub"))
				{
					m_Prefix = "Unit/Anim/Hub/";
				}
				else if (name.Contains("_Talk"))
				{
					m_Prefix = "Unit/Anim/Talk/";
				}
				else if (name.Contains("_Info"))
				{
					m_Prefix = "Unit/Anim/Info/";
				}
				else if (name.Contains("_Demo"))
				{
					m_Prefix = "Unit/Anim/Demo/";
				}
			}
			else if (name.StartsWith("uAnim_"))
			{
				MakeRaw("Unit/Anim/Combat/", SplitMode.UnderscoreAndHyphen, 1, 3);
			}
			else if (name.StartsWith("MG_") || name.StartsWith("RD_") || name.StartsWith("WP_"))
			{
				m_Prefix = "Combat/Magic/";
			}
			else if (name.StartsWith("cEff_"))
			{
				m_Prefix = "Combat/cEff/";
			}
			else if (name.StartsWith("Trail_"))
			{
				MakePrefabName("Effects/Combat/Trail/", SplitMode.Underscore, 1, 1);
			}
			else
			{
				if (!name.StartsWith("hAnim_"))
				{
					return "";
				}

				MakeRaw("Unit/Anim/Hub/", SplitMode.UnderscoreAndHyphen, 1, 2);
			}

			return StrOpe.i + m_Prefix + m_Stem + m_Suffix + name;
			void MakeRaw(string prefix, SplitMode sm, int startToken, int endToken)
			{
				m_Prefix = prefix;
				if (startToken < 0)
				{
					m_Stem = "";
				}
				else
				{
					m_Stem = Tokenize(name, sm, startToken, endToken);
				}
			}

			void MakePrefabName(string prefix, SplitMode sm, int startToken, int endToken)
			{
				m_Suffix = "Prefabs/";
				m_Prefix = prefix;
				if (startToken < 0)
				{
					m_Stem = "";
				}
				else
				{
					m_Stem = Tokenize(name, sm, startToken, endToken);
				}
			}
		}

		private static string Tokenize(string name, SplitMode splitMode, int startIndex, int endIndex)
		{
			string[] array = null;
			if (splitMode == SplitMode.DiscardHyphen)
			{
				int length = name.IndexOf('-');
				if (0 < length)
				{
					name = name.Substring(0, length);
				}

				array = name.Split(new char[1] { '_' });
			}
			else if (splitMode == SplitMode.UnderscoreAndHyphen)
			{
				array = name.Split(new char[2] { '_', '-' });
			}
			else if (splitMode == SplitMode.Underscore)
			{
				array = name.Split(new char[1] { '_' });
			}

			while (endIndex < 1)
			{
				endIndex += array.Length - 1;
			}

			StrOpe strOpe = StrOpe.i;
			while (startIndex <= endIndex)
			{
				strOpe = strOpe + array[startIndex] + "/";
				startIndex++;
			}

			return strOpe;
		}

		public static bool IsHighClass(string dressName)
		{
			if (Kaneko.IsNull(dressName))
			{
				return false;
			}

			if (dressName.Length == 17 && dressName[5] == '_' && dressName[12] == '_')
			{
				return dressName[9] != '0';
			}

			return false;
		}

		public static bool Is異形(string name)
		{
			if (name.IsNull())
			{
				return false;
			}

			return name.IndexOf("_c7", 0, name.Length, System.StringComparison.Ordinal) >= 0;
		}
	}
}
