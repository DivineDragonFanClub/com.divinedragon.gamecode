using System.Runtime.CompilerServices;

namespace App
{
	public class Memory
	{
		private const int Max = 16384;
		private static byte[] s_Fill;
		// RuntimeInitializeOnLoads.json lists this (AfterSceneLoad); the decomp drops the attribute, which left s_Fill null.
		// The static ctor also covers edit mode (AssetTable queries from the extractor).
		static Memory()
		{
			Initialized();
		}

		[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Initialized()
		{
			s_Fill = new byte[16384];
			for (int i = 0; i < s_Fill.Length; i++)
			{
				s_Fill[i] = byte.MaxValue;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public static void Clear(byte[] values)
		{
			System.Array.Clear(values, 0, values.Length);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static void Clear(byte[] values, int index, int count)
		{
			System.Array.Clear(values, index, count);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static void Fill(byte[] values, int index, int count)
		{
			System.Array.Copy(s_Fill, 0, values, index, count);
		}

		public Memory()
		{
		}
	}
}
