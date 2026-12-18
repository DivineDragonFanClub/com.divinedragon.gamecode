using System;
using System.Collections.Generic;

namespace App
{
	public abstract class LinkNode<T> : IDisposable where T : LinkNode<T>
	{
		private int m_InstanceID;
		private LinkedListNode<T> m_Node;
		public void Dispose()
		{
		}

		public LinkNode()
		{
			m_InstanceID = 0;
			m_Node = new LinkedListNode<T>((T)this);
		}

		public void SetInstanceID(int instanceID)
		{
			m_InstanceID = instanceID;
		}

		public virtual int SortKey
		{
			get
			{
				return 0;
			}
		}

		public abstract void OnSerialize(Stream stream);
		public abstract void OnDeserialize(Stream stream, int version);
	}
}
