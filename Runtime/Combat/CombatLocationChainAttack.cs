namespace Combat
{
	public class CombatLocationChainAttack : BaseCombatLocation
	{
		protected override int RoughPosCount
		{
			get
			{
				return 1;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 1;
			}
		}

		public CombatLocationChainAttack(CombatRecord record) : base(record)
		{
		}

		protected override void SetRoughPos(int tryCount)
		{
			IsCalculated = LocateToOpenSpace(false);
		}

		protected override void SetBattlePatern(int pattern)
		{
		}

		protected override void CalcLocation()
		{
		}
	}
}
