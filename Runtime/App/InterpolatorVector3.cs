using UnityEngine;

namespace App
{
	public class InterpolatorVector3 : Interpolator<Vector3>
	{
		public override Vector3 Value
		{
			get
			{
				float x = m_Next.x;
				if (m_Tick < m_Time)
				{
					x = Curve.Calc(m_Type, m_Prev.x, x, m_Tick, m_Time, m_Num);
				}

				float y = m_Next.y;
				if (m_Tick < m_Time)
				{
					y = Curve.Calc(m_Type, m_Prev.y, y, m_Tick, m_Time, m_Num);
				}

				float z = m_Next.z;
				if (m_Tick < m_Time)
				{
					z = Curve.Calc(m_Type, m_Prev.z, z, m_Tick, m_Time, m_Num);
				}

				return new Vector3(x, y, z);
			}
		}

		public InterpolatorVector3(Curve.Type type = Curve.Type.Linear, int num = 0) : base(type, num)
		{
		}

		protected override bool IsEqual(Vector3 a, Vector3 b)
		{
			return a == b;
		}
	}
}
