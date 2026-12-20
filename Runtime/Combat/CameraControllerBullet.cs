using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerBullet : BaseCameraController
	{
		private enum State
		{
			Ready,
			BeforeShoot,
			Shooting,
			AfterShoot
		}

		private State ShootState { get; set; }
		private LaunchBehaviour Lancher { get; set; }

		[Header("開始直後の前のキャラのCenterからFollowへのベクトル")]
		public Vector3 StartVector;
		[Header("発射直前のキャラのCenterからFollowへのベクトル")]
		public Vector3 HoldVector;
		[Header("投擲物からFollowへのベクトル")]
		public Vector3 BulletVector;
		[Range(0f, 1f)]
		[Header("命中後のカメラの慣性の強さ (数字が小さいほど早く止まる)")]
		public float SpeedBrake;
		private Vector3 m_LastSpeed;
		internal override (Vector3, Vector3) GetPositionInfo()
		{
			CheckState();
			State state = ShootState;
			if (state == State.BeforeShoot)
			{
				return GetPositionBeforeShoot();
			}

			if (state == State.Shooting)
			{
				return GetPositionShooting();
			}

			if (state == State.AfterShoot)
			{
				return GetPositionAfterShoot();
			}

			return GetPositionReady();
		}

		private void CheckState()
		{
			State state = ShootState;
			switch (state)
			{
				case State.Ready:
				{
					state = State.Ready;
					if (PosData.CharaArray != null)
					{
						if (PosData.CharaArray[0])
						{
							if (!PosData.CharaArray[0].IsSetupDone)
							{
								state = State.Ready;
							}
							else
							{
								AnimatorStateInfo animatorStateInfo = PosData.CharaArray[0].GetAnimatorStateInfo();
								if (RuntimeAnimUtil.IsAttack(animatorStateInfo.fullPathHash))
								{
									LaunchBehaviour launcher = PosData.CharaArray[0].Launcher;
									Lancher = launcher?.GetComponent<LaunchBehaviour>();
									state = State.BeforeShoot;
								}
							}
						}
					}

					break;
				}

				case State.BeforeShoot:
				{
					GameObject weapon = Lancher?.WeaponInstance;
					if (weapon != null)
					{
						Vector3 diff = PosData.GetCenter(0) - Lancher.WeaponInstance.transform.position;
						if (diff.sqrMagnitude < 9f)
						{
							state = State.Shooting;
						}
						else
						{
							MoveQuick = true;
						}
					}

					break;
				}

				case State.Shooting:
				{
					GameObject weapon = Lancher?.WeaponInstance;
					if (weapon == null || Lancher.WorldHitTime - CombatTimespace.Time < 0f)
					{
						state = State.AfterShoot;
						m_LastSpeed.y = 0f;
					}

					break;
				}
			}

			if (state != ShootState)
			{
				ShootState = state;
			}
		}

		private (Vector3, Vector3) GetPosition()
		{
			State state = ShootState;
			if (state == State.BeforeShoot)
			{
				return GetPositionBeforeShoot();
			}

			if (state == State.Shooting)
			{
				return GetPositionShooting();
			}

			if (state == State.AfterShoot)
			{
				return GetPositionAfterShoot();
			}

			return GetPositionReady();
		}

		private (Vector3, Vector3) GetPositionReady()
		{
			Vector3 center = PosData.GetCenter(0);
			Vector3 offset = GetCombatVector(StartVector);
			return (center + offset, PosData.GetCenter(1));
		}

		private (Vector3, Vector3) GetPositionBeforeShoot()
		{
			Vector3 joint = PosData.GetJointPos(0, CameraPositionData.TargetJoint.NeckJnt);
			Vector3 offset = GetCombatVector(HoldVector);
			return (joint + offset, PosData.GetCenter(1));
		}

		private (Vector3, Vector3) GetPositionShooting()
		{
			Vector3 center = PosData.GetCenter(1);
			Vector3 position = Lancher.WeaponInstance.transform.position;
			Vector3 offset = GetCombatVector(BulletVector);
			Vector3 follow = BaseFollow;
			m_LastSpeed = new Vector3(position.x + offset.x - follow.x, position.y + offset.y - follow.y, position.z + offset.z - follow.z);
			return (new Vector3(position.x + offset.x, position.y + offset.y, position.z + offset.z), center);
		}

		private (Vector3, Vector3) GetPositionAfterShoot()
		{
			Vector3 center = PosData.GetCenter(1);
			float timeScale = CombatWorld.Instance.Timespace.FinalTimeScale;
			if (0.9f < timeScale)
			{
				m_LastSpeed *= SpeedBrake;
			}

			Vector3 speed = m_LastSpeed * Mathf.Pow(timeScale, 4f);
			float speedSqr = speed.sqrMagnitude;
			Vector3 diff = center - BaseFollow;
			if (diff.sqrMagnitude / 0.49f < speedSqr)
			{
				speed = new Vector3((center.x - BaseFollow.x) * 0.7f, 0f, (center.z - BaseFollow.z) * 0.7f);
				m_LastSpeed *= SpeedBrake;
			}

			return (BaseFollow + speed, center);
		}

		private Vector3 GetCombatVector(Vector3 lookAtVector)
		{
			Vector3 normal = PosData.BattleNormalVector;
			Vector3 up = Vector3.up;
			return new Vector3(lookAtVector.x * normal.x + lookAtVector.y * up.x - lookAtVector.z * normal.z, lookAtVector.x * normal.y + lookAtVector.y * up.y + lookAtVector.z * 0f, lookAtVector.x * normal.z + lookAtVector.y * up.z + lookAtVector.z * normal.x);
		}

		public override void Activate()
		{
			ShootState = Lancher == null ? State.Ready : State.BeforeShoot;
			MoveQuick = true;
		}

		public override int[] GetCameraTargets()
		{
			return new int[2]
			{
				0,
				1
			};
		}

		public CameraControllerBullet()
		{
		}
	}
}
