namespace Combat.SituationConverter
{
	public class ConvertJobIntro : BaseConverter
	{
		private enum State
		{
			BeforeCritical,
			CriticalNow,
			AfterCritical,
			End
		}

		private State m_State;
		public ConvertJobIntro(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			if (m_State == State.End)
			{
				return CameraPosition.WinOrbital;
			}

			if (situation < (CameraSituation)33)
			{
				if (situation == CameraSituation.SignalStart)
				{
					m_State = State.CriticalNow;
					if (arg.IsNull())
					{
						return CameraPosition.NoSpecific;
					}

					if (arg.IndexOf(',') >= 0)
					{
						string[] names = arg.Split(',');
						int index = App.Random.Combat.GetMinMax(0, names.Length - 1);
						arg = names[index].Trim();
					}

					if (!System.Enum.TryParse<CameraPosition>(arg.Substring(5), true, out var _))
					{
						return CameraPosition.NoSpecific;
					}

					return CameraPosition.Transition;
				}

				if (situation == CameraSituation.SignalStop)
				{
					m_State = State.AfterCritical;
					return CameraPosition.BehindPlayer;
				}
			}
			else
			{
				if (situation == CameraSituation.CombatEnd)
				{
					DataSet.PosData.Initialize(DataSet.PosData.CharaArray);
					m_State = State.End;
					return CameraPosition.WinOrbital;
				}

				if (situation == CameraSituation.LevelUp)
				{
					m_State = State.AfterCritical;
					return CameraPosition.BehindPlayer;
				}
			}

			if (m_State == State.CriticalNow)
			{
				return DataSet.Switch.CurrentCamera;
			}

			if (m_State != State.AfterCritical)
			{
				return CameraPosition.FullFigurePlayer;
			}

			return CameraPosition.BehindPlayer;
		}
	}
}
