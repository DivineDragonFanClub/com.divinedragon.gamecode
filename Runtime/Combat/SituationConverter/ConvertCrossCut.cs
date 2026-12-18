namespace Combat.SituationConverter
{
	public class ConvertCrossCut : ConverterWithUt
	{
		private bool m_IsEnded;
		public ConvertCrossCut(CameraDataSet data) : base(data)
		{
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			return base.Convert(situation, arg);
		}

		protected override CameraPosition OnBegin()
		{
			bool isOnDamage = IsOnDamage;
			bool isPlayerSide = Side.IsPlayerSide(AtkSide);
			bool[] isBeforeDragonChange = base.DataSet.PosData.IsBeforeDragonChange;
			if (isBeforeDragonChange[0])
			{
				return CameraPosition.CrosscutPlayer;
			}

			if (isOnDamage == isPlayerSide || isBeforeDragonChange[1])
			{
				return CameraPosition.CrosscutEnemy;
			}

			return CameraPosition.CrosscutPlayer;
		}

		protected override CameraPosition OnApproach()
		{
			if (m_IsEnded)
			{
				return OnEnd();
			}

			if (IsOnDamage == Side.IsPlayerSide(AtkSide))
			{
				return CameraPosition.CrosscutEnemy;
			}

			return CameraPosition.CrosscutPlayer;
		}

		protected override CameraPosition OnAttack()
		{
			if (m_IsEnded)
			{
				return OnEnd();
			}

			if (IsOnDamage == Side.IsPlayerSide(AtkSide))
			{
				return CameraPosition.CrosscutEnemy;
			}

			return CameraPosition.CrosscutPlayer;
		}

		protected override CameraPosition OnDamage()
		{
			if (m_IsEnded)
			{
				return OnEnd();
			}

			CameraPosition position;
			BaseCameraController controller;
			if (base.DataSet.Record.CurrentPhase.IsDeadSomeone() && !base.DataSet.Record.CurrentPhase.IsSuicide())
			{
				CharacterGameStatus gs = base.DataSet.Record.GameStatus[Side.ToMaster(Side.ToEnemy(AtkSide))];
				if (gs.IsValid())
				{
					CharacterAppearance appearance = gs.Appearance;
					position = CameraPosition.Die;
					if (appearance != null)
					{
						position = appearance.IsBigDragon ? CameraPosition.DieBigDragon : CameraPosition.Die;
					}
				}
				else
				{
					position = CameraPosition.Die;
				}

				controller = base.DataSet.Switch[position];
			}
			else
			{
				if (!base.DataSet.Record.CombatStyle.All(CombatStyle.LastBoss))
				{
					if (IsOnDamage != Side.IsPlayerSide(AtkSide))
					{
						return CameraPosition.CrosscutPlayer;
					}

					return CameraPosition.CrosscutEnemy;
				}

				position = CameraPosition.FullFigureLastBoss2;
				controller = base.DataSet.Switch[position];
			}

			controller.SetInverse(Side.IsPlayerSide(AtkSide), false);
			return position;
		}

		protected override CameraPosition OnEnd()
		{
			m_IsEnded = true;
			if (base.DataSet.Record.FinishStyle != FinishStyle.BothAlive)
			{
				return CameraPosition.NoSpecific;
			}

			return CameraPosition.CrosscutPlayer;
		}
	}
}
