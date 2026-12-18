using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class Pool
	{
		public abstract class Node
		{

			public abstract void OnEnter();
			public abstract void OnExit();
			protected Node()
			{
			}
		}

		public class List<T>
			where T : Node, new()
		{
			private System.Collections.Generic.List<T> m_List;
			private System.Collections.Generic.Stack<T> m_Pool;
			public int Count
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return m_List.Count;
				}
			}

			public T this[int i]
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return m_List[i];
				}
			}

			public List(int max)
			{
				m_List = new System.Collections.Generic.List<T>(max);
				m_Pool = new System.Collections.Generic.Stack<T>(max);
				for (int index = 0; index < max; index++)
				{
					m_Pool.Push(new T());
				}
			}

			public virtual T Create()
			{
				if (m_Pool.Count == 0)
				{
					return null;
				}

				T val = m_Pool.Pop();
				val.OnEnter();
				m_List.Add(val);
				return val;
			}

			public IEnumerator<T> GetEnumerator()
			{
				return m_List.GetEnumerator();
			}
		}

		public class Hierarchy<T>
			where T : Node, new()
		{
			private System.Collections.Generic.Stack<T> m_Pool;
			private System.Collections.Generic.Stack<T> m_Used;
			public Hierarchy(int max)
			{
				m_Pool = new System.Collections.Generic.Stack<T>(max);
				m_Used = new System.Collections.Generic.Stack<T>(max);
				for (int index = 0; index < max; index++)
				{
					m_Pool.Push(new T());
				}
			}

			public virtual T Push()
			{
				T val = m_Pool.Pop();
				val.OnEnter();
				m_Used.Push(val);
				return m_Used.Peek();
			}
		}
	}
}
