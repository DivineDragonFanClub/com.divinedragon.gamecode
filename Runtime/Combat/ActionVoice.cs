namespace Combat
{
	internal sealed class ActionVoice : ActionBase
	{
		private string m_Name;
		public override string Name
		{
			get
			{
				return "Voice";
			}
		}

		public ActionVoice(Character chr, string name) : base(chr)
		{
			m_Name = name;
		}

		public override void OnEnter()
		{
			bool isArenaName = m_Name == "V_Arena_Name";
			CharacterSound sound = CP.Sound;
			if (isArenaName)
			{
				sound.PlayVoice_ArenaName(m_Name);
			}
			else
			{
				sound.PlayVoice(m_Name);
			}

			Exit();
		}
	}
}
