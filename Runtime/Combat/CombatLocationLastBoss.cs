using UnityEngine;

namespace Combat
{
	public class CombatLocationLastBoss : BaseCombatLocation
	{
		private bool m_IsCrossCut;
		private Vector3 m_BossCenter;
		private float m_BossSize;
		private float m_BattleDist;
		protected override int RoughPosCount
		{
			get
			{
				return 13;
			}
		}

		protected override int PatternCount
		{
			get
			{
				return 3;
			}
		}

		public CombatLocationLastBoss(CombatRecord record) : base(record)
		{
			m_IsCrossCut = record.CombatStyle.Any(CombatStyle.Crosscut);
			m_BossCenter = new FXZ(App.Map.CellToWorld(Record.GameStatus[1].Unit.CenterX), App.Map.CellToWorld(Record.GameStatus[1].Unit.CenterZ));
			m_BossSize = 12f;
			m_BattleDist = record.MapDistance1or2 == 1 ? 5f : 7.5f;
		}

		protected override void SetRoughPos(int tryCount)
		{
			RoughPos[1] = m_BossCenter;
			if (m_IsCrossCut)
			{
				LocateForSolo(0, tryCount);
				return;
			}

			SetRoughPosStandard(tryCount);
		}

		private static readonly float[] s_RoughAngleTable = new float[13] { 0f, 15f, -15f, 30f, -30f, 45f, -45f, 60f, -60f, 75f, -75f, 90f, -90f };

		// Ghidra fill: Combat.CombatLocationLastBoss$$SetRoughPosStandard @ 0x7101eb2530
		private void SetRoughPosStandard(int tryCount)
		{
			if ((uint)tryCount > 12)
			{
				IsCalculated = false;
				return;
			}

			FXZ atkPos = Record.GameStatus[0].WorldPos;
			Vector2 toBoss = new Vector2(m_BossCenter.x - atkPos.x, m_BossCenter.z - atkPos.z);
			float angle = s_RoughAngleTable[tryCount] + Vector2.SignedAngle(toBoss, Vector2.up);
			Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
			float dist = m_BossSize + m_BattleDist;
			OutPos[0] = (m_BossCenter - dir * dist).ToXHZ();
			if (IsFlying[0] && Record.CombatStyle.Any(CombatStyle.ChainGuard))
			{
				OutPos[0].y = GetHeightForFly(OutPos[0], 0.5f, false);
				SetFlying[0] = true;
			}

			if (IsStandable(0, false))
			{
				IsCalculated = true;
				return;
			}

			IsCalculated = false;
		}

		protected override void SetBattlePatern(int pattern)
		{
			Vector3 dir = new Vector3(OutPos[0].x - m_BossCenter.x, 0f, OutPos[0].z - m_BossCenter.z);
			dir.Normalize();
			if (pattern > 0)
			{
				Vector3 side = Quaternion.Euler(0f, 90f, 0f) * dir;
				float offset = 0f;
				if (pattern - 1U < 2)
				{
					offset = 1.5f;
				}

				if (pattern > 2)
				{
					IsCalculated = false;
					return;
				}

				OutPos[0] += offset * side;
			}

			for (int i = 6; i > 0; i--)
			{
				if (!Physics.CheckSphere(OutPos[0], 0.3f, Layer.Mask.Objects | Layer.Mask.Border))
				{
					AboidStep(0, 0.2f);
					if (!m_IsCrossCut && 4f < Mathf.Abs(OutPos[0].y - m_BossCenter.y))
					{
						break;
					}

					IsCalculated = true;
					return;
				}

				OutPos[0] -= dir;
				if (!IsFlying[0])
				{
					OutPos[0] = OutPos[0].ToXHZ();
				}
			}

			IsCalculated = false;
		}

		protected override void CalcLocation()
		{
			Vector3 dir = new Vector3(m_BossCenter.x - OutPos[0].x, 0f, m_BossCenter.z - OutPos[0].z);
			float dist = dir.magnitude;
			dir.Normalize();
			OutPos[1] = (m_BossCenter - dir * m_BossSize).ToXHZ();
			bool failed = false;
			if (Record.CombatStyle.Any(CombatStyle.Brawl))
			{
				float checkDist = dist - m_BossSize;
				if (GetDist2Wall(0, dir, checkDist) < checkDist)
				{
					failed = true;
				}
				else if (GetDist2Cliff(0, dir, checkDist) < checkDist)
				{
					failed = true;
				}
			}
			else if (!m_IsCrossCut && !IsShootable())
			{
				failed = true;
			}

			if (!failed)
			{
				if (m_IsCrossCut)
				{
					return;
				}

				if (CheckCameraSpace(0, -5f, 6f))
				{
					return;
				}
			}

			IsCalculated = false;
		}
	}
}
