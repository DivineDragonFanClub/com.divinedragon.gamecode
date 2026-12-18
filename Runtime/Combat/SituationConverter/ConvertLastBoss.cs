namespace Combat.SituationConverter
{
	public class ConvertLastBoss : BaseConverter
	{
		public ConvertLastBoss(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			Character[] characters = CombatWorld.Instance.Characters;
			if (characters[0] == null)
			{
				if (situation == CameraSituation.DeadBoss)
				{
					return CameraPosition.Selfie;
				}

				if (DataSet.Switch.CurrentCamera == CameraPosition.Selfie)
				{
					return CameraPosition.Selfie;
				}
			}
			else if (situation == CameraSituation.DeadBoss)
			{
				return CameraPosition.Selfie;
			}

			if (situation == CameraSituation.Unusable)
			{
				return CameraPosition.BehindPlayerLastBoss;
			}

			if (situation == CameraSituation.CombatBegin && DataSet.Record.CombatStyle.Any(CombatStyle.PreTalk))
			{
				return CameraPosition.BehindPlayerLastBoss;
			}

			Phase currentPhase = DataSet.Record.CurrentPhase;
			if (!situation.IsInterrupt() && !Side.IsChainAtk(currentPhase.AttackSide))
			{
				return CameraPosition.BehindPlayerLastBoss;
			}

			return (CameraPosition)(-1);
		}
	}
}
