using App;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	internal sealed class MagicFlying : MonoBehaviour
	{
		private Vector3 m_StartPos;
		private Vector3 m_EndPos;
		private float m_Time;
		private float m_ArrivalTime;
		private Curve.Type easeType;
		private int easePower;
		public void SetEase(Curve.Type easeType, int easePower)
		{
			this.easeType = easeType;
			this.easePower = easePower;
		}

		public void Shoot(in Vector3 startPos, in Vector3 endPos, float arrivalTime)
		{
			m_StartPos = startPos;
			m_EndPos = endPos;
			m_ArrivalTime = arrivalTime;
			m_Time = 0f;
			base.transform.SetPositionAndForward(startPos, endPos - startPos);
		}

		public void Stop()
		{
			m_Time = -1f;
		}

		public void ChangeStartEndPos(Vector3 startPos, Vector3 endPos)
		{
			m_StartPos = startPos;
			m_EndPos = endPos;
			base.transform.forward = m_EndPos - m_StartPos;
		}

		private void Update()
		{
			if (m_Time >= 0f)
			{
				m_Time += Time.deltaTime;
				if (m_ArrivalTime <= 0f)
				{
					base.transform.position = m_EndPos;
					return;
				}

				float t = Curve.Calc(easeType, 0f, 1f, m_Time, m_ArrivalTime, easePower);
				base.transform.position = m_StartPos + (m_EndPos - m_StartPos) * t;
			}
		}

		public void SetPositionToEnd_IfUnShoot(Vector3 targetPos)
		{
			if (!(m_Time > 0f))
			{
				Transform transform = base.transform;
				m_EndPos = targetPos;
				transform.position = targetPos;
			}
		}

		public MagicFlying()
		{
			m_Time = -1f;
			easePower = 1;
		}
	}
}
