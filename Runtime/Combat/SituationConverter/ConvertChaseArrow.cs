namespace Combat.SituationConverter
{
	public class ConvertChaseArrow : BaseConverter
	{
		private bool DoChase { get; set; }
		private bool IsEnd { get; set; }

		private int m_ShootCount;

		public ConvertChaseArrow(CameraDataSet data) : base(data)
		{
			DoChase = App.Random.Combat.GetF01() < 0.3f;
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			if (IsEnd)
			{
				return CameraPosition.NoSpecific;
			}

			if (!IsPlayerAttack)
			{
				if (situation == CameraSituation.EnterApproach)
				{
					return CameraPosition.BehindEnemy;
				}

				return CameraPosition.NoSpecific;
			}

			if (situation == CameraSituation.EnterApproach)
			{
				m_ShootCount++;
				if (m_ShootCount > 2 && DoChase)
				{
					DoChase = false;
					IsEnd = true;
					return IsPlayerAttack ? CameraPosition.BehindPlayer : CameraPosition.BehindEnemy;
				}

				if (m_ShootCount > 1)
				{
					if (!DoChase)
					{
						IsEnd = true;
						return IsPlayerAttack ? CameraPosition.BehindPlayer : CameraPosition.BehindEnemy;
					}

					if (m_ShootCount == 2)
					{
						DataSet.Switch[CameraPosition.Throwing].Activate();
						return CameraPosition.Throwing;
					}
				}

				return CameraPosition.Throwing;
			}

			if (situation == CameraSituation.EnterAttack || situation == CameraSituation.EnterDamage)
			{
				return CameraPosition.Throwing;
			}

			if (situation != CameraSituation.CombatBegin)
			{
				return CameraPosition.NoSpecific;
			}

			return CameraPosition.Throwing;
		}
	}
}
