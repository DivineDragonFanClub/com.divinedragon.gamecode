using System;
using System.Runtime.CompilerServices;

namespace App
{
	public struct BitStruct : IDisposable
	{
		private byte[] m_Bits;
		public bool this[int index]
		{
			get
			{
				return (m_Bits[index >> 3] >> (index & 7) & 1) != 0;
			}

			set
			{
				if (value)
				{
					m_Bits[index >> 3] |= (byte)(1 << (index & 7));
				}
				else
				{
					m_Bits[index >> 3] &= (byte)~(1 << (index & 7));
				}
			}
		}

		public BitStruct(int count)
		{
			m_Bits = new byte[(count + 7) >> 3];
		}

		public void Dispose()
		{
			m_Bits = null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Get(int index)
		{
			return (m_Bits[index >> 3] >> (index & 7) & 1) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(int index)
		{
			m_Bits[index >> 3] |= (byte)(1 << (index & 7));
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear(int index)
		{
			m_Bits[index >> 3] &= (byte)~(1 << (index & 7));
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear()
		{
			Memory.Clear(m_Bits);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear(int index, int count)
		{
			if (((count | index) & 3) == 0)
			{
				Memory.Clear(m_Bits, index >> 3, count >> 3);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Fill(int index, int count)
		{
			if (((count | index) & 3) == 0)
			{
				Memory.Fill(m_Bits, index >> 3, count >> 3);
			}
		}
	}
}
