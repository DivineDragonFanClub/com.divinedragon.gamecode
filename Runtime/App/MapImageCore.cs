using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace App
{
	public abstract class MapImageCore<T> : MapImageIndex
	{

		public MapImageCore()
{}
		public virtual void Clear([Optional] T v)
{}
		[MethodImpl((MethodImplOptions)256)]
		public T Get(int index)
{return default;}
		[MethodImpl((MethodImplOptions)256)]
		public T Get(int x, int z)
{return default;}
		public abstract void Add(int index, T v);
	}
}
