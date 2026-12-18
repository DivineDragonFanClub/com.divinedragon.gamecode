namespace Combat.SituationConverter
{
	public class CameraDataSet
	{
		public CombatRecord Record { get; }
		public CameraSwitch Switch { get; }
		public CameraPositionData PosData { get; }

		public CameraDataSet(CombatRecord record, CameraSwitch swt, CameraPositionData posData)
		{
			Record = record;
			Switch = swt;
			PosData = posData;
		}
	}
}
