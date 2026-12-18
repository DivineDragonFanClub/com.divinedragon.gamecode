namespace Combat.SituationConverter
{
	public class ConvertSky : ConverterWithUt
	{
		public ConvertSky(CameraDataSet data) : base(data)
		{
		}

		protected override CameraPosition OnDamage()
		{
			Phase phase = DataSet.Record.CurrentPhase;
			bool isLast = phase.detail.Any(Phase.Detail.LastAttack);
			if (isLast && DataSet.Record.FinishStyle == FinishStyle.EnemyKilled)
			{
				UnityEngine.Vector3 position = CombatWorld.Instance.Characters[1].transform.position;
				int z = (int)((position.z + 1280f) * 0.2f);
				int x = (int)((position.x + 1280f) * 0.2f);
				App.TerrainData terrain = App.SingletonClass<App.MapImage>.Instance.Terrain.GetData(z - 256, x - 256);
				if (terrain != null && (terrain.Tid == "TID_岩" || terrain.Tid == "TID_崖" || terrain.Tid == "TID_山"))
				{
					return CameraPosition.SkyDie;
				}
			}

			return CameraPosition.NoSpecific;
		}
	}
}
