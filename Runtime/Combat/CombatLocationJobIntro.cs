using App;
using UnityEngine;

namespace Combat
{
	public class CombatLocationJobIntro : BaseCombatLocation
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

		public CombatLocationJobIntro(CombatRecord record) : base(record)
		{
		}

		protected override void SetRoughPos(int tryCount)
		{
			OutPos[0] = WorldPos[0].ToXHZ();
			OutDir[0] = GetSoloCharacterForward(false);
			JobIntroData currentData = SingletonProcInst<JobIntroSequence>.Instance.CurrentData;
			OutPos[1] = (OutPos[0] + OutDir[0] * currentData.Distance).ToXHZ();
			OutDir[1] = OutDir[0] * -1f;
			if (IsFlying[0] && IsFlying[1])
			{
				float num = Mathf.Max(OutPos[0].y, OutPos[1].y);
				float num2 = StandardFlyingHight;
				OutPos[0].y = num + num2;
				OutPos[1].y = num + num2;
				SetFlying[0] = true;
				SetFlying[1] = true;
			}
		}

		protected override void SetBattlePatern(int pattern)
		{
		}

		protected override void CalcLocation()
		{
		}
	}
}
