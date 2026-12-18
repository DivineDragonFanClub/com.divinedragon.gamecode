namespace App
{
	public abstract class GroundOverlap : SingletonMonoBehaviour<GroundOverlap>
	{
		public string m_Attribute;
		private GroundAttribute m_GroundAttribute;
		private void Start()
		{
			m_GroundAttribute = StructData<GroundAttribute>.TryGet(m_Attribute);
		}

		public GroundAttribute GetAttribute()
		{
			return m_GroundAttribute;
		}
	}
}
