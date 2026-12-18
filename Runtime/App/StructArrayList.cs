using System.Collections.Generic;

namespace App
{
	public class StructArrayList<T> : List<StructDataArrayList<T>> where T : StructDataArray<T>
	{
		public void Build()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i] != null)
				{
					this[i].Build();
				}
			}
		}

		public void Completed()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i] != null)
				{
					this[i].Completed();
				}
			}
		}

		public bool CompletedEnd()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i] != null && this[i].CompletedEnd())
				{
					return true;
				}
			}

			return false;
		}

		public void Release()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i] != null)
				{
					this[i].Release();
				}
			}

			Clear();
		}

		public StructArrayList()
		{
		}
	}
}
