using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerUnitDetail : BaseCameraController
	{
		[Header("近づくときのカメラの速さ")]
		public float SpeedDistance;
		[Header("カメラ横回転速度")]
		public float SpeedRotate;
		[Header("カメラ横回転加速度")]
		public float AccelRotate;
		[Header("カメラ横回転減速度")]
		public float BrakeRotate;
		[Header("注視点を紋章士に切り替える速度")]
		public float TargetEmblemSpeed;
		[Header("紋章士が居るときに紋章士を透過する距離 (通常)")]
		public float DistanceEmblemHideNormal;
		[Header("紋章士が居るときに紋章士を透過する距離 (シグルド)")]
		public float DistanceEmblemHideSigurd;
		[Header("飛行 x 紋章士のときに紋章士を上下させるか？")]
		public bool FlyingEmblemUpDown;
		[Header("オート回転する速度")]
		public float AutoSpeed;
		[Header("デフォルトのカメラ位置インデックス")]
		public int DefaultCameraPosIndex;
		[Header("カメラ位置情報配列 (順不同)")]
		public UnitDetailCameraPosition[] CameraPos;
		private float m_Front;
		private float m_Direction;
		public float Distance { get; set; }

		private float m_LastRotateSpeed;
		private bool m_AutoRotate;
		private float m_EmblemAlpha;
		private float m_EmblemAlphaStep;
		private bool m_LookEmblem;
		private float m_LookEmblemRate;
		private bool IsJointLoaded
		{
			get
			{
				if (PosData.JointList == null)
				{
					return false;
				}

				foreach (UnitDetailCameraPosition position in CameraPos)
				{
					if (position.Target != CameraPositionData.TargetJoint.Center && PosData.GetJoint(0, position.Target) == null)
					{
						return false;
					}
				}

				return true;
			}
		}

		public override void Activate()
		{
			string name = PosData.CharaArray[0].name;
			int side = Side.FromName(name);
			float angle = App.GameParam.GetFloat(Side.IsEnemySide(side) ? "ユニット詳細:敵キャラカメラ角度" : "ユニット詳細:自キャラカメラ角度");
			Vector3 forward = PosData.CharaArray[0].transform.forward;
			if (Chara.CharacterViewer.Instance != null)
			{
				forward = Vector3.right;
			}

			Vector3 direction = Quaternion.Euler(0f, angle, 0f) * -forward;
			float signed = Vector3.SignedAngle(Vector3.forward, direction, Vector3.up);
			m_Front = signed - angle;
			m_Direction = signed;
			Distance = CameraPos[DefaultCameraPosIndex].Distance;
			m_AutoRotate = true;
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			float stickX = App.Pad.GetStickRX();
			float stickY = App.Pad.GetStickRY();
			if (stickX != 0f || stickY != 0f)
			{
				m_AutoRotate = false;
			}

			App.GameConfig config = App.GameConfig.Instance;
			if (config != null)
			{
				if (config.BattleCameraReverseHorizontal)
				{
					stickX = -stickX;
				}

				if (config.BattleCameraReverseVertical)
				{
					stickY = -stickY;
				}
			}

			float rotateSpeed = stickX * SpeedRotate;
			if (m_AutoRotate)
			{
				rotateSpeed += AutoSpeed;
			}

			float lastRotateSpeed = m_LastRotateSpeed;
			float lowerSpeed = lastRotateSpeed > 0f ? BrakeRotate : AccelRotate;
			float upperSpeed = lastRotateSpeed > 0f ? AccelRotate : BrakeRotate;
			m_LastRotateSpeed = Mathf.Clamp(rotateSpeed, lastRotateSpeed - lowerSpeed, lastRotateSpeed + upperSpeed);
			m_Direction += m_LastRotateSpeed;
			if (0f < TargetEmblemSpeed)
			{
				if (App.Pad.IsTrigger(App.Pad.Y))
				{
					m_LookEmblem = !m_LookEmblem;
				}

				m_LookEmblemRate = Mathf.MoveTowards(m_LookEmblemRate, m_LookEmblem ? 1f : 0f, TargetEmblemSpeed);
			}

			if (IsJointLoaded)
			{
				Distance += stickY * SpeedDistance;
				float maxDistance = 0f;
				float minDistance = 1000f;
				foreach (UnitDetailCameraPosition position in CameraPos)
				{
					maxDistance = Mathf.Max(maxDistance, position.Distance);
					minDistance = Mathf.Min(minDistance, position.Distance);
				}

				Distance = Mathf.Clamp(Distance, minDistance, maxDistance);
			}

			return GetPositionImpl();
		}

		private (Vector3, Vector3) GetStartPosition()
		{
			UnitDetailCameraPosition position = CameraPos[DefaultCameraPosIndex];
			Vector3 center = PosData.GetCenter(0);
			Vector3 up = Vector3.up;
			float lookAtX = center.x + up.x * position.LookatHeightFix;
			float lookAtY = center.y + up.y * position.LookatHeightFix;
			float lookAtZ = center.z + up.z * position.LookatHeightFix;
			Vector3 back = Quaternion.Euler(0f, m_Direction, 0f) * Vector3.back;
			float distance = position.Distance;
			Vector3 followUp = Vector3.up;
			float followHeightFix = position.FollowHeightFix;
			VCam.m_Lens.FieldOfView = position.CameraFov;
			Vector3 side = (Quaternion.Euler(0f, -90f, 0f) * new Vector3(BaseLookAt.x - BaseFollow.x, BaseLookAt.y - BaseFollow.y, BaseLookAt.z - BaseFollow.z)).normalized;
			float sideSlipSize = position.SideSlipSize;
			float sideX = side.x * sideSlipSize;
			float sideY = side.y * sideSlipSize;
			float sideZ = side.z * sideSlipSize;
			Vector3 followPos;
			followPos.x = lookAtX + back.x * distance + followUp.x * followHeightFix + sideX;
			followPos.y = lookAtY + back.y * distance + followUp.y * followHeightFix + sideY;
			followPos.z = lookAtZ + back.z * distance + followUp.z * followHeightFix + sideZ;
			Vector3 lookAtPos;
			lookAtPos.x = lookAtX + sideX;
			lookAtPos.y = lookAtY + sideY;
			lookAtPos.z = lookAtZ + sideZ;
			return new ValueTuple<Vector3, Vector3>(followPos, lookAtPos);
		}

		private (Vector3, Vector3) GetPositionImpl(int tryCount = 0)
		{
			Vector3 back = Quaternion.Euler(0f, m_Direction, 0f) * Vector3.back;
			AnimationCurve followX = new AnimationCurve();
			AnimationCurve followY = new AnimationCurve();
			AnimationCurve followZ = new AnimationCurve();
			AnimationCurve lookAtX = new AnimationCurve();
			AnimationCurve lookAtY = new AnimationCurve();
			AnimationCurve lookAtZ = new AnimationCurve();
			AnimationCurve fovCurve = new AnimationCurve();
			AnimationCurve sideSlipCurve = new AnimationCurve();
			AnimationCurve emblemHeightCurve = new AnimationCurve();
			Transform rig = null;
			if (PosData.CharaArray[2] != null)
			{
				foreach (Transform child in PosData.CharaArray[2].transform)
				{
					if (child.name.StartsWith("uRig"))
					{
						rig = child;
						child.localPosition = Vector3.zero;
						break;
					}
				}
			}

			bool hasEmblem = PosData.CharaArray[2] != null;
			bool masterRide = PosData.CharaArray[0].Builder.Appearance.IsRide;
			Vector3 masterCenter = PosData.GetCenter(0);
			Vector3 emblemCenter = PosData.GetCenter(2);
			foreach (UnitDetailCameraPosition position in CameraPos)
			{
				float y = PosData.GetJointPos(0, position.Target).y;
				float x = masterCenter.x;
				float z = masterCenter.z;
				if (position.Center == UnitDetailCameraPosition.CenterType.MasterTarget)
				{
					Vector3 jointPos = PosData.GetJointPos(0, position.Target);
					z = jointPos.z;
					x = jointPos.x;
				}

				if (hasEmblem)
				{
					if (position.Center == UnitDetailCameraPosition.CenterType.EmblemCenter)
					{
						float rate = Mathf.Clamp01(m_LookEmblemRate);
						x = masterCenter.x + (emblemCenter.x - masterCenter.x) * rate;
						z = masterCenter.z + (emblemCenter.z - masterCenter.z) * rate;
					}

					if (position.Center == UnitDetailCameraPosition.CenterType.EmblemCenter || position.Center == UnitDetailCameraPosition.CenterType.EmblemHeight)
					{
						y = Mathf.Lerp(y, PosData.GetJointPos(2, position.Target).y, m_LookEmblemRate);
					}

					if (position.Center == UnitDetailCameraPosition.CenterType.Midpoint)
					{
						y = (y + PosData.GetJointPos(2, position.Target).y) * 0.5f;
						x = (masterCenter.x + emblemCenter.x) * 0.5f;
						z = (masterCenter.z + emblemCenter.z) * 0.5f;
					}
				}

				followX.AddKey(position.Distance, x + back.x * Distance);
				followY.AddKey(position.Distance, y + position.FollowHeightFix);
				followZ.AddKey(position.Distance, z + back.z * Distance);
				lookAtX.AddKey(position.Distance, x);
				lookAtY.AddKey(position.Distance, y + position.LookatHeightFix);
				lookAtZ.AddKey(position.Distance, z);
				fovCurve.AddKey(position.Distance, position.CameraFov);
				sideSlipCurve.AddKey(position.Distance, position.SideSlipSize);
				float emblemHeight = 0f;
				if (FlyingEmblemUpDown && PosData.CharaArray[2] != null && PosData.CharaArray[0].Builder.IsFlying)
				{
					emblemHeight = (PosData.GetCenter(2).y - PosData.GetCenter(0).y) - (PosData.GetJointPos(2, position.Target).y - PosData.GetJointPos(0, position.Target).y);
				}

				emblemHeightCurve.AddKey(position.Distance, emblemHeight);
			}

			BaseFollow = new Vector3(followX.Evaluate(Distance), followY.Evaluate(Distance), followZ.Evaluate(Distance));
			BaseLookAt = new Vector3(lookAtX.Evaluate(Distance), lookAtY.Evaluate(Distance), lookAtZ.Evaluate(Distance));
			float fov = fovCurve.Evaluate(Distance);
			float sideSlip = sideSlipCurve.Evaluate(Distance);
			if (rig != null)
			{
				rig.localPosition = Vector3.up * emblemHeightCurve.Evaluate(Distance);
			}

			VCam.m_Lens.FieldOfView = fov;
			Vector3 follow = BaseFollow;
			bool blocked = Physics.CheckSphere(follow, 0.25f, LayerMask.GetMask(new string[1] { "Ignore Raycast" }));
			if (tryCount < 100 && blocked)
			{
				float angle = Mathf.Repeat(m_Direction - m_Front, 360f);
				m_LastRotateSpeed = 0f;
				m_Direction += angle < 180f ? -0.25f : 0.25f;
				return GetPositionImpl(tryCount + 1);
			}

			SSS = sideSlip;
			if (PosData.CharaArray != null && PosData.CharaArray[2] != null)
			{
				Character emblem = PosData.CharaArray[2];
				if (emblem.IsSetupDone)
				{
					if (m_EmblemAlpha < 0f && emblem.DitherFade.GetAlpha() == 1f)
					{
						m_EmblemAlpha = 0f;
					}

					if (m_EmblemAlpha >= 0f)
					{
						FXZ offset = emblem.Pos2D - (FXZ)BaseFollow;
						float sqrDistance = offset.sqrMagnitude;
						float hideDistance = PosData.CharaArray[2].Builder.Appearance.IsRide ? DistanceEmblemHideSigurd : DistanceEmblemHideNormal;
						m_EmblemAlpha = Mathf.MoveTowards(m_EmblemAlpha, sqrDistance < hideDistance * hideDistance ? 0f : 1f, m_EmblemAlphaStep);
						emblem.DitherFade.SetFadeAlpha(m_EmblemAlpha);
						if (m_EmblemAlpha >= 1f)
						{
							m_EmblemAlphaStep = 0.25f;
						}
					}
				}
			}

			return (BaseFollow, BaseLookAt);
		}

		public override int[] GetCameraTargets()
		{
			return new int[1];
		}

		public CameraControllerUnitDetail()
		{
			m_EmblemAlpha = -1f;
			m_EmblemAlphaStep = 0.066f;
		}
	}
}
