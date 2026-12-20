using System;
using App;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerSolo : BaseCameraController
	{
		[Header("ターゲットからの距離")]
		public float Distance;
		[Header("ターゲットとなるSide")]
		public int TargetSide;
		[Header("Followの基点")]
		public CameraPositionData.TargetJoint FollowJoint;
		[Header("基点からFollowへのベクトル")]
		public Vector3 FollowVector;
		[Header("基点からFollowへのベクトル(地上大型竜)")]
		public Vector3 FollowVectorBigDragonLeg;
		[Header("基点からFollowへのベクトル(空中大型竜)")]
		public Vector3 FollowVectorBigDragonFly;
		[Header("LookAtの基点")]
		public CameraPositionData.TargetJoint LookAtJoint;
		[Header("基点からLookAtへのベクトル")]
		public Vector3 LookAtVector;
		[Header("基点からLookAtへのベクトル(地上大型竜)")]
		public Vector3 LookAtVectorBigDragonLeg;
		[Header("基点からLookAtへのベクトル(空中大型竜)")]
		public Vector3 LookAtVectorBigDragonFly;
		[Header("LookAtLoc と Center が上下に大きくズレるとき、LookAt を追いかけるか？")]
		public bool LookCenterAndLookAt;
		[Header("めり込んだら別カメラにする")]
		public bool UnusableCheck;
		private bool m_IsCameraInverse;
		private bool m_IsSideInverse;
		private int CameraTarget
		{
			get
			{
				int i = TargetSide;
				if (m_IsSideInverse)
				{
					i = Side.IsEnemySide(i) ? TargetSide - 1 : TargetSide + 1;
				}

				return i;
			}
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			int cameraTarget = CameraTarget;
			if (Side.IsChainAtk(cameraTarget) && CombatWorld.Instance != null)
			{
				bool isEnemyAttack = CombatWorld.Instance.Record.IsEnemyAttack;
				if (isEnemyAttack != Side.IsEnemySide(cameraTarget))
				{
					cameraTarget = Side.ToMaster(cameraTarget);
				}
			}

			Vector3 followPos = PosData.GetJointPos(cameraTarget, FollowJoint);
			Vector3 lookAtPos = PosData.GetJointPos(cameraTarget, LookAtJoint);
			CharacterBuilder builder = null;
			CombatWorld world = CombatWorld.Instance;
			if ((object)world != null)
			{
				Character character = world.Characters[cameraTarget];
				if ((object)character != null)
				{
					builder = character.Builder;
				}
			}

			bool isBigDragon = false;
			if (builder != null && builder.Appearance != null && builder.Appearance.IsBigDragon)
			{
				isBigDragon = cameraTarget >= 2 || !PosData.IsBeforeDragonChange[cameraTarget];
			}

			if (LookCenterAndLookAt && FollowJoint == CameraPositionData.TargetJoint.Center && PosData.CharaArray != null)
			{
				if (PosData.CharaArray[cameraTarget] != null && PosData.CharaArray[cameraTarget].IsSetupDone)
				{
					float diff = PosData.GetJointPos(cameraTarget, CameraPositionData.TargetJoint.LookAtLocHuman).y - followPos.y + -0.2f;
					if (diff > 0f)
					{
						float k = isBigDragon ? 3f : 1.5f;
						float d = isBigDragon ? 9f : 2.25f;
						diff = Mathf.Min(diff, k * diff * diff / d + 0f);
						followPos += diff * Vector3.up;
						lookAtPos += diff * Vector3.up;
					}
				}
			}

			Vector3 followVector = FollowVector;
			Vector3 lookAtVector = LookAtVector;
			if (isBigDragon)
			{
				if (builder.Appearance.IsFlying || builder.Appearance[10].Name.StartsWith("Ent"))
				{
					followVector = FollowVectorBigDragonFly;
					lookAtVector = LookAtVectorBigDragonFly;
				}
				else
				{
					followVector = FollowVectorBigDragonLeg;
					lookAtVector = LookAtVectorBigDragonLeg;
				}
			}

			followPos += GetCombatVector(followVector);
			lookAtPos += GetCombatVector(lookAtVector);
			CameraBoundingBox boundingBox = new CameraBoundingBox(followPos, lookAtPos, 1f);
			boundingBox.Append(lookAtPos, Distance);
			boundingBox.CreateBox();
			float nearestDistance = boundingBox.GetNearestDistance(Kaneko.GetFov(VCam));
			float distance = nearestDistance;
			if (Side.IsChain(cameraTarget))
			{
				Character master = null;
				if ((object)CombatWorld.Instance != null)
				{
					master = CombatWorld.Instance.Characters[Side.ToMaster(cameraTarget)];
				}

				if (master.Builder.Appearance.IsRide)
				{
					distance = nearestDistance + 1.5f;
				}
			}

			if ((lookAtPos - followPos).sqrMagnitude < distance * distance)
			{
				followPos = lookAtPos - distance * (lookAtPos - followPos).normalized;
			}

			return (followPos, lookAtPos);
		}

		private Vector3 GetCombatVector(Vector3 vec)
		{
			return vec.x * PosData.BattleNormalVector * (m_IsCameraInverse ? -1f : 1f) + vec.y * Vector3.up + vec.z * PosData.BattleVector * (m_IsSideInverse ? -1f : 1f);
		}

		public override void CheckUsable(bool isRoutine)
		{
			IsUsable = true;
			if (UnusableCheck && !(SingletonMonoBehaviour<CameraManager>.Instance.TransitionProgress < ViewMode.ModeThreshold))
			{
				if (!IsActiveVCam)
				{
					MoveQuick = true;
					UpdatePosition();
				}

				if (CheckObstacle(CameraTarget, false, 2f))
				{
					IsUsable = false;
				}
			}
		}

		public override (bool, bool) GetInverse()
		{
			return (m_IsSideInverse, m_IsCameraInverse);
		}

		public override void SetInverse(bool invSide, bool invCamera)
		{
			if (m_IsSideInverse != invSide || m_IsCameraInverse != invCamera)
			{
				MoveQuick = true;
			}

			m_IsSideInverse = invSide;
			m_IsCameraInverse = invCamera;
		}

		public override void Activate()
		{
			MoveQuick = true;
		}

		public override void Deactivate()
		{
			m_IsCameraInverse = false;
			m_IsSideInverse = false;
		}

		public override int[] GetCameraTargets()
		{
			return new int[1]
			{
				CameraTarget
			};
		}

		public CameraControllerSolo()
		{
		}
	}
}
