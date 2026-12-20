namespace Combat
{
	internal sealed class ActionPostAttackBackstep : ActionBase
	{
		public override string Name
		{
			get
			{
				return "PostAttackBackstep";
			}
		}

		public ActionPostAttackBackstep(Character chr, Phase phase) : base(chr, phase)
		{
			CP.WillPlay(0x7a0e730a);
		}

		public override void OnEnter()
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance == null)
			{
				Exit();
				return;
			}

			CombatRecord record = instance.Record;
			if (record == null)
			{
				Exit();
				return;
			}

			Phase currentPhase = record.CurrentPhase;
			if (currentPhase != m_Phase)
			{
				Exit();
				return;
			}

			bool isDeadSomeone = currentPhase.IsDeadSomeone();
			bool needFinish;
			if (record.CombatStyle.NoneOf(CombatStyle.EngageAttack))
			{
				needFinish = false;
				if (!m_Phase.hitType.NoneOf(Phase.HitType.Parry) && m_Phase.Damager.WeaponStyle.IsHit())
				{
					needFinish = true;
				}

				if (!needFinish && (m_Phase.IsComboToNext || !(CP.SqDistToEnemy2D < 16f)))
				{
					needFinish = true;
				}
			}
			else
			{
				needFinish = true;
			}

			if (needFinish)
			{
				if (!isDeadSomeone)
				{
					Exit();
					return;
				}

				FinishStyle finishStyle = record.FinishStyle;
				if (finishStyle != FinishStyle.EnemyBossKilled && finishStyle != FinishStyle.PlayerKilled)
				{
					return;
				}

				Character enemy = CP.Enemy;
				if (!enemy)
				{
					return;
				}

				CharacterGameStatus gameStatus = enemy.GameStatus;
				if (gameStatus != null && !gameStatus.IsDead)
				{
					return;
				}
			}

			CP.Play(0x7a0e730a, (PlayFlags)0, -1f, -1f);
			CP.Turn.TurnToEnemy();
			CP.Observable.OnPostAttackBackstep.OnNext(CP);
			if (!isDeadSomeone)
			{
				Exit();
			}
		}

		public override void OnUpdate()
		{
			if (!CP.Enemy.IsIdle && !App.Fade.IsFadeOut())
			{
				return;
			}

			Exit();
		}
	}
}
