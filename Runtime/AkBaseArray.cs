// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;

public abstract class AkBaseArray<T> : IDisposable
{

	private IntPtr m_Buffer;
	public void Dispose()
{}

	public AkBaseArray(int capacity)
{}
	protected abstract int StructureSize { get; }
	protected abstract T CreateNewReferenceFromIntPtr(IntPtr address);
	protected abstract void CloneIntoReferenceFromIntPtr(IntPtr address, T other);
}
