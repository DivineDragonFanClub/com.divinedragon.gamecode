namespace App
{
	public class BattleStyle : StructData<BattleStyle>
	{
		public enum Types
		{
			None,
			Cooperation,
			Horse,
			Covert,
			Heavy,
			Fly,
			Magic,
			Prana,
			Dragon
		}

		public static Types Begin = Types.None;
		public static Types End = Types.Dragon;
		public static int Count = (int)(End - Begin) + 1;
		private static readonly string[] Names = new string[]
		{
			"スタイル無し",
			"連携スタイル",
			"騎馬スタイル",
			"隠密スタイル",
			"重装スタイル",
			"飛行スタイル",
			"魔法スタイル",
			"気功スタイル",
			"竜族スタイル"
		};
		public string Style { get; private set; }
		public string Name { get; private set; }
		public string Help { get; private set; }
		public string[] Skills { get; private set; }

		public static void Load()
		{
			StructData<BattleStyle>.Load("Job", "戦闘スタイル", null);
		}

		public static Types GetStyle(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return Types.None;
			}

			for (int i = 0; i < Names.Length; i++)
			{
				if (Names[i] == name)
				{
					return (Types)i;
				}
			}

			return Types.None;
		}

		public static string GetName(Types style)
		{
			return Names[(int)style];
		}

		public static string[] GetSkills(Types style)
		{
			BattleStyle battleStyle = StructData<BattleStyle>.TryGet((int)style);
			if (battleStyle != null)
			{
				return battleStyle.Skills;
			}

			return null;
		}

		public override void OnBuild()
		{
		}

		public BattleStyle()
		{
		}
	}
}
