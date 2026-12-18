namespace Combat.SituationConverter
{
	public class ConvertTraining : BaseConverter
	{
		private bool m_IsWinning;
		public ConvertTraining(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			if (!m_IsWinning)
			{
				if (situation != CameraSituation.CombatEnd)
				{
					return CameraPosition.SideNear;
				}

				if (DataSet.Record.Calculator.GetDeadSide() != App.BattleSide.Type.Defense)
				{
					return CameraPosition.SideNear;
				}

				m_IsWinning = true;
			}

			return CameraPosition.WinOrbital;
		}
	}
}
