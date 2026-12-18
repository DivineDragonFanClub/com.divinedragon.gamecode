using System.Runtime.CompilerServices;

namespace App
{
	public class BindHolder
	{
		private const int BindMax = 10000;
		private int m_Bind;

		public bool Bind()
		{
			m_Bind++;
			return m_Bind == 1;
		}

		public bool Unbind()
		{
			m_Bind--;
			bool result = m_Bind == 0;
			m_Bind = System.Math.Max(m_Bind, 0);
			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsBind()
		{
			return m_Bind != 0;
		}

		public BindHolder()
		{
		}
	}
}
