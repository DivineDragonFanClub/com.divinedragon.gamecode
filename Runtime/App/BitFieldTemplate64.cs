using System;
using System.Runtime.CompilerServices;

namespace App
{
	public abstract class BitFieldTemplate64<T> : BitField64 where T : struct
	{
		protected override Type ValueType
		{
			get
			{
				return typeof(T);
			}
		}

		protected abstract long ToLong(T value);
		public BitFieldTemplate64()
		{
			m_Value = 0L;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(T f)
		{
			m_Value |= ToLong(f);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear(T f)
		{
			m_Value &= ~ToLong(f);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Test(T f)
		{
			return (m_Value & ToLong(f)) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Not(T f)
		{
			return (m_Value & ToLong(f)) == 0;
		}
	}
}
