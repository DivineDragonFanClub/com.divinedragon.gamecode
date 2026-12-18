// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;
using System.Runtime.InteropServices;

namespace Nintendo.MessageStudio.Lib
{
	public abstract class BinLibmsFileBase : IDisposable
	{
		private IntPtr m_ResourceFilePtr;
		private IntPtr m_FileObjectPtr;

		public bool IsFileLoaded
		{
			get
{return default(bool);}		}

		public void Load(byte[] bytes)
{}
		public void Dispose()
{}
		protected abstract IntPtr InitObject(IntPtr resourcePtr);
		protected abstract void CloseObject(IntPtr objectPtr);
		protected BinLibmsFileBase()
{}	}
}
