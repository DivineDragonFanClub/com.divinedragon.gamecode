using UnityEngine;

namespace App
{
	internal class InterpolatorRotation : InterpolatorFloat
	{
		public InterpolatorRotation(Curve.Type type = Curve.Type.Decel, int num = 2) : base(type, num)
{}
		public override bool Set(float value, float time = 0f)
		{
			if (!m_IsFirst)
			{
				float deg = Ut.RoundDeg(value);
				value = Value + Mathf.DeltaAngle(Value, deg);
			}

			return base.Set(value, time);
		}
	}
}
