using System;
using App;
using UnityEngine;

namespace Combat
{
	[Serializable]
	[DisallowMultipleComponent]
	public class CameraControllerBehindLastBoss : BaseCameraController
	{
		public Vector3 FollowVectorH;
		public Vector3 LookAtVectorH;
		public float FOVH;
		public Vector3 FollowVectorL;
		public Vector3 LookAtVectorL;
		public float FOVL;
		public Vector3 FollowVectorD;
		public float SpeedThresholdUp;
		public float SpeedThresholdDown;
		public Vector3 FollowVectorMulti;
		public Vector3 LookAtVectorMulti;
		private bool m_IsHeadHigh;
		private float[] m_HeadHight;
		private float[] m_WorldTime;
		private bool m_IsCharacterLoaded;
		internal override (Vector3, Vector3) GetPositionInfo()
		{
			if (CombatWorld.Instance.Characters[0] != null && CombatWorld.Instance.Characters[1] != null)
			{
				return GetPositionInfoBattle();
			}

			return GetPositionInfoRangeAttack();
		}

		private (Vector3, Vector3) GetPositionInfoRangeAttack()
		{
			Vector3 forward = Vector3.zero;
			Character character = CombatWorld.Instance.Characters[1];
			Vector3 jointPos = PosData.GetJointPos(1, CameraPositionData.TargetJoint.Center);
			forward = character.transform.forward;
			FXZ fxz = forward;
			Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);
			Vector3 rotated = rotation * (Vector3)fxz;
			Vector3 normal = PosData.BattleNormalVector;
			Vector3 up = Vector3.up;
			Vector3 battle = PosData.BattleVector;
			Vector3 follow = new Vector3(jointPos.x + FollowVectorMulti.x * normal.x + FollowVectorMulti.y * up.x + FollowVectorMulti.z * battle.x, jointPos.y + FollowVectorMulti.x * normal.y + FollowVectorMulti.y * up.y + FollowVectorMulti.z * battle.y, jointPos.z + FollowVectorMulti.x * normal.z + FollowVectorMulti.y * up.z + FollowVectorMulti.z * battle.z);
			Vector3 normal2 = PosData.BattleNormalVector;
			Vector3 battle2 = PosData.BattleVector;
			Vector3 up2 = Vector3.up;
			Vector3 lookAt = new Vector3(jointPos.x + LookAtVectorMulti.x * normal2.x + LookAtVectorMulti.y * up2.x + LookAtVectorMulti.z * battle2.x, jointPos.y + LookAtVectorMulti.x * normal2.y + LookAtVectorMulti.y * up2.y + LookAtVectorMulti.z * battle2.y, jointPos.z + LookAtVectorMulti.x * normal2.z + LookAtVectorMulti.y * up2.z + LookAtVectorMulti.z * battle2.z);
			return (follow, lookAt);
		}

