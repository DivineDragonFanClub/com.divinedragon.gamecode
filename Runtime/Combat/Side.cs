using App;

namespace Combat
{
	public static class Side
	{
		public const int Invalid = -1;
		public const int Player = 0;
		public const int Enemy = 1;
		public const int PGrandew = 2;
		public const int EGrandew = 3;
		public const int PChainAtk = 4;
		public const int EChainAtk = 5;
		public const int PChainGrd1 = 6;
		public const int EChainGrd1 = 7;
		public const int PChainGrd2 = 8;
		public const int EChainGrd2 = 9;
		public const int PChainGrd3 = 10;
		public const int EChainGrd3 = 11;
		public const int PChainGrd4 = 12;
		public const int EChainGrd4 = 13;
		public const int Max = 14;
		public const int Regular = 4;
		public static string ToName(int i)
		{
			if ((uint)i > 13u)
			{
				return "Invalid";
			}

			string[] names = new string[14]
			{
				"Player",
				"Enemy",
				"PGrandew",
				"EGrandew",
				"PChainAtk",
				"EChainAtk",
				"PChainGrd1",
				"EChainGrd1",
				"PChainGrd2",
				"EChainGrd2",
				"PChainGrd3",
				"EChainGrd3",
				"PChainGrd4",
				"EChainGrd4"
			};
			return names[i];
		}

		public static int FromName(string name)
		{
			if (name == null)
			{
				return -1;
			}

			uint hash = 2166136261u;
			foreach (char c in name)
			{
				hash = (c ^ hash) * 16777619u;
			}

			switch (hash)
			{
				case 0xB60303u:
					if (name == "PGrandew")
					{
						return 2;
					}

					break;
				case 0x1C70FC20u:
					if (name == "Player")
					{
						return 0;
					}

					break;
				case 0x3BE6834Bu:
					if (name == "Enemy")
					{
						return 1;
					}

					break;
				case 0x70312281u:
					if (name == "PChainGrd4")
					{
						return 12;
					}

					break;
				case 0x71312414u:
					if (name == "PChainGrd3")
					{
						return 10;
					}

					break;
				case 0x723125A7u:
					if (name == "PChainGrd2")
					{
						return 8;
					}

					break;
				case 0x7331273Au:
					if (name == "PChainGrd1")
					{
						return 6;
					}

					break;
				case 0x94A5B92Eu:
					if (name == "PChainAtk")
					{
						return 4;
					}

					break;
				case 0xEB2C5490u:
					if (name == "EChainGrd4")
					{
						return 13;
					}

					break;
				case 0x7F18019Au:
					if (name == "EGrandew")
					{
						return 3;
					}

					break;
				case 0xF02C5C6Fu:
					if (name == "EChainGrd1")
					{
						return 7;
					}

					break;
				case 0xF12C5E02u:
					if (name == "EChainGrd2")
					{
						return 9;
					}

					break;
				case 0xF22C5F95u:
					if (name == "EChainGrd3")
					{
						return 11;
					}

					break;
				case 0xF36476DDu:
					if (name == "EChainAtk")
					{
						return 5;
					}

					break;
			}

			return -1;
		}

		public static bool IsMaster(int i)
		{
			return (uint)i < 2u;
		}

		public static bool IsPairedGrandew(int i)
		{
			return ((uint)i | 1u) == 3u;
		}

		public static bool IsChain(int i)
		{
			return i > 3;
		}

		public static bool IsChainAtk(int i)
		{
			return ((uint)i | 1u) == 5u;
		}

		public static bool IsChainGrd(int i)
		{
			return i > 3 && ((uint)i | 1u) != 5u;
		}

		public static bool IsPlayerSide(int i)
		{
			return ((uint)i & 1u) == 0u;
		}

		public static bool IsEnemySide(int i)
		{
			return ((uint)i & 1u) != 0u;
		}

		public static int ToEnemy(int i)
		{
			return ~i & 1;
		}

		public static int ToGrandew(int i)
		{
			switch (i)
			{
				case 0:
					return 2;
				case 1:
					return 3;
				default:
					return -1;
			}
		}

		public static int ToMaster(int i)
		{
			if ((uint)i < 14u)
			{
				return i & 1;
			}

			return -1;
		}

		public static Character ToEnemyChr(int i)
		{
			CombatWorld instance = CombatWorld.Instance;
			if ((object)instance == null)
			{
				return null;
			}

			return instance.Characters[~i & 1];
		}

		public static Character ToGrandewChr(int i)
		{
			int index;
			CombatWorld instance;
			if (i == 0)
			{
				index = 2;
				instance = CombatWorld.Instance;
			}
			else
			{
				if (i != 1)
				{
					return null;
				}

				index = 3;
				instance = CombatWorld.Instance;
			}

			if ((object)instance == null)
			{
				return null;
			}

			return instance.Characters[index];
		}

		public static Character ToMasterChr(int i)
		{
			if ((uint)i > 13u)
			{
				return null;
			}

			CombatWorld instance = CombatWorld.Instance;
			if ((object)instance == null)
			{
				return null;
			}

			return instance.Characters[ToMaster(i)];
		}

		public static Character ToEnemyGrandewChr(int i)
		{
			CombatWorld instance = CombatWorld.Instance;
			if ((object)instance == null)
			{
				return null;
			}

			return instance.Characters[(i & 1) ^ 3];
		}
	}
}
