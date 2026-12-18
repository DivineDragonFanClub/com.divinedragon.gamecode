using System.Runtime.InteropServices;

namespace App
{
	public struct RandomSeed
	{

		private const int Version = 0;
		public uint Seed1;
		public uint Seed2;
		public uint Seed3;
		public uint Seed4;
		public void Initialize()
		{
			uint ticks = (uint)System.DateTime.Now.Ticks;
			Seed1 = (ticks ^ (ticks >> 30)) * 1812433253u;
			Seed2 = (Seed1 ^ (Seed1 >> 30)) * 1812433253u + 1;
			Seed3 = (Seed2 ^ (Seed2 >> 30)) * 1812433253u + 2;
			Seed4 = (Seed3 ^ (Seed3 >> 30)) * 1812433253u + 3;
		}

		public void Initialize(uint v)
		{
			Seed1 = (v ^ (v >> 30)) * 1812433253u;
			Seed2 = (Seed1 ^ (Seed1 >> 30)) * 1812433253u + 1;
			Seed3 = (Seed2 ^ (Seed2 >> 30)) * 1812433253u + 2;
			Seed4 = (Seed3 ^ (Seed3 >> 30)) * 1812433253u + 3;
		}

		public int Peek()
		{
			uint t = Seed1 ^ (Seed1 << 11);
			return (int)((((Seed4 ^ (Seed4 >> 19)) ^ t) & 0x7fffffff) ^ (t >> 8));
		}

		public int GetValue()
		{
			uint t = Seed1 ^ (Seed1 << 11);
			uint w = Seed4;
			t = t ^ (t >> 8) ^ w ^ (w >> 19);
			Seed1 = Seed2;
			Seed2 = Seed3;
			Seed3 = w;
			Seed4 = t;
			return (int)(t & 0x7fffffff);
		}

		public override string ToString()
		{
			StrOpe str = StrOpe.i + Seed1.ToString("X8");
			str = str + " ";
			str = str + Seed2.ToString("X8");
			str = str + " ";
			str = str + Seed3.ToString("X8");
			str = str + " ";
			str = str + Seed4.ToString("X8");
			str = str + " ";
			str = str + Peek();
			return str;
		}
	}
}
