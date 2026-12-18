namespace Combat.SituationConverter
{
	public class ConvertFortress : ConverterWithUt
	{
		private CameraPosition m_LastCameraPos;
		public ConvertFortress(CameraDataSet data) : base(data)
		{
		}

		protected override CameraPosition OnBegin()
		{
			m_LastCameraPos = CameraPosition.BehindPlayerHigh;
			return m_LastCameraPos;
		}

		protected override CameraPosition OnApproach()
		{
			if (!IsFullFigure && App.Random.Combat.GetF01() > 0.6f)
			{
				return DataSet.Switch.CurrentCamera;
			}

			float startY = DataSet.Record.Location[0].y;
			float endY = DataSet.Record.Location[1].y;
			CharacterGameStatus status = DataSet.Record.GameStatus[startY <= endY ? 1 : 0];
			CameraPosition next;
			if (!status.Unit.Job.IsFly() && !status.Unit.GetStatus().Test(App.Unit.Status.Engaging))
			{
				if (DataSet.Switch.CurrentCamera == m_LastCameraPos)
				{
					next = (startY <= endY) ? CameraPosition.BehindPlayer : CameraPosition.BehindEnemy;
				}
				else
				{
					next = CameraPosition.BehindPlayerHigh;
				}
			}
			else
			{
				if (App.Random.Combat.GetF01() < 0.5f)
				{
					DataSet.Switch[CameraPosition.BehindFortFlying].SetInverse(!IsPlayerAttack, false);
				}

				next = CameraPosition.BehindFortFlying;
			}

			m_LastCameraPos = next;
			return next;
		}

		protected override CameraPosition OnUnusable()
		{
			return m_LastCameraPos;
		}
	}
}
