namespace Combat
{
	internal sealed class MagicSignalTimeline
	{
		public MagicSignalTrack Track { get; private set; }
		public float PrevTime { get; private set; }
		public float Time { get; private set; }

		public MagicSignalTimeline(MagicSignalTrack track)
		{
			Track = track;
			PrevTime = 0f;
			Time = -1f;
		}

		public void Start()
		{
			if (Time < 0f)
			{
				PrevTime = 0f;
				Time = 0f;
			}
		}

		public void Stop()
		{
			PrevTime = 0f;
			Time = -1f;
		}

		public void Advance(float dt)
		{
			if (0f <= Time)
			{
				PrevTime = Time;
				Time += dt;
			}
		}
	}
}
