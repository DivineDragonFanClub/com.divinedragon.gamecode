using System;
using System.Runtime.CompilerServices;

namespace App
{
	public abstract class BitFieldTemplate32<T> : BitField32 where T : struct
	{
		protected override Type ValueType
		{
			get
			{
				return typeof(T);
			}
		}

		protected abstract int ToInt(T value);
		public BitFieldTemplate32()
		{
			m_Value = 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(T f)
		{
			m_Value |= ToInt(f);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear(T f)
		{
			m_Value &= ~ToInt(f);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Test(T f)
		{
			return (m_Value & ToInt(f)) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Not(T f)
		{
			return (m_Value & ToInt(f)) == 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Reset(T f)
		{
			m_Value = ToInt(f);
		}
	}
}
