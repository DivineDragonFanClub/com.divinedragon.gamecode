using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class StackProcInst<T> : ProcInst where T : StackProcInst<T>
	{
		private static Stack<T> s_Instances = new Stack<T>(32);
		private static T s_Instance = null;

		protected sealed override void OnSingletonCreate()
		{
			s_Instances.Push(s_Instance);
			s_Instance = (T)this;
		}

		protected sealed override void OnSingletonDispose()
		{
			s_Instance = s_Instances.Pop();
		}

		public StackProcInst()
		{
		}
	}
}
