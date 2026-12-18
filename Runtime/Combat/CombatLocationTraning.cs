using UnityEngine;

namespace Combat
{
	public class CombatLocationTraning : BaseCombatLocation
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

		public CombatLocationTraning(CombatRecord record) : base(record)
		{
		}

		protected override void SetRoughPos(int tryCount)
		{
		}

		protected override void SetBattlePatern(int pattern)
		{
		}

		protected override void CalcLocation()
		{
			OutPos[0] = Vector3.left * 3f;
			OutPos[1] = Vector3.right * 3f;
			OutDir[0] = Vector3.right;
			OutDir[1] = Vector3.left;
		}
	}
}
