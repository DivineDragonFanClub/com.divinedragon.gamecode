namespace Combat
{
	internal sealed class ActionWaitTime : ActionBase
	{
		private float m_Seconds;
		public override string Name
		{
			get
			{
				return "WaitTime";
			}
		}

		public ActionWaitTime(Character chr, float seconds) : base(chr)
		{
			m_Seconds = UnityEngine.Mathf.Max(seconds, 0f);
		}

		public override void OnUpdate()
		{
			if (0f <= m_Seconds)
			{
				m_Seconds -= CP.Timespace.DeltaTime;
				if (m_Seconds <= 0f)
				{
					Exit();
				}
			}
		}
	}
}
