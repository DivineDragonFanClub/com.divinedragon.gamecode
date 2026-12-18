using System;

namespace App
{
	public class Dir
	{
		[Flags]
		public enum Type : byte
		{
			Left = 1,
			Right = 2,
			Down = 4,
			Up = 8,
			Center = 0x20,
			Terminate = 0x80,
			None = 0,
			UpLeft = 9,
			UpRight = 0xA,
			DownLeft = 5,
			DownRight = 6
		}
	}
}
