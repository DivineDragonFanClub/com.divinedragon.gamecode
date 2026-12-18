using nn.hid;

namespace App
{
	public class GyroMnager
	{

		private bool m_IsSampling;
		// Field initializers lost by the decomp (two sensors: left and right Joy-Con).
		private SixAxisSensorHandle[] m_HandleList = new SixAxisSensorHandle[2];
		private int m_HandleCoount;
		private SixAxisSensorState[] m_StateList = new SixAxisSensorState[2];
		public NpadStyle PadStyle { get; private set; }

		public GyroMnager()
		{
			m_StateList[0] = default(nn.hid.SixAxisSensorState);
			m_StateList[1] = default(nn.hid.SixAxisSensorState);
		}

		public void SetupPad(NpadId npadId, NpadStyle npadStyle)
		{
			bool wasSampling = false;
			if (m_IsSampling)
			{
				m_IsSampling = false;
				for (int i = 0; i < m_HandleCoount; i++)
				{
					SixAxisSensor.Stop(m_HandleList[i]);
				}

				wasSampling = true;
			}

			m_HandleCoount = SixAxisSensor.GetHandles(m_HandleList, 8, npadId, npadStyle);
			PadStyle = npadStyle;
			if (wasSampling)
			{
				m_IsSampling = true;
				for (int j = 0; j < m_HandleCoount; j++)
				{
					SixAxisSensor.Start(m_HandleList[j]);
				}
			}
		}

		public void Update()
		{
			if (!m_IsSampling)
			{
				return;
			}

			int count = UnityEngine.Mathf.Min(m_HandleCoount, 2);
			if (count > 0)
			{
				int i = 0;
				do
				{
					SixAxisSensor.GetState(ref m_StateList[i], m_HandleList[i]);
					i++;
					count = UnityEngine.Mathf.Min(m_HandleCoount, 2);
				}
				while (i < count);
			}
		}
	}
}
