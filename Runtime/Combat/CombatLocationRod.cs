using UnityEngine;

namespace Combat
{
	public class CombatLocationRod : BaseCombatLocation
	{
		protected override int RoughPosCount
		{
			get
			{
				return 18;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 5;
			}
		}

		public CombatLocationRod(CombatRecord record) : base(record)
		{
		}

		protected override void SetRoughPos(int tryCount)
		{
			float limit = 8f;
			if (!Record.GameStatus[1].IsValid() || Record.GameStatus[0].Force == Record.GameStatus[1].Force)
			{
				limit = 6f;
			}

			if (Record.CombatStyle.Any(CombatStyle.RescueDraw))
			{
				limit += -2f;
			}

			FXZ diff = WorldPos[SideDmg] - WorldPos[SideAtk];
			if (diff.sqrMagnitude > limit * limit)
			{
				diff.Normalize();
				diff = diff * limit;
			}

			if (tryCount / 6 == 2)
			{
				diff = Quaternion.Euler(0f, -45f, 0f) * (Vector3)diff;
			}
			else if (tryCount / 6 == 1)
			{
				diff = Quaternion.Euler(0f, 45f, 0f) * (Vector3)diff;
			}

			FXZ normal = diff.normalized;
			float dirX = 0f;
			float dirZ = 0f;
			switch (tryCount % 6)
			{
				case 0:
					break;
				case 1:
					dirX = normal.x;
					dirZ = normal.z;
					break;
				case 2:
				{
					FXZ rotated = Quaternion.Euler(0f, 90f, 0f) * (Vector3)normal;
					dirX = rotated.x;
					dirZ = rotated.z;
					break;
				}

				case 3:
				{
					FXZ rotated = Quaternion.Euler(0f, -90f, 0f) * (Vector3)normal;
					dirX = rotated.x;
					dirZ = rotated.z;
					break;
				}

				case 4:
				case 5:
				{
					FXZ rotated = Quaternion.Euler(0f, 45f, 0f) * (Vector3)normal * 1.5f;
					dirX = rotated.x;
					dirZ = rotated.z;
					break;
				}

				default:
					IsCalculated = false;
					return;
			}

			FXZ dir = new FXZ(dirX, dirZ);
			if (Record.CombatStyle.Any(CombatStyle.RescueDraw))
			{
				RoughPos[SideAtk] = WorldPos[SideAtk] + dir * 5f;
				RoughPos[SideDmg] = RoughPos[SideAtk] + diff;
			}
			else
			{
				RoughPos[SideDmg] = WorldPos[SideDmg] + dir * 5f;
				RoughPos[SideAtk] = RoughPos[SideDmg] - diff;
			}
		}

		protected override void SetBattlePatern(int pattern)
		{
			OutPos[0] = RoughPos[0];
			OutPos[1] = RoughPos[1];
			Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);
			Vector3 dir = Vector3.Normalize(rotation * (OutPos[SideDmg] - OutPos[SideAtk]));
			switch (pattern)
			{
				case 0:
					break;
				case 1:
					OutPos[0] += dir * 2f;
					OutPos[1] += dir * 2f;
					break;
				case 2:
					OutPos[0] -= dir * 2f;
					OutPos[1] -= dir * 2f;
					break;
				case 3:
					OutPos[0] += dir * 1.5f;
					OutPos[1] -= dir * 1.5f;
					break;
				case 4:
					OutPos[0] -= dir * 1.5f;
					OutPos[1] += dir * 1.5f;
					break;
				default:
					IsCalculated = false;
					return;
			}

			OutPos[0] = OutPos[0].ToXHZ();
			OutPos[1] = OutPos[1].ToXHZ();
			int side = Record.CombatStyle.Any(CombatStyle.RescueDraw) ? SideAtk : SideDmg;
			if (Mathf.Abs(OutPos[side].y - WorldPos[side].SampleHeight()) > 1.5f || IsOutOfMap() || IsRotateTooMuch())
			{
				IsCalculated = false;
			}
		}

		protected override void CalcLocation()
		{
			if (!IsStandable(false))
			{
				IsCalculated = false;
				return;
			}

			if (IsFlying[SideDmg])
			{
				float fly = Record.CombatStyle.Any(CombatStyle.Sky) ? StandardFlyingHight : 0f;
				OutPos[SideDmg].y = GetHeightForFly(OutPos[SideDmg], fly, false);
				SetFlying[SideDmg] = true;
			}

			if (IsFlying[SideAtk] && OutPos[SideAtk].y < OutPos[SideDmg].y)
			{
				OutPos[SideAtk].y = OutPos[SideDmg].y;
				SetFlying[SideAtk] = true;
			}

			float height = Mathf.Abs(OutPos[SideAtk].y - OutPos[SideDmg].y);
			if (!(height > 6f) && (!(height < 1.5f) || IsShootable(false)))
			{
				FXZ dir = OutPos[1] - OutPos[0];
				dir.Normalize();
				float wall = GetDist2Wall(0, dir, 2f, false);
				if (wall < 2f)
				{
					float rest = 2f - wall;
					if (GetDist2CliffOrWall(0, -dir, rest, false) < rest)
					{
						IsCalculated = false;
						return;
					}

					OutPos[0] = OutPos[0] - dir * rest;
				}

				float backWall = GetDist2Wall(1, -dir, 2f, false);
				if (backWall < 2f)
				{
					if (GetDist2CliffOrWall(1, dir, 2f - backWall, false) < 2f - backWall)
					{
						IsCalculated = false;
						return;
					}

					OutPos[1] = OutPos[1] + dir * (1.5f - backWall);
				}

				if ((CheckCameraSpace(0, -2f, 4f, false) || CheckCameraSpace(1, -2f, 4f, false)) && (CheckCameraSpace(0, 1f, 1f, false) || CheckCameraSpace(1, 1f, 1f, false)))
				{
					AboidStep();
					return;
				}
			}

			IsCalculated = false;
		}
	}
}
