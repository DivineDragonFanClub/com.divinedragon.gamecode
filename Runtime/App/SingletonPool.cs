using System.Collections.Generic;

namespace App
{
	public class SingletonPool<P, T> : SingletonClass<P> where P : SingletonPool<P, T>, new()
		where T : LinkNode<T>, new()
	{
		private class Comparer : IComparer<T>
		{
			public int Compare(T x, T y)
			{
				return x.SortKey - y.SortKey;
			}

			public Comparer()
			{
			}
		}

		private const int OnlineInstanceID = 1000000;
		private List<T> m_List;
		private List<T> m_Sort;
		private LinkedList<T> m_Pool;
		private LinkedList<T> m_Used;
		private IComparer<T> m_Compare;
		private Dictionary<int, T> m_Dictionary;
		private Queue<int> m_InstanceIDs;
		private bool m_IsOnline;

		protected SingletonPool(int capacity)
		{
			m_List = new List<T>(capacity);
			m_Sort = new List<T>(capacity);
			m_Pool = new LinkedList<T>();
			m_Used = new LinkedList<T>();
			m_Compare = new Comparer();
			m_Dictionary = new Dictionary<int, T>(capacity);
			m_InstanceIDs = new Queue<int>(capacity);
			for (int i = 0; i < capacity; i++)
			{
				m_List.Add(new T());
			}

			ResetInstanceID();
		}

		public void ResetInstanceID()
		{
			m_Dictionary.Clear();
			for (LinkedListNode<T> node = m_Used.First; node != null; node = node.Next)
			{
				int id = m_InstanceIDs.Dequeue();
				node.Value.SetInstanceID(id);
				m_Dictionary.Add(id, node.Value);
			}
		}

		public List<T>.Enumerator GetEnumerator()
		{
			return m_List.GetEnumerator();
		}
	}
}
