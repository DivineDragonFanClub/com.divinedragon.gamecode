namespace Combat.SituationConverter
{
	public class ConvertRod : BaseConverter
	{
		private CameraPosition m_CamPos;
		private bool m_IsCrossCut;
		private int m_Target;
		public ConvertRod(CameraDataSet data) : base(data)
		{
			bool isValid0 = data.Record.GameStatus[0].IsValid();
			bool isValid1 = data.Record.GameStatus[1].IsValid();
			m_CamPos = isValid0 && isValid1 ? (DataSet.Record.CombatStyle.Any(CombatStyle.RescueDraw) ? CameraPosition.BackFigurePlayer : (App.Random.Combat.GetF01() < 0.9f ? CameraPosition.BehindPlayer : CameraPosition.BehindEnemy)) : ((data.Record.PhaseArray.Count > 0 && data.Record.PhaseArray[0].IsHeal()) || data.Record.CombatStyle.Any(CombatStyle.FullBullet) ? CameraPosition.CrosscutPlayer : CameraPosition.BackFigurePlayer);
		}

		public override CameraPosition Convert(CameraSituation style, string arg)
		{
			switch (style)
			{
				case CameraSituation.EnterDamage:
					m_Target = 1;
					break;
				case CameraSituation.CombatBegin:
				case CameraSituation.CombatEnd:
					m_Target = 0;
					break;
				case CameraSituation.LevelUp:
					m_Target = 0;
					m_IsCrossCut = true;
					break;
				case CameraSituation.Unusable:
					m_IsCrossCut = true;
					break;
			}

			if (m_IsCrossCut)
			{
				m_CamPos = m_Target == 0 ? CameraPosition.FullFigurePlayer : CameraPosition.FullFigureEnemy;
			}

			DataSet.Switch[m_CamPos].SetInverse(DataSet.Record.IsEnemyAttack, false);
			return m_CamPos;
		}
	}
}
