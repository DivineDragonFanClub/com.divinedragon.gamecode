using UnityEngine;

namespace Combat
{
	[DefaultExecutionOrder(-1)]
	[DisallowMultipleComponent]
	internal sealed class CharacterLyingHorse : CharacterLying
	{
		private enum Progress
		{
			Flying,
			HorseLanded,
			BothLanded
		}

		private TR m_StartBaseTR;
		private TR m_EndBaseTR;
		private Quaternion m_StartHumanQ;
		private Quaternion m_EndHumanQ;
		private Transform m_HumanRoot;
		private Transform m_HorseRoot;
		private Quaternion m_HorseRootRotation;
		private Vector3 m_HorseNrm;
		private float m_Time;
		private float m_EndTime;
		private bool m_IsCollide;
		private FXZ m_LastSafetyHipXZ;
		private FXZ m_LastLookAtRide;
		private Progress GetProgess()
		{
			if (m_Time < m_EndTime * 2f / 3f)
			{
				return Progress.Flying;
			}

			if (m_Time < m_EndTime)
			{
				return Progress.HorseLanded;
			}

			return Progress.BothLanded;
		}

		protected override void MyStart(int dieHash)
		{
			m_IsCollide = false;
			Character cP = CP;
			Transform t = cP.transform;
			PrefetchedSignal prefetchedSignal = cP.Prefetched[dieHash];
			m_HumanRoot = cP.Joint.c_hip_jnt;
			m_StartBaseTR = new TR(t);
			Vector3 endPos = prefetchedSignal.WorldDieFallPos(t, 0);
			Vector4 plane = endPos.ToWideABCD();
			endPos.y = plane.w;
			m_EndBaseTR = new TR(endPos, m_StartBaseTR.rotation);
			m_Time = 0f;
			m_EndTime = prefetchedSignal.HumanDieFallTime;
			m_StartHumanQ = Quaternion.identity;
			Vector3 normal = plane;
			m_EndHumanQ = Kaneko.QuaternionFromNormal(normal);
			m_HorseRoot = CP.Joint.c_trans_ride;
			m_HorseRootRotation = m_HorseRoot.rotation;
			m_HorseNrm = Vector3.up;
		}

		protected override void MakeMyDeadPose()
		{
			CharacterAnimset animSet = CP.Builder.Appearance.AnimSet;
			int stateNameHash = animSet.SelectInOrder(new int[3] { Hash.DieB, Hash.DieL, Hash.DieR });
			CP.BodyAnimator.Play(stateNameHash, 0, 1f);
			CP.RideAnimator.Play(stateNameHash, 0, 1f);
			MyStart(stateNameHash);
			m_Time = m_EndTime;
		}

		protected override void MyLateUpdate()
		{
			m_Time += CP.Timespace.DeltaTime;
			float t = Mathf.Min(m_Time / m_EndTime, 1f);
			TR tr;
			TR.Lerp(m_StartBaseTR, m_EndBaseTR, t, out tr);
			tr.position.x = m_StartBaseTR.position.x;
			tr.position.z = m_StartBaseTR.position.z;
			base.transform.SetTR(tr);
			Vector3 hipPos = m_HumanRoot.position;
			Vector3 pos;
			pos.x = hipPos.x;
			pos.y = hipPos.y;
			pos.z = hipPos.z;
			if (!m_IsCollide)
			{
				FXZ hipXZ = pos;
				m_LastSafetyHipXZ.x = hipXZ.x;
				m_LastSafetyHipXZ.z = hipXZ.z;
				Vector3 lookAt = CP.Joint.camLookAt_loc_position;
				m_LastLookAtRide = lookAt;
				if (Physics.CheckSphere(pos, 0.8f, Layer.Mask.Border))
				{
					m_IsCollide = true;
				}
			}
			else
			{
				pos.x = m_LastSafetyHipXZ.x;
				pos.z = m_LastSafetyHipXZ.z;
				CP.Joint.c_hip_jnt.position = pos;
				Transform lookAtRide = CP.Joint.lookAt_ride_loc;
				Vector3 lookAtPos = lookAtRide.position;
				lookAtPos.x = m_LastLookAtRide.x;
				lookAtPos.z = m_LastLookAtRide.z;
				lookAtRide.position = lookAtPos;
			}

			if (t == 1f)
			{
				tr.position.y = pos.ToWideABCD().w;
			}

			Vector3 up = Vector3.up;
			if (!(m_Time < m_EndTime * 2f / 3f))
			{
				Vector3 horsePos = m_HorseRoot.position;
				Vector3 center;
				center.x = horsePos.x;
				center.y = horsePos.y;
				center.z = horsePos.z;
				up = center.ToWideABCD();
			}

			m_HorseNrm = (up + m_HorseNrm * 3f).normalized;
			m_HorseRoot.rotation = Kaneko.QuaternionFromNormal(m_HorseNrm) * m_HorseRootRotation;
			Quaternion humanQ = Quaternion.Slerp(m_StartHumanQ, m_EndHumanQ, t);
			m_HumanRoot.rotation = humanQ * m_HumanRoot.rotation;
			base.transform.SetTR(tr);
			if (m_IsCollide)
			{
				CP.Joint.c_hip_jnt.position = pos;
			}
		}

		public CharacterLyingHorse()
		{
		}
	}
}