		private (Vector3, Vector3) GetPositionInfoBattle()
		{
			Vector3 headJoint = PosData.GetJointPos(1, CameraPositionData.TargetJoint.LookAtLoc);
			float baseY = PosData.BasePosition[1].y;
			if (m_HeadHight.Length > 1)
			{
				for (int i = 0; i < m_HeadHight.Length - 1; i++)
				{
					m_HeadHight[i] = m_HeadHight[i + 1];
					m_WorldTime[i] = m_WorldTime[i + 1];
				}
			}

			float height = headJoint.y - baseY;
			bool isFirstFrame = false;
			bool fill = false;
			if (CombatWorld.Instance.Skip.IsSkipping && Fade.IsFadeOut(Fade.Layer.Combat))
			{
				isFirstFrame = true;
				fill = true;
			}
			else if (!m_IsCharacterLoaded && PosData.IsCharacterLoadFinished)
			{
				fill = true;
			}

			if (fill)
			{
				m_IsCharacterLoaded = true;
				m_IsHeadHigh = false;
				for (int j = 0; j < m_HeadHight.Length; j++)
				{
					m_HeadHight[j] = height;
				}
			}

			int last = m_HeadHight.Length - 1;
			m_HeadHight[last] = height;
			m_WorldTime[last] = CombatTimespace.Time;
			if (height < 3f || !m_IsCharacterLoaded)
			{
				m_IsHeadHigh = false;
			}
			else
			{
				float elapsed = m_WorldTime[last] - m_WorldTime[0];
				if ((float)m_WorldTime.Length * 0.02f < elapsed)
				{
					float speed = (m_HeadHight[last] - m_HeadHight[0]) / elapsed;
					bool check = true;
					if (!m_IsHeadHigh)
					{
						if (speed <= SpeedThresholdUp)
						{
							check = false;
						}
						else
						{
							m_IsHeadHigh = true;
						}
					}

					if (check && speed < SpeedThresholdDown)
					{
						m_IsHeadHigh = false;
					}
				}
			}

			Vector3 center = PosData.GetJointPos(0, CameraPositionData.TargetJoint.Center);
			float x = center.x;
			float y = center.y;
			float z = center.z;
			if (!PosData.IsBeforeDragonChange[0] && PosData.CharaArray != null && PosData.CharaArray[0].Builder.Appearance.IsBigDragon)
			{
				Vector3 normalD = PosData.BattleNormalVector;
				Vector3 upD = Vector3.up;
				Vector3 battleD = PosData.BattleVector;
				y = y + FollowVectorD.x * normalD.y + FollowVectorD.y * upD.y + FollowVectorD.z * battleD.y;
				x = x + FollowVectorD.x * normalD.x + FollowVectorD.y * upD.x + FollowVectorD.z * battleD.x;
				z = z + FollowVectorD.x * normalD.z + FollowVectorD.y * upD.z + FollowVectorD.z * battleD.z;
			}

			float followX;
			float followY;
			float followZ;
			float lookX;
			float lookY;
			float lookZ;
			if (!m_IsHeadHigh)
			{
				Vector3 normal = PosData.BattleNormalVector;
				Vector3 up = Vector3.up;
				Vector3 battle = PosData.BattleVector;
				followX = x + FollowVectorL.x * normal.x + FollowVectorL.y * up.x + FollowVectorL.z * battle.x;
				followY = y + FollowVectorL.x * normal.y + FollowVectorL.y * up.y + FollowVectorL.z * battle.y;
				followZ = z + FollowVectorL.x * normal.z + FollowVectorL.y * up.z + FollowVectorL.z * battle.z;
				Vector3 normal2 = PosData.BattleNormalVector;
				Vector3 up2 = Vector3.up;
				Vector3 battle2 = PosData.BattleVector;
				lookX = x + LookAtVectorL.x * normal2.x + LookAtVectorL.y * up2.x + LookAtVectorL.z * battle2.x;
				lookY = y + LookAtVectorL.x * normal2.y + LookAtVectorL.y * up2.y + LookAtVectorL.z * battle2.y;
				lookZ = z + LookAtVectorL.x * normal2.z + LookAtVectorL.y * up2.z + LookAtVectorL.z * battle2.z;
				VCam.m_Lens.FieldOfView = Mathf.MoveTowards(VCam.m_Lens.FieldOfView, FOVL, 1f);
				if (isFirstFrame)
				{
					VCam.m_Lens.FieldOfView = FOVL;
				}
			}
			else
			{
				Vector3 normal = PosData.BattleNormalVector;
				Vector3 up = Vector3.up;
				Vector3 battle = PosData.BattleVector;
				followX = x + FollowVectorH.x * normal.x + FollowVectorH.y * up.x + FollowVectorH.z * battle.x;
				followY = y + FollowVectorH.x * normal.y + FollowVectorH.y * up.y + FollowVectorH.z * battle.y;
				followZ = z + FollowVectorH.x * normal.z + FollowVectorH.y * up.z + FollowVectorH.z * battle.z;
				Vector3 normal2 = PosData.BattleNormalVector;
				Vector3 up2 = Vector3.up;
				Vector3 battle2 = PosData.BattleVector;
				lookX = x + LookAtVectorH.x * normal2.x + LookAtVectorH.y * up2.x + LookAtVectorH.z * battle2.x;
				lookY = y + LookAtVectorH.x * normal2.y + LookAtVectorH.y * up2.y + LookAtVectorH.z * battle2.y;
				lookZ = z + LookAtVectorH.x * normal2.z + LookAtVectorH.y * up2.z + LookAtVectorH.z * battle2.z;
				VCam.m_Lens.FieldOfView = Mathf.MoveTowards(VCam.m_Lens.FieldOfView, FOVH, 1f);
			}

			return (new Vector3(followX, followY, followZ), new Vector3(lookX, lookY, lookZ));
		}

		private Vector3 GetCombatVector(Vector3 vec)
		{
			Vector3 normal = PosData.BattleNormalVector;
			Vector3 up = Vector3.up;
			Vector3 battle = PosData.BattleVector;
			return new Vector3(vec.x * normal.x + vec.y * up.x + vec.z * battle.x, vec.x * normal.y + vec.y * up.y + vec.z * battle.y, vec.x * normal.z + vec.y * up.z + vec.z * battle.z);
		}

		public override int[] GetCameraTargets()
		{
			int[] targets = new int[2];
			targets[1] = 1;
			return targets;
		}

		public CameraControllerBehindLastBoss()
		{
			m_HeadHight = new float[5];
			m_WorldTime = new float[5];
		}
	}
}
