namespace Combat.SituationConverter
{
	public class ConvertChainGuard : BaseConverter
	{
		public ConvertChainGuard(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			Phase currentPhase = DataSet.Record.CurrentPhase;
			Phase prev = currentPhase.Prev;
			if (!currentPhase.detail.Any(Phase.Detail.ChainGrd) && (prev == null || !prev.detail.Any(Phase.Detail.ChainGrd)))
			{
				return (CameraPosition)(-1);
			}

			if (situation != CameraSituation.CombatBegin)
			{
				if (situation == CameraSituation.Unusable)
				{
					BaseCameraController controller = DataSet.Switch[CameraPosition.Bird];
					controller.SetInverse(Side.IsEnemySide(currentPhase.AttackSide), false);
					return CameraPosition.Bird;
				}

				if (prev != null)
				{
					if (situation == CameraSituation.EnterDamage || situation == CameraSituation.EnterAttack)
					{
						return DataSet.Switch.CurrentCamera;
					}

					if (situation != CameraSituation.EnterApproach)
					{
						return (CameraPosition)(-1);
					}

					CameraPosition current = DataSet.Switch.CurrentCamera;
					if (current != CameraPosition.BehindPlayer)
					{
						if (current == CameraPosition.BehindEnemy)
						{
							return CameraPosition.BehindPlayer;
						}

						if (DataSet.Record.IsEnemyAttack)
						{
							return CameraPosition.BehindEnemy;
						}

						return CameraPosition.BehindPlayer;
					}

					return CameraPosition.BehindEnemy;
				}
			}

			CameraPosition result = CameraPosition.BehindPlayer;
			if (DataSet.Record.IsEnemyAttack)
			{
				result = CameraPosition.BehindEnemy;
			}

			return result;
		}
	}
}
