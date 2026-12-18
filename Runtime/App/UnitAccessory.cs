using System;

namespace App
{
	public class UnitAccessory : IDisposable
	{
		private int m_Index;
		public UnitAccessory()
		{
			m_Index = 0;
		}

		public void Dispose()
		{
			m_Index = 0;
		}

		public void Clear()
		{
			m_Index = 0;
		}

		public bool IsExist()
		{
			return m_Index != 0;
		}

		public AccessoryData GetData()
		{
			return StructData<AccessoryData>.TryGet(m_Index);
		}
	}
}
