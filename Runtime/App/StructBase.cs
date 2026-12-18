using System.Runtime.CompilerServices;

namespace App
{
	public abstract class StructBase
	{
		public int Index;
		public int Hash;
		public string Key;
		public virtual void OnBuild()
		{
		}

		public virtual void OnCompleted()
		{
		}

		public virtual void OnCompletedEnd()
		{
		}

		public virtual void OnRelease()
		{
		}

		protected StructBase()
		{
		}
	}
}
