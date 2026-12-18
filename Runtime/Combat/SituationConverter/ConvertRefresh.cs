namespace Combat.SituationConverter
{
	public class ConvertRefresh : BaseConverter
	{
		private bool m_IsFinished;
		public ConvertRefresh(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			if (situation != CameraSituation.Unusable)
			{
				if (situation == CameraSituation.LevelUp && !IsFramingPlayer())
				{
					return CameraPosition.FullFigurePlayer;
				}

				if (m_IsFinished)
				{
					return DataSet.Switch.CurrentCamera;
				}

				CombatRecord record = DataSet.Record;
				Phase currentPhase = record.CurrentPhase;
				if (record.GameStatus[1].IsValid())
				{
					CharacterGameStatus[] gameStatus = DataSet.Record.GameStatus;
					CharacterGameStatus status = gameStatus[Side.ToMaster(currentPhase.IsPlayerSideAttack ? 1 : 0)];
					CameraPosition dieCamera;
					if (status.IsValid() && status.Appearance != null && status.Appearance.IsBigDragon)
					{
						dieCamera = CameraPosition.DieBigDragon;
					}
					else
					{
						dieCamera = CameraPosition.Die;
					}

					if (situation == CameraSituation.DeadPlayer)
					{
						return dieCamera;
					}

					if (situation == CameraSituation.CombatEnd)
					{
						m_IsFinished = true;
						if (DataSet.Record.FinishStyle == FinishStyle.BothAlive)
						{
							CameraSwitch cameraSwitch = DataSet.Switch;
							BaseCameraController current = cameraSwitch[cameraSwitch.CurrentCamera];
							if (!(current == null) && current.GetCameraTargets().Length < 2)
							{
								return CameraPosition.BehindPlayer;
							}
						}
						else
						{
							if (DataSet.Record.FinishStyle == FinishStyle.PlayerKilled)
							{
								return dieCamera;
							}

							if (DataSet.Record.FinishStyle == FinishStyle.EnemyBossKilled || DataSet.Record.FinishStyle == FinishStyle.LastBossKilled)
							{
								BaseCameraController dieController = DataSet.Switch[dieCamera];
								dieController.SetInverse(true, false);
								return dieCamera;
							}

							if (DataSet.Record.FinishStyle == FinishStyle.EnemyKilled)
							{
								CharacterGameStatus[] statuses = DataSet.Record.GameStatus;
								CameraPosition winCamera = statuses[0].Appearance.IsBigDragon ? CameraPosition.WinOrbitalBigDragon : CameraPosition.WinOrbital;
								CameraDataSet dataSet = DataSet;
								if (!dataSet.PosData.IsReverse)
								{
									return winCamera;
								}

								BaseCameraController winController = dataSet.Switch[winCamera];
								winController.SetInverse(false, true);
								return winCamera;
							}
						}
					}
					else if (situation == CameraSituation.DeadBoss)
					{
						BaseCameraController bossController = DataSet.Switch[dieCamera];
						bossController.SetInverse(true, false);
						return dieCamera;
					}
				}
			}

			return CameraPosition.NoSpecific;
		}

		private bool IsFramingPlayer()
		{
			CameraSwitch cameraSwitch = DataSet.Switch;
			BaseCameraController controller = cameraSwitch[cameraSwitch.CurrentCamera];
			if (controller == null)
			{
				return true;
			}

			int[] targets = controller.GetCameraTargets();
			for (int i = 0; i < targets.Length; i++)
			{
				if (targets[i] == 0)
				{
					return true;
				}
			}

			return false;
		}
	}
}
