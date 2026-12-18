using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	internal class CharacterLyingHuman : CharacterLying
	{
		private Vector3 m_StartPos;
		private Vector3 m_EndPos;
		private float m_Time;
		private float m_EndTime;
		private Quaternion m_BodyRotation;
		private Vector3 m_LastNrm;
		private float m_LastY;
		private bool m_Skipped;
		private int m_SkipFrames;
		private bool IsInAir
		{
			get
			{
				return m_EndPos.z < m_Time;
			}
		}

		private float Progress
		{
			get
			{
				return m_EndPos.z / m_Time;
			}
		}

		protected override void MyStart(int dieHash)
		{
			Character cP = CP;
			if (RuntimeAnimUtil.IsDie(dieHash))
			{
				PrefetchedSignal prefetchedSignal = cP.Prefetched[dieHash];
				m_StartPos = cP.transform.position;
				m_EndPos = prefetchedSignal.WorldDieFallPos(cP.transform, 0);
				m_EndPos.z = 0f;
				m_Time = prefetchedSignal.HumanDieFallTime;
				m_SkipFrames = 1;
			}
		}

		protected override void MakeMyDeadPose()
		{
			m_Skipped = true;
			CharacterAnimset animSet = CP.Builder.Appearance.AnimSet;
			int stateNameHash = animSet.SelectInOrder(new int[3] { Hash.DieB, Hash.DieL, Hash.DieR });
			CP.BodyAnimator.Play(stateNameHash, 0, 1f);
		}

		protected override void MyLateUpdate()
		{
			if (m_Skipped)
			{
				return;
			}

			Character cP = CP;
			Transform transform = cP.transform;
			Vector3 centerPos = transform.position;
			float prevElapsed = m_EndPos.z;
			float prevTime = m_Time;
			float playbackRate = cP.Timespace.PlaybackRate;
			float deltaTime = Time.deltaTime;
			if (m_SkipFrames < 1)
			{
				m_EndPos.z = playbackRate * deltaTime + m_EndPos.z;
			}
			else
			{
				m_SkipFrames--;
			}

			float height;
			if (m_EndPos.z < m_Time)
			{
				height = Mathf.Lerp(m_StartPos.y, m_EndPos.y, m_EndPos.z / m_Time);
			}
			else
			{
				Vector4 v = centerPos.ToWideABCD();
				if (prevTime > prevElapsed)
				{
					m_BodyRotation = transform.rotation;
					m_LastNrm = Vector3.up;
					m_LastY = v.w;
				}

				Vector3 normal = (Vector3)v + m_LastNrm * 3f;
				m_LastNrm = normal.normalized;
				Quaternion lhs = Kaneko.QuaternionFromNormal(m_LastNrm);
				transform.rotation = lhs * m_BodyRotation;
				height = (v.w + m_LastY * 3f) * 0.25f;
				m_LastY = height;
			}

			transform.position = new Vector3(centerPos.x, height, centerPos.z);
		}

		public CharacterLyingHuman()
		{
		}
	}
}
