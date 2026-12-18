using System.Collections.Generic;

namespace App
{
	public class StructList<T> : List<T> where T : StructBase
	{
		public void Build()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i] != null)
				{
					this[i].OnBuild();
				}
			}
		}

		public void Completed()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i] != null)
				{
					this[i].OnCompleted();
				}
			}
		}

		public bool CompletedEnd()
		{
			for (int i = 0; i < Count; i++)
			{
				if (this[i] != null)
				{
					this[i].OnCompletedEnd();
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
					this[i].OnRelease();
				}
			}

			Clear();
		}

		public StructList()
		{
		}
	}
}
