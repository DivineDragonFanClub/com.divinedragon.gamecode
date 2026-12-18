using System;
using System.Collections.Generic;

namespace Combat
{
	[Serializable]
	public sealed class MagicSignalTrack
	{
		private string m_Title;
		private string m_Help;
		private bool m_IsSubBullet;
		public List<MagicSignal> Signals = new List<MagicSignal>();
		public float EndTime { get; private set; }

		public MagicSignalTrack(string title, string help, bool isSubBullet)
		{
			if (EndTime == 0f)
			{
				foreach (MagicSignal signal in Signals)
				{
					float time = signal.frame / 60f;
					if (EndTime < time)
					{
						EndTime = time;
					}
				}
			}
		}

		public MagicSignal Find(MagicCommand cmd)
		{
			foreach (MagicSignal signal in Signals)
			{
				if (signal.command == cmd)
				{
					return signal;
				}
			}

			return null;
		}
	}
}
