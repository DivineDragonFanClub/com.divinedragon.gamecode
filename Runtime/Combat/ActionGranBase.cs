using UnityEngine;

namespace Combat
{
	internal abstract class ActionGranBase : ActionDisposerHolder
	{
		protected enum MoveAct
		{
			Waiting,
			Running,
			Backstep,
			Warp
		}

		protected const float AttackLineBehind = 2f;
		protected const float DamageLineBehind = 2f;
		protected const float BackstepDistance = 3.5f;
		protected bool IsSkyLandCombat { get; }
		protected MoveAct moveAct { get; private set; }

		private FXZ warpedGoal;

		public ActionGranBase(Character ghr) : base(ghr)
		{
			IsSkyLandCombat = isskyland();
		}

		private static bool isskyland()
		{
			CombatWorld instance = CombatWorld.Instance;
			if (!(instance == null))
			{
				Character[] characters = instance.Characters;
				Character first = characters[0];
				if (!(first == null))
				{
					Character second = characters[1];
					if (second)
					{
						return first.GroundLevel != second.GroundLevel;
					}
				}
			}

			return false;
		}

		protected float MoveTo(FXZ goal)
		{
			FXZ pos = CP.Pos2D;
			float sqrDistance = FXZ.SqrDistance(pos, goal);
			if (!(sqrDistance < 0.64000005f))
			{
				if (!IsSkyLandCombat)
				{
					FXZ toGoal = FXZ.AtoB(pos, goal);
					FXZ dir = CP.Dir2D;
					float dot = FXZ.Dot(toGoal, dir);
					if (!(dot > 0.71f))
					{
						if (!(sqrDistance > 16f))
						{
							CP.Turn.TurnToDir(CP.DirToEnemy2D);
							float duration = CP.Prefetched[0x7a0e730a].BackwardCancel(0f);
							CP.Move.JumpTo(goal, duration, false);
							CP.Play(0x7a0e730a);
							moveAct = MoveAct.Backstep;
							return 0f - duration;
						}
					}
					else if (!(sqrDistance > 36f))
					{
						CP.Turn.TurnToDir(toGoal);
						CP.Move.RunTo(goal);
						moveAct = MoveAct.Running;
						return CP.Move.CalcTimeToArrive(Mathf.Sqrt(sqrDistance), false);
					}
				}

				return Warp(goal);
			}

			moveAct = MoveAct.Waiting;
			return 0f;
		}

		protected float RunTo(FXZ goal)
		{
			FXZ pos = CP.Pos2D;
			float sqrDistance = FXZ.SqrDistance(pos, goal);
			FXZ dir = FXZ.AtoB(pos, goal);
			CP.Turn.TurnToDir(dir);
			CP.Move.RunTo(goal);
			moveAct = MoveAct.Running;
			return CP.Move.CalcTimeToArrive(Mathf.Sqrt(sqrDistance), false);
		}

		private float Warp(FXZ goal)
		{
			moveAct = MoveAct.Warp;
			CP.Aura.Disappear(0f, false);
			warpedGoal = goal;
			return 0f;
		}

		protected void MoveEnd()
		{
			if (moveAct == MoveAct.Warp)
			{
				CP.AdjustGroundLevelTo(0);
				CP.transform.position = CP.ToXHZ(warpedGoal);
				CP.Aura.Appear(false);
			}
			else if (moveAct == MoveAct.Running)
			{
				CP.Move.Stop();
			}

			moveAct = MoveAct.Waiting;
		}

		protected int GetEvasionHash()
		{
			if (CP.Master.IsLeftInScreenSpace)
			{
				return -1648992755;
			}

			return 1740202862;
		}

		protected static TR CalcAttackTR(Character ghr)
		{
			bool masterLauncher = ghr.Master.Launcher;
			bool selfLauncher = ghr.Launcher;
			if (masterLauncher && selfLauncher)
			{
				return CalcAttackFFTR(ghr);
			}

			if (masterLauncher || !selfLauncher)
			{
				return CalcAttackNNTR(ghr);
			}

			return CalcAttackNFTR(ghr);
		}

		private static TR CalcAttackNNTR(Character ghr)
		{
			FXZ masterPos = ghr.Master.Pos2D;
			Vector3 playEnd = ghr.Enemy.PlayEndWorldPos;
			Vector3 playEndXHZ = ghr.Enemy.ToXHZ(playEnd);
			Vector3 goal = new Vector3(playEnd.x, playEndXHZ.y, playEnd.z);
			Vector3 start = ghr.Enemy.transform.position;
			Vector3 clamped = CharacterJump.ClampToBorder(start, goal, false);
			FXZ enpos = clamped;
			FXZ behind = GranUtility.CalcBehindAttackLine4(ghr, masterPos, enpos, 1f, 50f, 2f);
			Vector3 position = behind;
			FXZ enposAgain = clamped;
			Vector3 forward = FXZ.AtoB(behind, enposAgain);
			TR tr = new TR(position, forward);
			tr.position.y = ghr.Enemy.ToXHZ(clamped).y;
			return tr;
		}

		private static TR CalcAttackNFTR(Character ghr)
		{
			FXZ masterPos = ghr.Master.Pos2D;
			FXZ enpos = ghr.Enemy.PlayEndWorldPos;
			FXZ behind = GranUtility.CalcBehindAttackLine4(ghr, masterPos, enpos, 0.85f, 50f, 2f);
			Vector3 position = behind;
			Vector3 forward = FXZ.AtoB(behind, enpos);
			TR tr = new TR(position, forward);
			Vector3 enemyPos = enpos;
			tr.position.y = ghr.Enemy.ToXHZ(enemyPos).y;
			return tr;
		}

		private static TR CalcAttackFFTR(Character ghr)
		{
			TR tr = CalcDamageTR(ghr);
			CombatWorld instance = CombatWorld.Instance;
			if (instance)
			{
				Phase phase = instance.Record.CurrentPhase;
				if (phase != null)
				{
					Character master = ghr.Master;
					int hash = phase.AttackHash;
					if (RuntimeAnimUtil.IsAttack(hash))
					{
						PrefetchedSignal signal = master.Prefetched[hash];
						float farRange = Mathf.Abs(signal.AttackFarRange);
						float dist = master.DistToEnemy2D;
						if (farRange < dist)
						{
							FXZ offset = (dist - farRange) * master.DirToEnemy2D;
							tr.position = tr.position + offset;
						}
					}
				}
			}

			return tr;
		}

		protected static TR CalcDamageTR(Character ghr)
		{
			FXZ behind = GranUtility.CalcBehindAttackLine3(ghr, 0f, 80f, 2f);
			FXZ toEnemy = FXZ.AtoB(behind, ghr.Enemy.Pos2D);
			Vector3 position = behind;
			Vector3 forward = toEnemy;
			TR tr = new TR(position, forward);
			tr.position = ghr.ToXHZ(tr.position);
			return tr;
		}
	}
}
