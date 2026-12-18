using System.Threading;

namespace App
{
	public class FileManager : FileCommon
	{
		private static Thread s_Thread;
		private static uint[] s_CrcTable;
		public static void Initialize()
		{
			BuildCRC32Table();
			s_Thread = new Thread(new ThreadStart(ThreadFunc));
			s_Thread.Priority = ThreadPriority.Lowest;
			s_Thread.Start();
		}

		private static void BuildCRC32Table()
		{
			s_CrcTable = new uint[256];
			for (uint i = 0; i < 256; i++)
			{
				uint num = i;
				for (int j = 0; j < 8; j++)
				{
					if ((num & 1) != 0)
					{
						num = (num >> 1) ^ 0xEDB88320;
					}
					else
					{
						num >>= 1;
					}
				}

				s_CrcTable[i] = num;
			}
		}

		public static void Update()
		{
			lock (s_LockObject)
			{
				if (s_PostAsyncList.Count > 0)
				{
					foreach (FileData item in s_PostAsyncList)
					{
						if (item.m_State == State.Async)
						{
							item.m_State = State.Done;
							item.OnBuild();
						}
					}

					s_PostAsyncList.Clear();
				}
			}
		}

		private static void ThreadFunc()
		{
			while (true)
			{
				FileData item = null;
				lock (s_LockObject)
				{
					if (s_PreAsyncList.Count > 0)
					{
						item = s_PreAsyncList[0];
					}
				}

				if (item != null && item.m_State == State.Async)
				{
					item.m_Data = ReadAllBytes(item.m_Path);
				}

				lock (s_LockObject)
				{
					if (item != null)
					{
						s_PostAsyncList.Add(item);
						s_PreAsyncList.Remove(item);
					}
				}

				Thread.Sleep(1);
			}
		}

		public FileManager()
		{
		}
	}
}
