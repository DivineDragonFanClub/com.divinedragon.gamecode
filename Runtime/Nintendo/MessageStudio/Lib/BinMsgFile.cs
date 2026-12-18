// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;

namespace Nintendo.MessageStudio.Lib
{
	public class BinMsgFile : BinLibmsFileBase
	{
		protected override IntPtr InitObject(IntPtr resourcePtr)
{return default;}		protected override void CloseObject(IntPtr objectPtr)
{}		public string GetLabel(int index)
{return default(string);}
		public int GetTextNum()
{return default(int);}
		public IntPtr GetText(int index)
{return default(IntPtr);}
		public BinMsgFile()
{}	}
}
