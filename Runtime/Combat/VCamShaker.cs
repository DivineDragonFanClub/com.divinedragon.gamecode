using Cinemachine;
using UnityEngine;

namespace Combat
{
	internal class VCamShaker : CinemachineComponentBase
	{
		private enum ShakeType
		{
			Waiting,
			Impact,
			ArmorStep
		}

		private CameraPositionData.CameraShakeSettings m_Setting;
		private ShakeType m_ShakeType;
		private int m_Life;
		private float m_Magnitude;
		public override bool IsValid
		{
			get
			{
				return true;
			}
		}

		public override CinemachineCore.Stage Stage
		{
			get
			{
				return CinemachineCore.Stage.Finalize;
			}
		}

		private void Awake()
		{
			m_ShakeType = ShakeType.Waiting;
		}

		public override void MutateCameraState(ref CameraState curState, float deltaTime)
		{
			if (m_ShakeType == ShakeType.Waiting)
			{
				return;
			}

			Vector3 offset = Vector3.zero;
			if (m_ShakeType == ShakeType.ArmorStep)
			{
				offset = CalcArmorStep();
			}
			else
			{
				if (m_ShakeType != ShakeType.Impact)
				{
					return;
				}

				offset = CalcImpact();
			}

			curState.PositionCorrection += offset;
		}

		private Vector3 CalcImpact()
		{
			if (m_Life > 0)
			{
				m_Life--;
				return Random.insideUnitSphere * (m_Setting.ShakeRadius * m_Magnitude);
			}

			m_ShakeType = ShakeType.Waiting;
			return Vector3.zero;
		}

		private Vector3 CalcArmorStep()
		{
			if (m_Life > 0)
			{
				m_Life--;
				return new Vector3(0f, m_Setting.ArmorStepMagnitude * m_Magnitude, 0f);
			}

			m_ShakeType = ShakeType.Waiting;
			return Vector3.zero;
		}

		public void StartShake(CameraPositionData.CameraShakeSettings setting, float magnitude, float distance, bool isCritical)
		{
			m_Setting = setting;
			m_ShakeType = ShakeType.Impact;
			m_Magnitude = setting.ScaleCurveDistance.Evaluate(distance) * magnitude;
			m_Life = m_Setting.ShakeDuration;
		}

		public void ArmorShake(CameraPositionData.CameraShakeSettings setting, float magnitude, float distance)
		{
			if (m_ShakeType == ShakeType.Waiting)
			{
				m_Setting = setting;
				m_ShakeType = ShakeType.ArmorStep;
				m_Magnitude = setting.ScaleCurveDistance.Evaluate(distance) * magnitude;
				m_Life = m_Setting.ArmorStepDuraton;
			}
		}

		public VCamShaker()
		{
		}
	}
}
