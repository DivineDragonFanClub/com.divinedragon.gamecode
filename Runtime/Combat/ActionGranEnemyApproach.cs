namespace Combat
{
	internal sealed class ActionGranEnemyApproach : ActionGranBase
	{
		private float m_WorldArrivalTime;
		public override string Name
		{
			get
			{
				return "GranEnemyAttack";
			}
		}

		public ActionGranEnemyApproach(Character chr, float worldArrivalTime) : base(chr)
		{
			m_WorldArrivalTime = worldArrivalTime;
		}

		public override void OnEnter()
		{
			TR tr = default(TR);
			if (m_WorldArrivalTime != 0f)
			{
				tr = CalcDamageTR(CP);
				if (!(FXZ.SqrDistance(CP.Pos2D, tr.position) < 2.25f))
				{
					MoveTo(tr.position);
					return;
				}
			}

			Exit();
		}

		public override void OnExit()
		{
			MoveEnd();
		}
	}
}
