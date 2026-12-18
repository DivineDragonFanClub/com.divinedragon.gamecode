namespace App
{
	public class GroundAttribute : StructData<GroundAttribute>
	{
		public string Label { get; private set; }
		public string Name { get; private set; }
		public string Sound { get; private set; }
		public string Particle { get; private set; }

		public static void Load()
		{
			StructData<GroundAttribute>.Load("GroundAttribute", "属性", null);
		}

		public GroundAttribute()
		{
		}
	}
}
