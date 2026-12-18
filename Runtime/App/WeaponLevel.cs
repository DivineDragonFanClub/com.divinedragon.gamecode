namespace App
{
	public class WeaponLevel
	{
		public enum Kind
		{
			None,
			D,
			C,
			B,
			A,
			S
		}

		public static Kind GetKind(string level)
		{
			if (level != null)
			{
				if (level == "D")
				{
					return Kind.D;
				}

				if (level == "C")
				{
					return Kind.C;
				}

				if (level == "B")
				{
					return Kind.B;
				}

				if (level == "A")
				{
					return Kind.A;
				}

				if (level == "S")
				{
					return Kind.S;
				}

				if (level == "N")
				{
					return Kind.None;
				}
			}

			return Kind.None;
		}

		public WeaponLevel()
		{
		}
	}
}
