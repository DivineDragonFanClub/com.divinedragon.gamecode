namespace App
{
	public class InterpolatorFloat : Interpolator<float>
	{
		public override float Value
		{
			get
			{
				if (m_Time <= m_Tick)
				{
					return m_Next;
				}

				return Curve.Calc(m_Type, m_Prev, m_Next, m_Tick, m_Time, m_Num);
			}
		}

		public InterpolatorFloat(Curve.Type type = Curve.Type.Linear, int num = 0) : base(type, num)
		{
		}

		protected override bool IsEqual(float a, float b)
		{
			return a == b;
		}
	}
}
