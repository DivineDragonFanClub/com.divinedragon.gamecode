namespace App
{
	public class BattleDestory
	{
		public PokeInspector Inspector;
		public MapOverlap.Data Overlap;

		public int Hp
		{
			get
			{
				if (Inspector != null)
				{
					return Inspector.Hp;
				}

				if (Overlap != null)
				{
					return Overlap.Hp;
				}

				return 0;
			}

			set
			{
				if (Inspector != null)
				{
					Inspector.Hp = value;
				}

				if (Overlap != null)
				{
					Overlap.Hp = value;
				}
			}
		}

		public BattleDestory()
		{
		}
	}
}
