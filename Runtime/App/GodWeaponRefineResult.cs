namespace App
{
	public class GodWeaponRefineResult
	{
		public CapabilitySbyte m_Enhance;
		public SkillArray m_EquipSkills;
		public SkillArray m_EnchantSkills;
		public GodWeaponRefineResult()
		{
			m_Enhance = new CapabilitySbyte(0);
			m_EquipSkills = new SkillArray();
			m_EnchantSkills = new SkillArray();
		}

		public void Clear()
		{
			m_Enhance.Clear();
			m_EquipSkills.Clear();
			m_EnchantSkills.Clear();
		}
	}
}
