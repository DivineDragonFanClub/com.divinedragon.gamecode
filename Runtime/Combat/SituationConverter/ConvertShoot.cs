namespace Combat.SituationConverter
{
	public class ConvertShoot : ConverterWithUt
	{
		private readonly CameraPosition[] CameraList = new CameraPosition[4] { CameraPosition.BehindPlayer, CameraPosition.BehindEnemy, CameraPosition.BehindPlayerHigh, CameraPosition.Bird };
		private int m_LastUnused = -1;
		public ConvertShoot(CameraDataSet data) : base(data)
		{
		}

		protected override CameraPosition OnBegin()
		{
			if (IsPlayerDragon)
			{
				if (!DataSet.PosData.IsBeforeDragonChange[1] && App.Random.Combat.GetF01() < 0.1f)
				{
					return CameraPosition.BehindEnemy;
				}

				return CameraPosition.BehindPlayerDragonize;
			}

			if (IsEnemyDragon)
			{
				return CameraPosition.BehindPlayer;
			}

			if (DataSet.Record.GameStatus[2].IsValid() && App.Random.Combat.GetF01() < 0.8f)
			{
				return CameraPosition.BehindPlayerHigh;
			}

			if (App.Random.Combat.GetF01() < 0.2f)
			{
				return (IsOnDamage == Side.IsPlayerSide(AtkSide)) ? CameraPosition.CrosscutEnemy : CameraPosition.CrosscutPlayer;
			}

			int[] ratioTable = IsPlayerAttack ? new int[4]
			{
				10,
				2,
				3,
				0
			}

			: new int[4]
			{
				5,
				8,
				1,
				0
			};
			return CameraList[App.Random.Combat.GetIndex(ratioTable)];
		}

		protected override CameraPosition OnApproach()
		{
			CameraPosition last = CurrentPosition;
			bool wasCrosscut = last == CameraPosition.FullFigurePlayer || last == CameraPosition.CrosscutPlayer || last == CameraPosition.FullFigureEnemy || last == CameraPosition.CrosscutEnemy;
			if (IsFirstAttack)
			{
				if (!wasCrosscut)
				{
					return CameraPosition.NoSpecific;
				}

				return (IsOnDamage == Side.IsPlayerSide(AtkSide)) ? CameraPosition.CrosscutEnemy : CameraPosition.CrosscutPlayer;
			}

			if (!wasCrosscut && App.Random.Combat.GetF01() < 0.5f)
			{
				return CameraPosition.NoSpecific;
			}

			int[] ratioTable = IsPlayerAttack ? new int[4]
			{
				10,
				2,
				3,
				1
			}

			: new int[4]
			{
				7,
				10,
				2,
				1
			};
			return CameraList[App.Random.Combat.GetIndex(ratioTable)];
		}

		protected override CameraPosition OnDamage()
		{
			CameraPosition current = DataSet.Switch.CurrentCamera;
			if (current != CameraPosition.CriticalPlayer1 && current != CameraPosition.Selfie)
			{
				CameraPosition last = CurrentPosition;
				if (last != CameraPosition.CrosscutPlayer && last != CameraPosition.CrosscutEnemy && last != CameraPosition.FullFigureEnemy && last != CameraPosition.FullFigurePlayer)
				{
					return CameraPosition.NoSpecific;
				}
			}

			return (IsOnDamage == Side.IsPlayerSide(AtkSide)) ? CameraPosition.CrosscutEnemy : CameraPosition.CrosscutPlayer;
		}

		protected override CameraPosition OnUnusable()
		{
			m_LastUnused++;
			m_LastUnused = (m_LastUnused < CameraList.Length) ? m_LastUnused : 0;
			for (int i = 0; i < CameraList.Length; i++)
			{
				CameraPosition position = CameraList[(m_LastUnused + i) % CameraList.Length];
				DataSet.Switch[position].CheckUsable(false);
				if (DataSet.Switch[position].IsUsable)
				{
					return position;
				}
			}

			return (IsOnDamage == Side.IsPlayerSide(AtkSide)) ? CameraPosition.CrosscutEnemy : CameraPosition.CrosscutPlayer;
		}
	}
}
