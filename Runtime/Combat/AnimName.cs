namespace Combat
{
	public static class AnimName
	{
		public enum Race
		{
			Unknown,
			Human,
			Horse,
			Wolf,
			Dragon,
			Pegasus,
			Griffon,
			Dragonic
		}

		public static Race GetRace(string name)
		{
			if (name.IsNull())
			{
				return Race.Unknown;
			}

			int num = name.IndexOf('-');
			if (num > 5)
			{
				if (char.IsDigit(name[num - 3]))
				{
					char c = name[num - 1];
					if (c < 'N')
					{
						if (c != 'F' && c != 'M')
						{
							return Race.Unknown;
						}
					}
					else if (c != 'R')
					{
						if (c == 'T')
						{
							return Race.Dragonic;
						}

						return Race.Unknown;
					}

					int num2 = name[num - 2] - 'A';
					if ((uint)num2 < 6u)
					{
						return (Race)(num2 + 1);
					}
				}
			}

			return Race.Unknown;
		}

		public static bool IsHeavy(string name)
		{
			return name.Contains("Amr");
		}

		public static bool IsVehicle(string name)
		{
			Race race = GetRace(name);
			if ((race != Race.Unknown) != (race != Race.Human && race != Race.Dragonic))
			{
				return false;
			}

			Race race2 = GetRace(name);
			if ((race2 == Race.Unknown) != (race2 != Race.Human && race2 != Race.Dragonic))
			{
				char c = name[name.IndexOf('-') - 1];
				return c != 'M' && c != 'F';
			}

			return true;
		}

		public static string ToRideName(string name)
		{
			int num = name.IndexOf('-');
			if (num > 5)
			{
				char c = name[num - 1];
				if (c == 'M' || c == 'F')
				{
					return StrOpe.i + name.Substring(0, num - 1) + "R" + name.Substring(num);
				}
			}

			return "";
		}

		public static bool IsHuman(this Race race)
		{
			return race == Race.Human || race == Race.Dragonic;
		}

		public static bool IsRide(string name)
		{
			Race race = GetRace(name);
			return (race == Race.Unknown) != (race != Race.Human && race != Race.Dragonic);
		}

		public static bool Is4Legged(this Race race)
		{
			return race == Race.Horse || race == Race.Wolf || race == Race.Dragonic;
		}

		public static bool IsFlying(this Race race)
		{
			return race == Race.Dragon || race == Race.Pegasus || race == Race.Griffon;
		}

		public static bool IsFlying(string name)
		{
			Race race = GetRace(name);
			return (uint)(race - 4) < 3u;
		}
	}
}
