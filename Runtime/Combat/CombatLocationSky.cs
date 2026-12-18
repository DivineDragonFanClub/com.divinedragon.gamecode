namespace Combat
{
	public class CombatLocationSky : BaseCombatLocation
	{
		private readonly int[] RotateTable;
		protected override int RoughPosCount
		{
			get
			{
				return RotateTable.Length * 13;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 5;
			}
		}

		// Ghidra fill: Combat.CombatLocationSky$$.ctor @ 0x7101eb6850
		public CombatLocationSky(CombatRecord record) : base(record)
		{
			// Blob <PrivateImplementationDetails>.80057B7E from global-metadata.dat (decomp left RotateTable unassigned)
			RotateTable = new int[7] { 0, 15, -15, 45, -45, 60, -60 };
		}

		protected override void SetRoughPos(int tryCount)
		{
			FXZ diff = WorldPos[SideDmg] - WorldPos[SideAtk];
			(FXZ, int) moveStyle = GetMoveStyle(tryCount);
			if (!IsCalculated)
			{
				return;
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, RotateTable[moveStyle.Item2], 0f);
			UnityEngine.Vector3 rotated = rotation * (UnityEngine.Vector3)diff;
			diff = rotated;
			RoughPos[SideDmg] = WorldPos[SideDmg] + moveStyle.Item1 * 5f;
			RoughPos[SideAtk] = RoughPos[SideDmg] - diff;
			if (IsMoveOverWall())
			{
				IsCalculated = false;
			}
		}

		private (FXZ, int) GetMoveStyle(int tryCount)
		{
			if (tryCount != 0)
			{
				if (tryCount >= 0)
				{
					int limit = 4;
					int offset = -4;
					int dist = 0;
					int remain;
					do
					{
						int next = dist + 1;
						if (tryCount < limit)
						{
							(int, int) tile = GetTileXY(next, tryCount);
							return (new FXZ(tile.Item1, tile.Item2), 0);
						}

						int step = UnityEngine.Mathf.Max(1, limit - 4);
						int count = RotateTable.Length - 1;
						int total = count * step;
						if (tryCount + offset < total)
						{
							int index = 0;
							if (step != 0)
							{
								index = (tryCount + offset) / step;
							}

							(int, int) tile = GetTileXY(dist, tryCount - index * step - limit);
							return (new FXZ(tile.Item1, tile.Item2), index);
						}

						remain = tryCount - step * count;
						offset -= 4;
						tryCount = tryCount + next * -4 - total;
						limit += 4;
						dist = next;
					}
					while (remain + offset + 4 >= 0);
				}

				IsCalculated = false;
			}

			return (new FXZ(0f, 0f), 0);
		}

		protected override void SetBattlePatern(int pattern)
		{
			(int, int) sign = (0, 0);
			switch (pattern)
			{
				case 0:
					break;
				case 1:
					sign = (1, 1);
					break;
				case 2:
					sign = (-1, -1);
					break;
				case 3:
					sign = (1, -1);
					break;
				case 4:
					sign = (-1, 1);
					break;
				default:
					IsCalculated = false;
					return;
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
			FXZ diff = RoughPos[0] - RoughPos[1];
			UnityEngine.Vector3 rotated = rotation * (UnityEngine.Vector3)diff;
			FXZ side = rotated;
			side.Normalize();
			side = side * 2f;
			OutPos[0] = side * (float)sign.Item1 + RoughPos[0];
			OutPos[1] = side * (float)sign.Item2 + RoughPos[1];
			if (!IsRotateTooMuch())
			{
				for (float fly = StandardFlyingHight; 0f <= fly; fly += -1f)
				{
					float height0 = GetHeightForFly(OutPos[0], fly, false);
					float height1 = GetHeightForFly(OutPos[1], fly, false);
					float height = UnityEngine.Mathf.Max(height0, height1);
					OutPos[1].y = height;
					OutPos[0].y = height;
					if (!IsOverHeadBorder(false))
					{
						break;
					}
				}

				if (!Record.CombatStyle.Any(CombatStyle.Brawl))
				{
					return;
				}

				if (!IsOverBorder(false))
				{
					return;
				}
			}

			IsCalculated = false;
		}

		protected override void CalcLocation()
		{
			if (!IsStandable(false))
			{
				IsCalculated = false;
				return;
			}

			float startDistance = StartDistance;
			UnityEngine.Vector3 dir = OutPos[SideDmg] - OutPos[SideAtk];
			float length = dir.magnitude;
			dir.Normalize();
			float atkSize = CharaBodySize[SideAtk];
			float dmgSize = CharaBodySize[SideDmg];
			float atkMargin = CharaBodySize[SideAtk];
			float dmgFront = dmgSize + 2.6f;
			float dmgBack = CharaBodySize[SideDmg] + 2f;
			float dmgTotal = dmgFront + dmgBack;
			float dmgFrontDist = GetDist2Wall(SideDmg, dir, dmgTotal, false);
			UnityEngine.Vector3 back = -dir;
			float dmgBackDist = GetDist2Wall(SideDmg, back, dmgTotal, false);
			if (dmgFrontDist + dmgBackDist < dmgTotal)
			{
				IsCalculated = false;
				return;
			}

			if (dmgFrontDist < dmgFront)
			{
				float push = dmgFront - dmgFrontDist;
				OutPos[SideDmg] -= dir * push;
				length -= push;
			}

			if (dmgBackDist < dmgBack)
			{
				float push = dmgBack - dmgBackDist;
				OutPos[SideDmg] += dir * push;
				length += push;
			}

			if (length < startDistance)
			{
				float push = startDistance - length;
				OutPos[SideAtk] -= dir * push;
				if (!IsStandable(SideAtk, false))
				{
					IsCalculated = false;
					return;
				}
			}

			atkMargin += 2f;
			back = -dir;
			float atkTotal = atkSize + atkMargin;
			float atkBackDist = GetDist2Wall(SideAtk, back, atkTotal, false);
			float atkFrontDist = GetDist2Wall(SideAtk, dir, atkTotal, false);
			if (atkBackDist + atkFrontDist < atkTotal)
			{
				IsCalculated = false;
				return;
			}

			if (atkBackDist < atkSize)
			{
				float push = atkSize - atkBackDist;
				OutPos[SideAtk] += dir * push;
			}

			if (atkFrontDist < atkMargin)
			{
				float push = atkMargin - atkFrontDist;
				OutPos[SideAtk] -= dir * push;
			}

			float atkHeight = GetHeightForFly(OutPos[SideAtk], StandardFlyingHight, false);
			float dmgHeight = GetHeightForFly(OutPos[SideDmg], StandardFlyingHight, false);
			OutPos[SideAtk].y = UnityEngine.Mathf.Max(atkHeight, dmgHeight);
			OutPos[SideDmg].y = UnityEngine.Mathf.Max(atkHeight, dmgHeight);
			if (IsOverHeadBorder(false))
			{
				OutPos[SideAtk].y = UnityEngine.Mathf.Min(atkHeight, dmgHeight);
				OutPos[SideDmg].y = UnityEngine.Mathf.Min(atkHeight, dmgHeight);
				if (IsOverHeadBorder(false))
				{
					IsCalculated = false;
					return;
				}
			}

			if (!CheckCameraSpace(SideAtk, -1f, 1f, false) || !CheckCameraSpace(SideDmg, 0f, 1f, false))
			{
				IsCalculated = false;
				return;
			}

			if (Record.CombatStyle.Any(CombatStyle.Brawl))
			{
				if (!CheckCameraSpace(SideAtk, startDistance * 0.5f, 1f, false))
				{
					IsCalculated = false;
					return;
				}
			}

			SetFlying[0] = true;
			SetFlying[1] = true;
		}
	}
}
