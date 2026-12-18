using Cinemachine;
using UnityEngine;

namespace App
{
	public abstract class CinemachineCustomAxis : MonoBehaviour
	{
		public bool xInversion;
		public bool yInversion;
		public CinemachineFreeLook CinemachineFreeLook;
		public float Fov_Top;
		public float Fov_Middle;
		public float Fov_Bottom;
		public float Allowance;
		private void Start()
		{
			CinemachineCore.GetInputAxis = new CinemachineCore.AxisInputDelegate(GetAxisCustom);
		}

		public float GetAxisCustom(string axisName)
		{
			float scale;
			if (Pad.IsButton(Pad.X))
			{
				scale = 0.125f;
			}
			else
			{
				scale = Pad.IsButton(Pad.Y) ? 1f : 0.5f;
			}

			float left;
			float right;
			bool inversion;
			if (axisName == "Mouse X")
			{
				left = Pad.GetStickLX(Allowance);
				right = Pad.GetStickRX(Allowance);
				inversion = xInversion;
			}
			else
			{
				if (!(axisName == "Mouse Y"))
				{
					return 0f;
				}

				left = Pad.GetStickLY(Allowance);
				right = Pad.GetStickRY(Allowance);
				inversion = yInversion;
			}

			float value = scale * (left + right);
			if (inversion)
			{
				value = -value;
			}

			return value;
		}

		public void Update()
		{
			if (CinemachineFreeLook)
			{
				float t = CinemachineFreeLook.m_YAxis.Value;
				AnimationCurve curve = new AnimationCurve();
				curve.AddKey(0f, Fov_Bottom);
				curve.AddKey(0.5f, Fov_Middle);
				curve.AddKey(1f, Fov_Top);
				CinemachineFreeLook.m_Lens.FieldOfView = curve.Evaluate(t);
			}
		}

		protected CinemachineCustomAxis()
		{
			Fov_Top = 30f;
			Fov_Middle = 40f;
			Fov_Bottom = 40f;
			Allowance = 0.25f;
		}
	}
}
