using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace App
{
	public class AIValue
	{

		[StructLayout((LayoutKind)2)]
		private struct UnionValue
		{
			[FieldOffset(0)]
			public byte v8_0;
			[FieldOffset(1)]
			public byte v8_1;
			[FieldOffset(0)]
			public short v16;
		}

		private const int Version = 0;
		private UnionValue m_V;

		public void SetValue(short v)
		{
			m_V.v16 = v;
		}

		public AIValue()
		{
		}
	}
}
