namespace App
{
	public class GodWeaponRefineLevels
	{
		public byte m_Capacity;
		public byte m_Power;
		public byte m_Hit;
		public byte m_Critical;
		public byte m_Avoid;
		public byte m_Secure;
		public byte m_Tech;
		public byte m_Quick;
		public byte m_Def;
		public byte m_Mdef;
		public string m_Sid;
		public GodWeaponRefineLevels()
		{
			m_Sid = null;
			m_Capacity = 0;
			m_Power = 1;
			m_Hit = 1;
			m_Critical = 1;
			m_Avoid = 1;
			m_Secure = 1;
			m_Tech = 1;
			m_Quick = 1;
			m_Def = 1;
			m_Mdef = 1;
		}
	}
}
