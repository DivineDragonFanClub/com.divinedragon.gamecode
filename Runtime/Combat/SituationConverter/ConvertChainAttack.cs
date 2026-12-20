namespace Combat.SituationConverter
{
	public class ConvertChainAttack : BaseConverter
	{
		private int m_LastChainAttackID = -1;
		private bool m_IsEnemyEngageAttack;
		private bool m_IsChainBegun;
		private bool m_IsAttacking;
		private bool m_IsChainFinished;
		public ConvertChainAttack(CameraDataSet data) : base(data)
		{
			m_IsEnemyEngageAttack = data.Record.IsEnemyAttack && data.Record.CombatStyle.Any(CombatStyle.EngageAttack);
			m_IsChainBegun = false;
			m_IsChainFinished = false;
		}

		public override CameraPosition Convert(CameraSituation situation, string arg)
		{
			bool wasBegun = m_IsChainBegun;
			m_IsChainBegun = situation == CameraSituation.ChainAttack || wasBegun;
			if (!m_IsChainFinished)
			{
				if (Side.IsChainAtk(DataSet.Record.AttackRight) && CombatWorld.Instance.Skip.IsSkipped)
				{
					UnityEngine.Debug.LogWarning("チェインアタック中にスキップされたので、チェインアタック用カメラ処理を無効化。");
					m_IsChainFinished = true;
				}

				if (!m_IsChainBegun)
				{
					return CameraPosition.NoSpecific;
				}
			}
			else if (situation != CameraSituation.ChainAttack && !wasBegun)
			{
				return CameraPosition.NoSpecific;
			}

			if (m_IsChainFinished)
			{
				return CameraPosition.NoSpecific;
			}

			if (!Side.IsChainAtk(DataSet.Record.AttackRight))
			{
				m_IsChainFinished = true;
				Phase currentPhase = DataSet.Record.CurrentPhase;
				if (CombatWorld.Instance.Characters[currentPhase.AttackSide].Builder.IsBrawl)
				{
					return CameraPosition.Auto;
				}

				return CameraPosition.BehindPlayer;
			}

			if (situation == CameraSituation.CombatBegin)
			{
				CameraPosition position = CameraPosition.BehindPlayer;
				if (DataSet.Record.IsEnemyAttack)
				{
					position = CameraPosition.BehindEnemy;
				}

				if (m_IsEnemyEngageAttack)
				{
					DataSet.Switch[position].SetInverse(true, true);
				}

				m_IsAttacking = false;
				return position;
			}

			if (!m_IsAttacking)
			{
				if (situation != CameraSituation.ChainAttack)
				{
					return DataSet.Switch.CurrentCamera;
				}

				m_IsAttacking = true;
				return AttackCam();
			}

			if (situation == CameraSituation.Unusable)
			{
				return AttackCam();
			}

			if (situation != CameraSituation.EnterDamage)
			{
				return DataSet.Switch.CurrentCamera;
			}

			m_IsAttacking = false;
			return DamageCam();
		}

		private CameraPosition AttackCam()
		{
			int id;
			do
			{
				id = App.Random.Combat.GetMinMax(0, 2);
			}
			while (id == m_LastChainAttackID);
			m_LastChainAttackID = id;
			CameraPosition position = (CameraPosition)(id + 901);
			DataSet.Switch[position].SetInverse(DataSet.Record.IsEnemyAttack, m_IsEnemyEngageAttack);
			return position;
		}

		private CameraPosition DamageCam()
		{
			if (m_LastChainAttackID == 0)
			{
				if (!CombatWorld.Instance.Characters[DataSet.Record.AttackRight].Builder.IsBrawl)
				{
					if (DataSet.Record.IsEnemyAttack || !DataSet.Record.CombatStyle.Any(CombatStyle.LastBoss))
					{
						DataSet.Switch[CameraPosition.ChainAttack1].SetInverse(!DataSet.Record.IsEnemyAttack, m_IsEnemyEngageAttack);
						return CameraPosition.ChainAttack1;
					}

					DataSet.Switch[CameraPosition.FullFigureLastBoss2].SetInverse(true, false);
					return CameraPosition.FullFigureLastBoss2;
				}
			}

			if (m_LastChainAttackID == 2)
			{
				Character character = CombatWorld.Instance.Characters[DataSet.Record.AttackRight];
				CharacterBuilder builder = character?.Builder;
				if (builder != null && builder.IsBrawl && (builder.Appearance == null || !builder.Appearance.IsBigDragon))
				{
					bool isPlayerSide = Side.IsPlayerSide(DataSet.Record.AttackRight);
					if (!isPlayerSide || !DataSet.Record.CombatStyle.Any(CombatStyle.LastBoss))
					{
						DataSet.Switch[CameraPosition.ChainAttack4].SetInverse(!isPlayerSide, m_IsEnemyEngageAttack);
						return CameraPosition.ChainAttack4;
					}

					DataSet.Switch[CameraPosition.FullFigureLastBoss1].SetInverse(false, false);
					return CameraPosition.FullFigureLastBoss1;
				}
			}

			return DataSet.Switch.CurrentCamera;
		}
	}
}
