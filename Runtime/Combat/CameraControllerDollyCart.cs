using System;
using Cinemachine;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerDollyCart : BaseCameraController
	{
		private enum State
		{
			OnDamage,
			OnApproach,
			OnAttack,
			End
		}

		[Header("反撃開始から完了までのフレーム数")]
		public int FrameCount;
		private float m_LastHeight = -100f;
		private State m_State;
		private CinemachineSmoothPath m_Path;
		private CinemachineDollyCart m_Cart;
		private void Start()
		{
			m_Path = transform.parent.GetComponentInChildren<CinemachineSmoothPath>();
			m_Cart = transform.parent.GetComponentInChildren<CinemachineDollyCart>();
		}

		internal override (Vector3, Vector3) GetPositionInfo()
		{
			m_Path.transform.position = base.PosData.GetCenter(0);
			m_Path.transform.forward = base.PosData.BattleVector;
			Vector3 position = m_Path.transform.position;
			if (m_State == State.OnAttack)
			{
				if (base.PosData.CharaArray[0].Phase.AttackSide == 1)
				{
					m_State = State.End;
				}
			}
			else if (m_State == State.OnApproach)
			{
				m_Cart.m_Position += m_Path.PathLength / (float)FrameCount;
				if (m_Path.PathLength <= m_Cart.m_Position)
				{
					m_Cart.m_Position = m_Path.PathLength;
					m_State = State.OnAttack;
				}
			}
			else if (m_State == State.OnDamage)
			{
				base.MoveQuick = true;
				if (m_LastHeight < 0f)
				{
					m_LastHeight = m_Path.transform.position.y;
				}

				Vector3 pathPosition = m_Path.transform.position;
				m_Path.transform.position = new Vector3(pathPosition.x, m_LastHeight, pathPosition.z);
				if (base.PosData.CharaArray[0].Phase.AttackSide == 0)
				{
					m_State = State.OnApproach;
				}
			}

			Vector3 cartPosition = m_Cart.transform.position;
			float cartDistance = m_Cart.m_Position;
			float pathLength = m_Path.PathLength;
			Transform head = null;
			CharacterJoint[] jointList = base.PosData.JointList;
			if (jointList != null && (object)jointList[0] != null)
			{
				head = jointList[0].c_head_loc;
			}

			Vector3 headPosition = head.position;
			Vector3 center = base.PosData.GetCenter(1);
			float rate = Mathf.Clamp01(cartDistance / pathLength);
			return (cartPosition, headPosition + rate * (center - headPosition));
		}

		public override void CheckUsable(bool isRoutine)
		{
			base.IsUsable = m_State != State.End;
		}

		public override void Activate()
		{
			m_Cart.m_Position = 0f;
			m_LastHeight = -100f;
			m_State = State.OnDamage;
		}

		public override int[] GetCameraTargets()
		{
			return new int[1];
		}

		public CameraControllerDollyCart()
		{
		}
	}
}
