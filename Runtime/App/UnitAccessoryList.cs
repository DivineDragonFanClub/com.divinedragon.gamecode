namespace App
{
	public class UnitAccessoryList
	{
		public const int Version = 0;
		private UnitAccessory[] m_UnitAccessorys;
		public int Count
		{
			get
			{
				return 4;
			}
		}

		public UnitAccessory this[int i]
		{
			get
			{
				return m_UnitAccessorys[i];
			}
		}

		public UnitAccessoryList()
		{
			m_UnitAccessorys = new UnitAccessory[4];
			m_UnitAccessorys[0] = new UnitAccessory();
			m_UnitAccessorys[1] = new UnitAccessory();
			m_UnitAccessorys[2] = new UnitAccessory();
			m_UnitAccessorys[3] = new UnitAccessory();
		}

		public void Clear()
		{
			m_UnitAccessorys[0].Clear();
			m_UnitAccessorys[1].Clear();
			m_UnitAccessorys[2].Clear();
			m_UnitAccessorys[3].Clear();
		}
	}
}
