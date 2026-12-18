namespace Combat
{
	public class CombatLocationCannon : BaseCombatLocation
	{
		protected override int RoughPosCount
		{
			get
			{
				return 5;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 1;
			}
		}

		public CombatLocationCannon(CombatRecord record) : base(record)
		{
		}

		// Ghidra fill: Combat.CombatLocationCannon$$SetRoughPos @ 0x7101eaecf0
		protected override void SetRoughPos(int tryCount)
		{
			App.BattleInfo info = Record.Calculator.Info;
			bool isMagicCannon = info.GetFlag().Test(App.BattleInfo.Flags.MagicCannon);
			bool isFireCannon = info.GetFlag().Test(App.BattleInfo.Flags.FireCannon);
			App.MapObject cannon = App.Map.GetCannonObject((UnityEngine.Vector3)WorldPos[SideAtk]);
			FXZ target;
			if (isFireCannon)
			{
				UnityEngine.Vector3 center = info.GetSide(1).GetCenterPosition();
				target = center;
			}
			else if (isMagicCannon)
			{
				UnityEngine.Vector3 ahead = cannon.transform.forward * 50f;
				UnityEngine.Vector3 aim = ahead + WorldPos[SideAtk];
				target = aim;
			}
			else
			{
				target = WorldPos[SideDmg];
			}

			if (cannon != null)
			{
				UnityEngine.Quaternion rotation = cannon.Rotation();
				cannon.Rotation(UnityEngine.Quaternion.LookRotation((UnityEngine.Vector3)(target - WorldPos[SideAtk]), UnityEngine.Vector3.up));
				OutPos[SideAtk] = cannon.GetLaunchPoint();
				cannon.Rotation(rotation);
			}
			else
			{
				OutPos[SideAtk] = WorldPos[SideAtk].ToXHZ();
			}

			OutPos[SideDmg] = (UnityEngine.Vector3)target;
		}

		protected override void SetBattlePatern(int pattern)
		{
		}

		protected override void CalcLocation()
		{
		}
	}
}
