namespace Combat
{
	public class CombatLocationCrosscut : BaseCombatLocation
	{
		protected override int RoughPosCount
		{
			get
			{
				return 1000;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 3;
			}
		}

		public CombatLocationCrosscut(CombatRecord record) : base(record)
		{
		}

		protected override void SetRoughPos(int tryCount)
		{
			if (LocateForSolo(SideDmg, tryCount))
			{
				for (int i = 0; i != 25; i++)
				{
					if (LocateForSolo(SideAtk, i))
					{
						FXZ diff = RoughPos[SideAtk] - RoughPos[SideDmg];
						if (!(diff.sqrMagnitude < 16f))
						{
							IsCalculated = true;
							return;
						}
					}
				}
			}

			IsCalculated = false;
		}

		protected override void SetBattlePatern(int pattern)
		{
		}

		protected override void CalcLocation()
		{
			FXZ dir = OutPos[1] - OutPos[0];
			float sqrDist = dir.sqrMagnitude;
			dir.Normalize();
			OutPos[0] -= dir * 1.8f;
			OutPos[1] += dir * 1.8f;
			if (!IsFlying[0])
			{
				OutPos[0].y = OutPos[0].SampleHeight();
			}

			if (!IsFlying[1])
			{
				OutPos[1].y = OutPos[1].SampleHeight();
			}

			if (IsFlying[0] && IsFlying[1])
			{
				OutPos[0].y = GetHeightForFly(OutPos[0], StandardFlyingHight, false);
				OutPos[1].y = GetHeightForFly(OutPos[1], StandardFlyingHight, false);
				if (sqrDist <= 100f)
				{
					float y0 = OutPos[0].y;
					float y1 = OutPos[1].y;
					if (4f < UnityEngine.Mathf.Abs(y0 - y1))
					{
						int lower = y1 <= y0 ? 1 : 0;
						OutPos[lower].y = UnityEngine.Mathf.Abs(y0 - y1) - 4f + OutPos[lower].y;
					}
				}
			}
			else if (IsFlying[0] != IsFlying[1])
			{
				int fly = IsFlying[0] ? 0 : 1;
				int ground = IsFlying[1] ? 0 : 1;
				float height;
				if (sqrDist <= 100f)
				{
					float[] values = new float[3];
					float x = OutPos[fly].x;
					float z = OutPos[fly].z;
					float mapHeight = 0f;
					if (App.MapHeight.Instance != null)
					{
						mapHeight = App.MapHeight.Instance.Get(x, z, App.MapHeight.Layers.Over);
					}

					values[0] = mapHeight;
					values[1] = OutPos[fly].SampleHeight();
					values[2] = OutPos[ground].y + ShootFlyingHight;
					height = UnityEngine.Mathf.Max(values);
				}
				else
				{
					height = GetHeightForFly(OutPos[fly], StandardFlyingHight, false);
				}

				OutPos[fly].y = height;
			}

			OutDir[0] = dir;
			OutDir[1] = -dir;
		}
	}
}
