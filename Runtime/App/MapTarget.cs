using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace App
{
	public class MapTarget : SingletonClass<MapTarget>
	{

		public class Data
		{
			private byte m_Index;
			private Unit m_Unit;
			private sbyte m_X;
			private sbyte m_Z;
			private sbyte m_X1;
			private sbyte m_Z1;
			private sbyte m_X2;
			private sbyte m_Z2;
			private uint m_ItemMask;
			private sbyte m_SelectItemIndex;

			public Data()
			{
			}
		}

		public class DataSet
		{
			private List<Data> m_List;
			private Stack<Data> m_Stack;

			public DataSet(int capacity = 1024)
			{
				m_List = new List<Data>(capacity);
				m_Stack = new Stack<Data>(capacity);
				for (int i = 0; i < capacity; i++)
				{
					m_Stack.Push(new Data());
				}
			}
		}
	}
}
