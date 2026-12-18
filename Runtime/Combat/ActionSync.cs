namespace Combat
{
	internal sealed class ActionSync : ActionBase
	{
		private SyncToken m_SyncToken;
		public override string Name
		{
			get
			{
				return "Sync";
			}
		}

		public ActionSync(Character chr, SyncToken syncToken) : base(chr)
		{
			m_SyncToken = syncToken;
			m_SyncToken.Join(chr);
		}

		public override void OnEnter()
		{
			m_SyncToken.Reach(CP);
			if (m_SyncToken.IsArrivedEveryone())
			{
				Exit();
			}
		}

		public override void OnUpdate()
		{
			if (m_SyncToken.IsArrivedEveryone())
			{
				Exit();
			}
		}
	}
}
