namespace Combat
{
	public class CombatLocationBrawl : BaseCombatLocation
	{
		private bool m_IsShootAttack;
		private readonly int[] RotateTable;
		private readonly int MaxCheckLength;
		protected override int RoughPosCount
		{
			get
			{
				return (MaxCheckLength * (MaxCheckLength - 1) * 2 + 1) * RotateTable.Length + MaxCheckLength * 4;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 3;
			}
		}

		// Ghidra fill: Combat.CombatLocationBrawl$$.ctor @ 0x7101eadcd0
		public CombatLocationBrawl(CombatRecord record) : base(record)
		{
			// Blob <PrivateImplementationDetails>.E19883F1 from global-metadata.dat (decomp left RotateTable unassigned)
			RotateTable = new int[5] { 0, 45, -45, 90, -90 };
			// Native ctor stores the constant 4 (decomp left MaxCheckLength unassigned)
			MaxCheckLength = 4;
		}

		protected override void Setup(CharacterGameStatus[] gs)
		{
			m_IsShootAttack = !gs[SideAtk].Appearance.IsBrawl;
		}

		protected override void SetRoughPos(int tryCount)
		{
			FXZ dir = WorldPos[SideDmg] - WorldPos[SideAtk];
			dir.Normalize();
			(FXZ, int) moveStyle = GetMoveStyle(tryCount);
			if (!IsCalculated)
			{
				return;
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, RotateTable[moveStyle.Item2], 0f);
			dir = rotation * dir;
			RoughPos[SideDmg] = WorldPos[SideDmg] + moveStyle.Item1 * 5f + dir * 1f;
			RoughPos[SideAtk] = RoughPos[SideDmg] - dir * StartDistance;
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
					while (true)
					{
						int next = dist + 1;
						if (tryCount < limit)
						{
							(int, int) tile = GetTileXY(next, tryCount);
							return (new FXZ((float)tile.Item1, (float)tile.Item2), 0);
						}

						int width = UnityEngine.Mathf.Max(1, limit - 4);
						int count = RotateTable.Length - 1;
						int total = count * width;
						if (tryCount + offset < total)
						{
							int index = 0;
							if (width != 0)
							{
								index = (tryCount + offset) / width;
							}

							(int, int) tile = GetTileXY(dist, tryCount - index * width - limit);
							return (new FXZ((float)tile.Item1, (float)tile.Item2), index);
						}

						int rest = tryCount - width * count;
						offset -= 4;
						tryCount = tryCount - next * 4 - total;
						limit += 4;
						dist = next;
						if (rest + offset + 4 < 0)
						{
							break;
						}
					}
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
				default:
					IsCalculated = false;
					return;
			}

			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.Euler(0f, 90f, 0f);
			UnityEngine.Vector3 side = rotation * (UnityEngine.Vector3)(RoughPos[0] - RoughPos[1]);
			side.Normalize();
			UnityEngine.Vector3 offset = side * (float)sign.Item1 * 1.5f;
			OutPos[0] = (offset + RoughPos[0]).ToXHZ();
			offset = side * (float)sign.Item2 * 1.5f;
			OutPos[1] = (offset + RoughPos[1]).ToXHZ();
			if (OutPos[0].y > -80f && OutPos[1].y > -80f && !IsRotateTooMuch() && !IsOverBorder(false) && !IsOutOfMap())
			{
				return;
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

			FXZ dir = OutPos[SideDmg] - OutPos[SideAtk];
			float distance = dir.magnitude;
			dir.Normalize();
			if (distance > GetDist2Wall(SideAtk, dir, distance, false))
			{
				IsCalculated = false;
				return;
			}

			if (GetDist2Cliff(SideAtk, dir, distance, false) < distance)
			{
				IsCalculated = false;
				return;
			}

			float front = 0f;
			if (IsLocated)
			{
				front = (float)DamageCount[SideDmg] * 1.5f + CharaBodySize[SideDmg];
			}

			float back = (float)DamageCount[SideDmg] * 1.5f + 1f + CharaBodySize[SideDmg];
			float total = front + back;
			float backLimit = GetDist2Cliff(SideAtk, -dir, GetDist2Wall(SideAtk, -dir, total, false), false);
			float frontLimit = GetDist2Cliff(SideDmg, dir, GetDist2Wall(SideDmg, dir, total, false), false);
			if (backLimit + frontLimit < total)
			{
				IsCalculated = false;
				return;
			}

			if (frontLimit < back)
			{
				OutPos[0] -= dir * (back - frontLimit);
				OutPos[1] -= dir * (back - frontLimit);
			}

			if (backLimit < front)
			{
				OutPos[0] += dir * (front - backLimit);
				OutPos[1] += dir * (front - backLimit);
			}

			OutPos[0] = OutPos[0].ToXHZ();
			OutPos[1] = OutPos[1].ToXHZ();
			if ((CheckCameraSpace(0, -2f, 4f, false) && CheckCameraSpace(SideDmg, 0f, 4f, false)) || CheckCameraSpace(0, -4f, 1f, false))
			{
				AboidStep();
				return;
			}

			IsCalculated = false;
		}
	}
}
