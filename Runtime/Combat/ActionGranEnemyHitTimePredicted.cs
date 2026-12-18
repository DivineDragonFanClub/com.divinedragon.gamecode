namespace Combat
{
	internal sealed class ActionGranEnemyHitTimePredicted : ActionGranBase
	{
		private float m_WorldHitTime;
		public override string Name
		{
			get
			{
				return "EnemyHitTimePredicted";
			}
		}

		public ActionGranEnemyHitTimePredicted(Character chr, float worldHitTime) : base(chr)
		{
			m_WorldHitTime = worldHitTime;
		}

		public override void OnEnter()
		{
			float worldHitTime = m_WorldHitTime;
			float time = CombatTimespace.Time;
			TR tr = CalcDamageTR(CP);
			if (FXZ.SqrDistance(CP.Pos2D, tr.position) > 25f)
			{
				MoveTo(tr.position);
				System.IDisposable disposable = Kaneko.DoLater(worldHitTime - time + -0.5f, () => MoveEnd());
				UniRx.DisposableExtensions.AddTo<System.IDisposable>(disposable, m_ActionDisposer);
			}
		}
	}
}
