using System;
using System.Runtime.CompilerServices;

namespace App
{
	public class BitField32 : BitFieldCommon
	{
		protected int m_Value;
		protected override Type ValueType
		{
			get
			{
				return ((object)m_Value).GetType();
			}
		}

		public int Value
		{
			get
			{
				return m_Value;
			}

			set
			{
				m_Value = value;
			}
		}

		public BitField32()
		{
			m_Value = 0;
		}

		public BitField32(int f)
		{
			m_Value = f;
		}

		public BitField32(BitField32 f)
		{
			m_Value = f.m_Value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(int f)
		{
			m_Value |= f;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Test(int f)
		{
			return (m_Value & f) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Reset()
		{
			m_Value = 0;
		}

		public override string ToString()
		{
			return BitFieldHelper.GetByNames(ValueType, (long)m_Value);
		}

		public static bool operator ==(BitField32 lhs, int rhs)
		{
			return lhs.m_Value == rhs;
		}

		public static bool operator !=(BitField32 lhs, int rhs)
		{
			return lhs.m_Value != rhs;
		}

		public static bool operator ==(BitField32 lhs, BitField32 rhs)
		{
			if ((object)lhs == (object)rhs)
			{
				return true;
			}

			return (object)lhs != null && (object)rhs != null && lhs.m_Value == rhs.m_Value;
		}

		public static bool operator !=(BitField32 lhs, BitField32 rhs)
		{
			if ((object)lhs == (object)rhs)
			{
				return false;
			}

			return (object)lhs == null || (object)rhs == null || lhs.m_Value != rhs.m_Value;
		}

		public override bool Equals(object rhsObj)
		{
			BitField32 other = rhsObj as BitField32;
			return (object)other != null && m_Value == other.m_Value;
		}

		public override int GetHashCode()
		{
			return m_Value;
		}
	}
}
