using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	internal sealed class CharacterLyingPegasus : CharacterLying
	{
		private bool m_WasHumanLanded;
		private bool m_WasRideLanded;
		private TR m_HumanOrient;
		private TR m_RideOrient;
		private int m_SkipFrames;
		private Quaternion m_RidePushedLocalRotation;
		private bool m_IsCollide;
		private FXZ m_LastSafetyCTransXZ;
		private FXZ m_LastLookAtRideLoc;
		private Transform c_hip_ride_jnt;
		public static bool IsNeedToWork(Character chr)
		{
			return chr.Builder.IsFlying;
		}

		protected override void MyStart(int dieHash)
		{
			m_HumanOrient = new TR(CP.transform);
			m_SkipFrames = 2;
			m_IsCollide = false;
			c_hip_ride_jnt = CP.Joint["c_hip_ride_jnt"];
		}

		protected override void MakeMyDeadPose()
		{
			Vector3 pos = default(Vector3);
			CharacterAnimset animSet = CP.Builder.Appearance.AnimSet;
			// Blob <PrivateImplementationDetails>.04A643B3 from global-metadata.dat (decomp printed { DieB, DieL, DieR })
			int stateNameHash = animSet.SelectInOrder(new int[3] { Hash.DieL, Hash.DieB, Hash.DieR });
			m_WasHumanLanded = true;
			Vector3 position = CP.Joint.c_trans_position;
			FXZ xz = CP.Dir2D * 3f;
			pos = position - xz;
			TR groundTR = GetGroundTR(in pos);
			m_HumanOrient.position = groundTR.position;
			m_HumanOrient.rotation = groundTR.rotation * CP.transform.rotation;
			CP.BodyAnimator.Play(stateNameHash, 0, 1f);
			m_WasRideLanded = true;
			Vector3 ridePos = CP.Joint.c_trans_ride_position;
			m_RideOrient = GetGroundTR(in ridePos);
			CP.RideAnimator.Play(stateNameHash, 0, 1f);
		}

		protected override void MyUpdate()
		{
			if (m_SkipFrames >= 0)
			{
				return;
			}

			CP.transform.localRotation = m_RidePushedLocalRotation;
		}

		protected override void MyLateUpdate()
		{
			m_SkipFrames--;
			m_RidePushedLocalRotation = CP.transform.localRotation;
			if (m_WasRideLanded)
			{
				CP.GroundLevel = -100f;
				CP.transform.SetPositionAndRotation(m_RideOrient.position, m_RideOrient.rotation * CP.transform.localRotation);
			}

			base.transform.SetTR(m_HumanOrient);
			Transform c_trans = CP.Joint.c_trans;
			if (c_trans)
			{
				Vector3 position = c_trans.position;
				if (!m_IsCollide)
				{
					m_LastSafetyCTransXZ = position;
					m_LastLookAtRideLoc = CP.Joint.lookAt_ride_loc.position;
					if (Physics.CheckSphere(position, 0.8f, Layer.Mask.Ground))
					{
						m_IsCollide = true;
					}
				}
				else
				{
					position.x = m_LastSafetyCTransXZ.x;
					position.z = m_LastSafetyCTransXZ.z;
					c_trans.position = position;
					Transform lookAt_ride_loc = CP.Joint.lookAt_ride_loc;
					Vector3 value = lookAt_ride_loc.position;
					value.x = m_LastLookAtRideLoc.x;
					value.z = m_LastLookAtRideLoc.z;
					lookAt_ride_loc.position = value;
				}
			}

			if (m_SkipFrames >= 0)
			{
				return;
			}

			if (!m_WasHumanLanded)
			{
				Vector3 centerPos = CP.Joint.c_hip_jnt.position;
				Vector4 abcd = centerPos.ToWideABCD();
				if (centerPos.y + -0.45f < abcd.w)
				{
					m_WasHumanLanded = true;
					TR groundTR = GetGroundTR(centerPos, abcd);
					Quaternion rotation = m_HumanOrient.rotation;
					m_HumanOrient.position = groundTR.position;
					m_HumanOrient.rotation = groundTR.rotation * rotation;
					CP.BodyAnimator.Play(Hash.DieL);
					OnLandHuman();
				}
			}

			if (m_SkipFrames < 0 && !m_WasRideLanded && c_hip_ride_jnt)
			{
				Vector3 centerPos2 = c_hip_ride_jnt.position;
				Vector4 abcd2 = centerPos2.ToWideABCD();
				if (centerPos2.y + -0.7f < abcd2.w)
				{
					m_WasRideLanded = true;
					m_RideOrient = GetGroundTR(centerPos2, abcd2);
					CP.RideAnimator.Play(Hash.DieL);
					OnLandPegasus();
				}
			}
		}

		private static TR GetGroundTR(in Vector3 pos)
		{
			Vector4 vector = pos.ToWideABCD();
			Vector3 yaxis = vector;
			Quaternion rot = Kaneko.QuaternionFromNormal(yaxis);
			Vector3 position = new Vector3(pos.x, vector.w, pos.z);
			return new TR(position, rot);
		}

		private static TR GetGroundTR(in Vector3 pos, in Vector4 abcd)
		{
			Vector3 yaxis = abcd;
			Quaternion rot = Kaneko.QuaternionFromNormal(yaxis);
			Vector3 position = new Vector3(pos.x, abcd.w, pos.z);
			return new TR(position, rot);
		}

		private void OnLandHuman()
		{
			App.GameSound.PostEvent("BodyLanding", CP.Sound.gameObject, null);
			WeaponTossUtility.Toss(CP, 8f, false);
			CP.PlayFacial(Hash.FacialPain, -1f);
			CP.SignalObserver.GroundParticle(2, "c_hip_loc");
			CameraManager cameraManager = App.SingletonMonoBehaviour<CameraManager>.Instance;
			Vector3 position = CP.transform.position;
			Vector3 sourcePos = position;
			cameraManager.StartShake(1f, sourcePos, false);
		}

		private void OnLandPegasus()
		{
			App.GameSound.PostEvent("BodyLanding_L", CP.Sound.gameObject);
			CP.SignalObserver.GroundParticle(2, "c_hip_ride_jnt");
			UnityEngine.Vector3 position = CP.transform.position;
			App.SingletonMonoBehaviour<CameraManager>.Instance.StartShake(1f, position, false);
		}

		public CharacterLyingPegasus()
		{
		}
	}
}
