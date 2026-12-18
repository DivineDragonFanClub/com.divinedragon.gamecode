namespace Combat.SituationConverter
{
	public abstract class ConverterWithUt : BaseConverter
	{
		protected Character m_Chr;
		protected Phase m_Phase;
		public static int AtkSide;
		public static bool IsOnDamage { get; private set; }

		private bool? m_IsPlayerDragon;
		private bool? m_IsEnemyDragon;
		private static CameraPosition m_LastCam;

		public bool IsPlayerDragon
		{
			get
			{
				if (!m_IsPlayerDragon.HasValue)
				{
					bool isBigDragon = DataSet.Record.GameStatus[0].Appearance.IsBigDragon;
					m_IsPlayerDragon = new bool? (isBigDragon);
					return isBigDragon;
				}

				return m_IsPlayerDragon.GetValueOrDefault();
			}
		}

		public bool IsEnemyDragon
		{
			get
			{
				if (!m_IsEnemyDragon.HasValue)
				{
					bool isBigDragon = DataSet.Record.GameStatus[1].Appearance.IsBigDragon;
					m_IsEnemyDragon = new bool? (isBigDragon);
					return isBigDragon;
				}

				return m_IsEnemyDragon.GetValueOrDefault();
			}
		}

		public static bool IsFullFigure
		{
			get
			{
				CameraPosition lastCam = m_LastCam;
				if (lastCam == CameraPosition.FullFigurePlayer || lastCam == CameraPosition.CrosscutPlayer)
				{
					return true;
				}

				return lastCam == CameraPosition.FullFigureEnemy || lastCam == CameraPosition.CrosscutEnemy;
			}
		}

		protected CameraPosition CurrentPosition
		{
			get
			{
				return DataSet.Switch.CurrentCamera;
			}
		}

		public ConverterWithUt(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			(m_Chr, m_Phase) = CombatWorld.GetChrAndPhase();
			if (m_Chr == null || m_Phase == null)
			{
				AtkSide = 0;
				IsOnDamage = false;
				if (situation == CameraSituation.CombatBegin)
				{
					return CameraPosition.BehindPlayer;
				}

				return CameraPosition.NoSpecific;
			}

			CameraPosition currentCamera = DataSet.Switch.CurrentCamera;
			if (currentCamera != CameraPosition.Selfie)
			{
				m_LastCam = currentCamera;
			}

			switch (situation)
			{
				case CameraSituation.EnterApproach:
					AtkSide = Side.ToMaster(m_Chr.Side);
					IsOnDamage = false;
					return OnApproach();
				case CameraSituation.EnterAttack:
					IsOnDamage = false;
					return OnAttack();
				case CameraSituation.EnterDamage:
					IsOnDamage = true;
					return OnDamage();
				case CameraSituation.CombatBegin:
					AtkSide = Side.ToMaster(m_Chr.Side);
					IsOnDamage = false;
					return OnBegin();
				case CameraSituation.CombatEnd:
					IsOnDamage = false;
					return OnEnd();
				case CameraSituation.Unusable:
					return OnUnusable();
				default:
					return CameraPosition.NoSpecific;
			}
		}

		protected virtual CameraPosition OnBegin()
		{
			return Combat.CameraPosition.NoSpecific;
		}

		protected virtual CameraPosition OnApproach()
		{
			return Combat.CameraPosition.NoSpecific;
		}

		protected virtual CameraPosition OnAttack()
		{
			return Combat.CameraPosition.NoSpecific;
		}

		protected virtual CameraPosition OnDamage()
		{
			return Combat.CameraPosition.NoSpecific;
		}

		protected virtual CameraPosition OnUnusable()
		{
			return Combat.CameraPosition.NoSpecific;
		}

		protected virtual CameraPosition OnEnd()
		{
			return Combat.CameraPosition.NoSpecific;
		}
	}
}
