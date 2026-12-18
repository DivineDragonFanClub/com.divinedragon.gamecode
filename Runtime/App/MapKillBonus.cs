using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace App
{
	public class MapKillBonus : SingletonClass<MapKillBonus>
	{

		private struct Work
		{
			public struct Pos
			{
			}

			public Pos[] positions;
			public List<int> rates0;
			public List<int> rates1;
		}

		public class KindImage : MapImageCoreByte
		{

			public KindImage()
			{
				;
			}
		}

		public class CountImage : MapImageCore<short>
		{
			public override void Add(int index, short v)
{}
			public CountImage()
			{
				;
			}
		}

		public struct KillBonus
		{
			public string iid;
			public void Clear()
			{
				iid = null;
			}
		}

		public struct KilledBonus
		{
			public KilledBonusData.Kinds kind;
			public int value;
			public void Clear()
			{
				this = default(KilledBonus);
			}
		}

		public const int MaxBonusCount = 10;
		private const int MaxWidth = 32;
		private const int MaxHeight = 32;
		private const int MaxCellCount = 1024;
		private KindImage m_KindImage;
		private CountImage[] m_CountImages;
		private KillBonus[] m_KillBonuses;
		private int m_KillBonusIndex;
		private int m_KillBonusCount;
		private KilledBonus[] m_KilledBonuses;
		private KilledBonus[] m_KilledGodBonuses;
		private int m_KilledBonusIndex;
		private int m_KilledBonusCount;
		private Work m_Work;

		protected override void OnCreate()
		{
			NexKillBonus.CreateInstance();
			m_KindImage = new KindImage();
			m_CountImages = new CountImage[2];
			for (int i = 0; i < m_CountImages.Length; i++)
			{
				m_CountImages[i] = new CountImage();
			}

			m_KillBonuses = new KillBonus[10];
			m_KilledBonuses = new KilledBonus[10];
			m_KilledGodBonuses = new KilledBonus[10];
			m_Work.positions = new Work.Pos[1024];
			m_Work.rates0 = new List<int>(16);
			m_Work.rates1 = new List<int>(16);
			Clear();
		}

		private void Clear()
		{
			m_KindImage.Clear();
			for (int i = 0; i < m_CountImages.Length; i++)
			{
				m_CountImages[i].Clear();
			}

			for (int i = 0; i < MaxBonusCount; i++)
			{
				m_KillBonuses[i].Clear();
				m_KilledBonuses[i].Clear();
				m_KilledGodBonuses[i].Clear();
			}

			m_KillBonusIndex = 0;
			m_KillBonusCount = 0;
			m_KilledBonusIndex = 0;
			m_KilledBonusCount = 0;
		}

		public MapKillBonus()
		{
			;
		}
	}
}
