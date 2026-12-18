using System;
using System.Runtime.CompilerServices;

namespace App
{
	public class BitField64 : BitFieldCommon
	{
		protected long m_Value;
		protected override Type ValueType
		{
			get
			{
				return m_Value.GetType();
			}
		}

		public long Value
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

		public BitField64()
		{
			m_Value = 0;
		}

		public override string ToString()
		{
			return BitFieldHelper.GetByNames(ValueType, m_Value);
		}

		public override bool Equals(object rhsObj)
		{
			if (rhsObj is BitField64)
			{
				return m_Value == ((BitField64)rhsObj).m_Value;
			}

			return false;
		}

		public override int GetHashCode()
		{
			return (int)(m_Value >> 32) ^ (int)m_Value;
		}
	}
}
