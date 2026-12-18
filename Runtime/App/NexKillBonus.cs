using System.Collections.Generic;

namespace App
{
	internal class NexKillBonus : SingletonClass<NexKillBonus>
	{

		public const int MaxWidth = 32;
		public const int MaxHeight = 32;
		private const int MaxPostData = 1;
		private const int Period = 365;
		public const int MaxCount = 10000;
		private const int StreamBufferSize = 8200;
		private const int GetBufferSize = 8200;
		private int[,, ] m_Data;
		private bool m_IsSucceeded;
		private Stream m_SerializeStream;
		private byte[] m_SerializeStreamBuffer;

		protected override void OnCreate()
		{
			Net.Nex.TryInitialize();
			Net.Nex.GameServer.TryInitialize();
			Net.Nex.DataStore.TryInitialize();
			m_Data = new int[2, 32, 32];
			m_IsSucceeded = false;
			m_SerializeStreamBuffer = new byte[StreamBufferSize];
			m_SerializeStream = new Stream(m_SerializeStreamBuffer);
		}

		public NexKillBonus()
		{
			;
		}
	}
}
