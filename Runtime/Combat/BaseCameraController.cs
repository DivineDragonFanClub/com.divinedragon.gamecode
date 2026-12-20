using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public abstract class BaseCameraController : MonoBehaviour
	{
		public CinemachineVirtualCamera VCam { get; set; }
		public Transform Follow { get; set; }
		public Transform LookAt { get; set; }
		internal Vector3 BaseFollow { get; set; }
		internal Vector3 BaseLookAt { get; set; }

		[Header("見上げる角度(マイナスなら見下ろす)")]
		public float LookupDegree;
		[Header("三脚の高さ(地面とカメラの最低距離)")]
		public float TripodHeight;
		[Header("カメラの移動速度")]
		[Tooltip("横軸が距離、縦軸が速さとなっていて、ベストな位置に近いときに遅く、遠いときに速くできる\n設定範囲外なら最大値が速度になる")]
		public AnimationCurve MoveSpeedCurve;
		[Header("カメラのターゲット追跡速度")]
		[Tooltip("横軸が距離、縦軸が速さとなっていて、ベストな位置に近いときに遅く、遠いときに速くできる\n設定範囲外なら最大値が速度になる")]
		public AnimationCurve ChaseSpeedCurve;
		[Header("振動有りか")]
		public bool IsShakable;
		[Header("コントローラーで操作可能か")]
		public bool Controlable;
		[Header("紋章士がいる場合にどれだけカメラを後ろに下げるか")]
		public float CameraBackByEmblem;
		[Header("カメラ位置を調整させない")]
		public bool ImmobileCamera;
		public bool IsUsable { get; protected set; }
		public List<CameraPosition> Positions { get; set; }
		public float SSS { get; set; }
		public bool MoveQuick { get; set; }
		public CameraPositionData PosData { get; set; }
		public bool IsUpdated { get; set; }
		public float RotateByTransition { get; set; }
		protected CameraSwitch Switch { get; set; }
		protected CinemachineBrain VCamBrain { get; set; }
		internal CinemachineCollider Collider { get; private set; }

		internal abstract (Vector3, Vector3) GetPositionInfo();
		public virtual (bool, bool) GetInverse()
		{
			return (false, false);
		}

		public virtual void SetInverse(bool invSide, bool invCamera)
		{
		}

		public virtual bool IsActiveVCam
		{
			get
			{
				bool contains = Positions.Contains(default(CameraPosition));
				CameraPosition item = Switch.CurrentCamera;
				if (item == default(CameraPosition) && !contains)
				{
					BaseTransitionCameraController camera = (BaseTransitionCameraController)Switch[default(CameraPosition)];
					return camera.TargetCamera == this;
				}

				return Positions.Contains(item);
			}
		}

		private void Awake()
		{
			VCam = GetComponent<Cinemachine.CinemachineVirtualCamera>();
			if (VCam != null)
			{
				Follow = VCam.Follow;
				LookAt = VCam.LookAt;
				BaseFollow = Follow.position;
				BaseLookAt = LookAt.position;
			}

			Collider = GetComponent<Cinemachine.CinemachineCollider>();
		}

		public void Setup(CameraSwitch swt, CinemachineBrain brain)
		{
			Switch = swt;
			VCamBrain = brain;
		}

		private void LateUpdate()
		{
			Matrix4x4 shift = default(Matrix4x4);
			if (!(PosData == null) && PosData.IsInitialized && IsActiveVCam)
			{
				UpdatePosition(false);
				if (0f < SSS)
				{
					shift = Matrix4x4.TRS(Vector3.right * SSS, Quaternion.identity, Vector3.one);
					UnityEngine.Camera camera = Switch.MainCamera;
					Matrix4x4 projection = camera.projectionMatrix;
					camera.projectionMatrix = shift * projection;
				}
			}
		}

		public void UpdatePosition(bool force = false)
		{
			if (IsUpdated && !force)
			{
				return;
			}

			IsUpdated = true;
			(UnityEngine.Vector3 followPos, UnityEngine.Vector3 targetPos) = GetPositionInfo();
			UnityEngine.Vector3 direction = targetPos - followPos;
			float distance = direction.magnitude;
			if (distance != 0f)
			{
				UnityEngine.Quaternion rotation = UnityEngine.Quaternion.identity;
				if (Kaneko.IsNotZero(direction))
				{
					rotation = UnityEngine.Quaternion.LookRotation(direction, UnityEngine.Vector3.up) * UnityEngine.Quaternion.Euler(UnityEngine.Vector3.left * LookupDegree);
				}

				UnityEngine.Vector3 forward = rotation * UnityEngine.Vector3.forward;
				UnityEngine.Vector3 lookatPos = followPos + forward * distance;
				SetFollowLookupPos(followPos, lookatPos);
			}

			CheckUsable(true);
		}

		public virtual void Stabilize()
		{
			MoveQuick = true;
		}

		public virtual void CheckUsable(bool isRoutine)
		{
			IsUsable = true;
		}

		public virtual void Activate()
		{
		}

		public virtual void Deactivate()
		{
		}

		private void SetFollowLookupPos(Vector3 followPos, Vector3 lookatPos)
		{
			RaycastHit groundHit = default(RaycastHit);
			RaycastHit lineHit = default(RaycastHit);
			float offset = 0f;
			if (!MoveQuick)
			{
				offset += UnityEngine.Mathf.Max(0f, UnityEngine.Mathf.Abs(BaseLookAt.y - lookatPos.y) - 1f, UnityEngine.Mathf.Abs(BaseFollow.y - followPos.y) - 1f);
				BaseFollow = Vector3.MoveTowards(BaseFollow, followPos, GetCameraSpeed(MoveSpeedCurve, BaseFollow, followPos));
				BaseLookAt = Vector3.MoveTowards(BaseLookAt, lookatPos, GetCameraSpeed(ChaseSpeedCurve, BaseLookAt, lookatPos));
			}
			else
			{
				BaseFollow = followPos;
				BaseLookAt = lookatPos;
				offset = 0f;
				MoveQuick = false;
			}
			if (!ImmobileCamera)
			{
				Vector3 ground = BaseFollow.ToXHZ();
				float height = ground.y;
				App.GameUserData userData = App.GameUserData.Instance;
				string cid = userData?.Chapter?.Cid;
				if (cid == "CID_M011" || cid == "CID_E004")
				{
					if (Physics.Raycast(ground + Vector3.down, Vector3.down, out groundHit, 30f, Layer.Mask.Ground))
					{
						if (BaseLookAt.y < groundHit.point.y + (height - groundHit.point.y) * 0.5f)
						{
							height = groundHit.point.y;
						}
					}
				}
				height += TripodHeight;
				if (BaseFollow.y < height)
				{
					BaseFollow += Vector3.up * (height - BaseFollow.y);
				}
				if (!ImmobileCamera && 15f < BaseFollow.y - BaseLookAt.y)
				{
					IsUsable = false;
				}
			}
			Follow.transform.position = BaseFollow;
			LookAt.transform.position = BaseLookAt;
			if (RotateByTransition != 0f)
			{
				Quaternion rotation = Quaternion.Euler(0f, RotateByTransition, 0f);
				Vector3 rotated = rotation * (BaseFollow - BaseLookAt);
				Follow.transform.position = rotated + BaseLookAt;
				if (Positions.Contains(Switch.CurrentCamera))
				{
					RotateByTransition = UnityEngine.Mathf.MoveTowardsAngle(RotateByTransition, 0f, 0.05f);
				}
			}
			if (!ImmobileCamera)
			{
				int[] targets = GetCameraTargets();
				if (PosData.JointList != null && targets.Length > 2)
				{
					offset += UnityEngine.Mathf.Abs(PosData.GeTall(0) - PosData.GeTall(1));
				}
				Character[] charas = PosData.CharaArray;
				if (charas != null && targets.Length > 0)
				{
					bool anyRide = false;
					bool anyEmblem = false;
					for (int i = 0; i < targets.Length; i++)
					{
						int side = targets[i];
						if (!(charas[side] == null))
						{
							bool isRide = charas[side].Builder.Appearance.IsRide;
							int master = Side.ToMaster(side);
							int grandew = Side.ToGrandew(master);
							anyRide |= isRide;
							anyEmblem |= charas[grandew] != null;
						}
					}
					if (anyRide)
					{
						offset += 0.5f;
					}
					if (anyEmblem)
					{
						offset += CameraBackByEmblem;
					}
				}
				if (0f < offset)
				{
					Vector3 followWorld = Follow.transform.position;
					Vector3 lookWorld = LookAt.transform.position;
					Vector3 direction = (followWorld - lookWorld).normalized;
					Transform followTransform = Follow.transform;
					Vector3 current = followTransform.position;
					followTransform.position = new Vector3(offset * direction.x + current.x, offset * direction.y / 3f + current.y, offset * direction.z + current.z);
				}
			}
			if (Controlable)
			{
				CombatInput combatInput = CombatWorld.Instance?.Input;
				if (combatInput != null)
				{
					float distance = (BaseLookAt - BaseFollow).magnitude;
					Quaternion look = Quaternion.LookRotation(BaseLookAt - BaseFollow, Vector3.up);
					float panY = CombatWorld.Instance.Input.CameraPan.y;
					float panX = CombatWorld.Instance.Input.CameraPan.x;
					Vector3 pan = new Vector3(panY, panX, 0f);
					if (pan != Vector3.zero)
					{
						look = look * Quaternion.Euler(pan);
						LookAt.transform.position = BaseFollow + look * Vector3.forward * distance;
					}
				}
			}
			if (Physics.Linecast(Follow.transform.position, LookAt.transform.position, out lineHit, Layer.Mask.Ground) && 0.3f < lineHit.distance)
			{
				LookAt.transform.position = lineHit.point;
			}
		}

		private float FixHeight(Vector3 current, Vector3 nextPos, float delta)
		{
			if (nextPos.y - current.y > delta)
			{
				return current.y + delta;
			}

			return nextPos.y;
		}

		protected bool CheckCollision()
		{
			if (!IsActiveVCam)
			{
				MoveQuick = true;
				UpdatePosition(false);
			}

			if (Collider == null)
			{
				return false;
			}

			UnityEngine.Vector3 position = Follow.position;
			float radius = Collider.m_CameraRadius;
			int layerMask = Collider.m_CollideAgainst;
			return UnityEngine.Physics.CheckSphere(position, radius, layerMask);
		}

		protected bool CheckObstacle(int side = 0, bool checkEnemy = true, float noCheckRange = 0f, bool isDebug = false)
		{
			if (CheckObstacleImpl(side, noCheckRange, isDebug))
			{
				return true;
			}

			if (checkEnemy)
			{
				if (CheckObstacleImpl(Side.ToEnemy(side), noCheckRange, isDebug))
				{
					return true;
				}
			}

			return false;
		}

		private bool CheckObstacleImpl(int side, float noCheckRange, bool isDebug)
		{
			static bool LineCast(UnityEngine.Vector3 pos1, UnityEngine.Vector3 pos2)
			{
				if (UnityEngine.Physics.Linecast(pos1, pos2, Layer.Mask.Camera))
				{
					return true;
				}

				return UnityEngine.Physics.Linecast(pos2, pos1, Layer.Mask.Camera);
			}

			if (!PosData.IsInitialized)
			{
				return false;
			}

			UnityEngine.Matrix4x4 translate = UnityEngine.Matrix4x4.Translate(Follow.position);
			UnityEngine.Matrix4x4 rotate = UnityEngine.Matrix4x4.Rotate(UnityEngine.Quaternion.LookRotation(LookAt.position - Follow.position));
			UnityEngine.Matrix4x4 matrix = translate * rotate;
			UnityEngine.Matrix4x4 inverse = matrix.inverse;
			UnityEngine.Vector3 point = inverse.MultiplyPoint3x4(PosData.GetCenter(side));
			if (0f < noCheckRange)
			{
				float magnitude = UnityEngine.Mathf.Max(point.magnitude, noCheckRange);
				float scale = (magnitude - noCheckRange) / magnitude;
				point.x *= scale;
				point.y *= scale;
				point.z *= scale;
			}

			bool clear = true;
			for (int pitch = -3; pitch < 4; pitch += 6)
			{
				UnityEngine.Vector3 left = matrix.MultiplyPoint3x4(UnityEngine.Quaternion.Euler((float)pitch, -3f, 0f) * point);
				bool leftHit = LineCast(Follow.position, left);
				if (isDebug)
				{
					UnityEngine.Vector3 right = matrix.MultiplyPoint3x4(UnityEngine.Quaternion.Euler((float)pitch, 3f, 0f) * point);
					bool rightHit = LineCast(Follow.position, right);
					clear = clear & !leftHit & !rightHit;
				}
				else
				{
					if (leftHit)
					{
						return true;
					}

					if (!clear)
					{
						return true;
					}

					UnityEngine.Vector3 right = matrix.MultiplyPoint3x4(UnityEngine.Quaternion.Euler((float)pitch, 3f, 0f) * point);
					if (LineCast(Follow.position, right))
					{
						return true;
					}

					clear = true;
				}
			}

			return !clear;
		}

		public float DistanceToCamera(Vector3 pos)
		{
			UnityEngine.Matrix4x4 lookAt = UnityEngine.Matrix4x4.LookAt(BaseFollow, BaseLookAt, UnityEngine.Vector3.up);
			UnityEngine.Matrix4x4 inverse = lookAt.inverse;
			UnityEngine.Vector3 local = inverse.MultiplyPoint3x4(pos);
			UnityEngine.Vector3 flat = new UnityEngine.Vector3(local.x, 0f, local.z);
			float magnitude = flat.magnitude;
			float sign = UnityEngine.Mathf.Sign(local.z);
			return magnitude * sign;
		}

		private float GetCameraSpeed(AnimationCurve curve, Vector3 currentPos, Vector3 bestPos)
		{
			UnityEngine.Keyframe[] keys = curve.keys;
			float maxTime = keys[curve.keys.Length - 1].time;
			UnityEngine.Vector3 diff = currentPos - bestPos;
			float distance = UnityEngine.Mathf.Min(diff.magnitude, maxTime);
			return curve.Evaluate(distance);
		}

		public abstract int[] GetCameraTargets();
		protected BaseCameraController()
		{
			MoveQuick = true;
		}
	}
}
