namespace Combat.SituationConverter
{
	public class ConvertViewer : BaseConverter
	{
		public ConvertViewer(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			if (CombatViewer.Instance.Settings.CameraStyle == (CameraSituationConverter.CameraLocateStyle)0)
			{
				Phase currentPhase = DataSet.Record.CurrentPhase;
				if (!currentPhase.detail.Any(Phase.Detail.EngageAttack))
				{
					if (situation == CameraSituation.CombatBegin)
					{
						CameraPosition startCamera = CombatViewer.Instance.Settings.StartCamera;
						if (startCamera == CameraPosition.NoSpecific)
						{
							startCamera = CameraPosition.SideNear;
						}

						return startCamera;
					}

					if (!situation.IsInterrupt() && !situation.IsDead())
					{
						return DataSet.Switch.CurrentCamera;
					}
				}
			}

			return CameraPosition.NoSpecific;
		}
	}
}
