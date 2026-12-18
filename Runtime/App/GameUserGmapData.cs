using System.Collections.Specialized;

namespace App
{
	public class GameUserGmapData
	{

		private float m_GmapCameraDistance;
		private OrderedDictionary m_Mobs;
		private long m_LastUpdateDateTime;
		private byte[] m_EncountCounters;
		private readonly float EncountTimeHoursSpan;
		private GmapMode.Mode m_Mode;
		private string m_NowSpotGod;
		private string m_NowSpotEvil;
		private const int Version = 4;

		public GameUserGmapData()
		{
			m_GmapCameraDistance = 0.5f;
			m_Mobs = new OrderedDictionary();
			EncountTimeHoursSpan = 3f;
			Reset();
		}

		public void Reset()
		{
			m_GmapCameraDistance = 0.5f;
			m_Mobs.Clear();
			m_LastUpdateDateTime = System.DateTime.MinValue.ToBinary();
			m_EncountCounters = new byte[3];
			for (int i = 0; i < m_EncountCounters.Length; i++)
			{
				m_EncountCounters[i] = 0;
			}

			m_Mode = GmapMode.Mode.Main;
			m_NowSpotGod = null;
			m_NowSpotEvil = null;
		}
	}
}
