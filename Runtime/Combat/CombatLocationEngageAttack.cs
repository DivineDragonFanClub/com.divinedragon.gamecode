namespace Combat
{
	public class CombatLocationEngageAttack : CombatLocationCrosscut
	{
		public CombatLocationEngageAttack(CombatRecord record) : base(record)
		{
		}

		protected override void SetRoughPos(int tryCount)
		{
			base.SetRoughPos(tryCount);
		}

		protected override void SetBattlePatern(int pattern)
		{
		}

		protected override void CalcLocation()
		{
			base.CalcLocation();
		}
	}
}
