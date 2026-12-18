using System;
using System.Runtime.CompilerServices;

namespace App
{
	public class RawValueStack
	{
		public int Count;
		public ValueType[] Values;

		public RawValueStack(int capacity)
		{
			Values = new ValueType[capacity];
			Array.Clear(Values, 0, Values.Length);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Push(ValueType value)
		{
			Values[Count++] = value;
		}

		[MethodImpl((MethodImplOptions)256)]
		public ValueType Pop()
		{
			Count--;
			ValueType result = Values[Count];
			Values[Count] = null;
			return result;
		}
	}
}
