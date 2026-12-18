namespace Combat
{
	internal sealed class ActionGranNearAttack : ActionGranBase
	{
		private float m_WorldHitTime;
		private float m_Life;
		public override string Name
		{
			get
			{
				return "GranNearAttack";
			}
		}

		public ActionGranNearAttack(Character chr, float worldHitTime) : base(chr)
		{
			m_WorldHitTime = worldHitTime;
			m_Life = float.MaxValue;
		}

		public override void OnEnter()
		{
			TR tr = CalcAttackTR(CP);
			FXZ attackPos = tr.position;
			if (FXZ.SqrDistance(attackPos, CP.Pos2D) > 20.25f || IsSkyLandCombat || CP.Master.PlayingHash == -1393505098)
			{
				CP.Aura.Disappear(0f, false);
			}

			CombinationHit combinationHit = new CombinationHit();
			combinationHit.Calc(CP, m_WorldHitTime, false);
			CP.Turn.TurnToEnemy();
			combinationHit.PlayPerfectTiming(m_ActionDisposer, () =>
			{
				if (CP.IsVisible)
				{
					return;
				}

				CP.AdjustGroundLevelTo(1);
				CP.GroundLevel = tr.position.y;
				CP.Move.WarpTo(tr.position);
				CP.Turn.SetToEnemy();
				CP.Aura.Appear(false);
			}, (Character hitter) =>
			{
				m_Life = 0.26666668f;
				if (FXZ.SqrDistance(CP.Pos2D, CP.Master.Pos2D) < 1f)
				{
					CP.Play(GetEvasionHash(), 0, -1f, -1f);
				}
			});
		}

		public override void OnUpdate()
		{
			m_Life -= CP.Timespace.DeltaTime;
			if (m_Life < 0f)
			{
				Exit();
				Character character = CP;
				if ((int)character.Master.WeaponStyle != 1 && (int)character.WeaponStyle == 1)
				{
					CP.Aura.Disappear(0f, false);
					return;
				}
			}
		}
	}
}
