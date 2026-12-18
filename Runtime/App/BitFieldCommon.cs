using System;

namespace App
{
	public class BitFieldCommon
	{
		protected virtual Type ValueType
		{
			get
			{
				return typeof(int);
			}
		}

		public BitFieldCommon()
		{
		}
	}
}
