namespace Combat.SituationConverter
{
	public class ConvertBrawl : ConverterWithUt
	{
		private enum State
		{
			None,
			Autoから初撃,
			Behindから初撃
		}

		private State m_State;
		public ConvertBrawl(CameraDataSet data) : base(data)
		{
		}

		protected override CameraPosition OnBegin()
		{
			if (!IsPlayerDragon)
			{
				if (IsEnemyDragon)
				{
					m_State = State.Behindから初撃;
					return CameraPosition.BehindPlayer;
				}

				if (App.Random.Combat.GetF01() >= 0.2f)
				{
					m_State = State.Behindから初撃;
					return m_Phase.IsPlayerSideAttack ? CameraPosition.BehindPlayer : CameraPosition.BehindEnemy;
				}

				m_State = State.Autoから初撃;
				return CameraPosition.Auto;
			}

			m_State = State.Behindから初撃;
			bool? isBigDragon = DataSet.Record.GameStatus[1]?.Appearance?.IsBigDragon;
			if (0.1f <= App.Random.Combat.GetF01())
			{
				return CameraPosition.BehindPlayerDragonize;
			}

			return CameraPosition.BehindEnemy;
		}

		protected override CameraPosition OnApproach()
		{
			if (m_Phase.Prev != null)
			{
				float value = App.Random.Combat.GetF01();
				if (value < 0.15f)
				{
					// Blob <PrivateImplementationDetails>.F2738336 from global-metadata.dat (decomp printed { SideNear, SideLookup, SideHigh })
					CameraPosition[] positions = new CameraPosition[3]
					{
						CameraPosition.BehindPlayer,
						CameraPosition.Auto,
						CameraPosition.BehindEnemy
					};
					return positions[App.Random.Combat.GetValue(positions.Length)];
				}
			}

			return CameraPosition.NoSpecific;
		}

		protected override CameraPosition OnAttack()
		{
			if (m_State != State.Autoから初撃)
			{
				if (m_State != State.Behindから初撃 || !(App.Random.Combat.GetF01() < 0.9f))
				{
					return CameraPosition.NoSpecific;
				}
			}

			m_State = State.None;
			AutoCamera autoCamera = DataSet.Switch[CameraPosition.Auto] as AutoCamera;
			autoCamera.ChangeCut();
			return CameraPosition.Auto;
		}

		protected override CameraPosition OnDamage()
		{
			return Combat.CameraPosition.NoSpecific;
		}

		protected override CameraPosition OnUnusable()
		{
			// Blob <PrivateImplementationDetails>.6F2420AA from global-metadata.dat (decomp printed { BehindPlayer, BehindPlayerLong, BehindPlayerHigh, BehindPlayerLookup })
			CameraPosition[] positions = new CameraPosition[4]
			{
				CameraPosition.BehindPlayer,
				CameraPosition.Auto,
				CameraPosition.BehindEnemy,
				CameraPosition.Bird
			};
			for (int i = 0; i < positions.Length; i++)
			{
				CameraPosition position = positions[i];
				BaseCameraController controller = DataSet.Switch[position];
				if (controller)
				{
					controller.CheckUsable(false);
					if (controller.IsUsable)
					{
						return position;
					}
				}
			}

			return CameraPosition.Overhead;
		}
	}
}
