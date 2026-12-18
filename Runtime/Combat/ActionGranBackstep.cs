namespace Combat
{
	internal sealed class ActionGranBackstep : ActionGranBase
	{
		public override string Name
		{
			get
			{
				return "GranBackstep";
			}
		}

		public ActionGranBackstep(Character chr) : base(chr)
		{
		}

		public override void OnEnter()
		{
			if (CombatWorld.Instance)
			{
				CombatRecord record = CombatWorld.Instance.Record;
				if (record && record.FinishStyle != (FinishStyle)1)
				{
					Phase currentPhase = record.CurrentPhase;
					if (currentPhase.IsLastAttack && currentPhase.IsDeadSomeone())
					{
						Exit();
						return;
					}
				}
			}

			TR tr = CalcDamageTR(CP);
			if (FXZ.SqrDistance(CP.Pos2D, (FXZ)tr.position) < 12.25f)
			{
				tr.position = (UnityEngine.Vector3)(CP.Pos2D + FXZ.AtoB(CP.Pos2D, (FXZ)tr.position) * 3.5f);
			}

			MoveTo((FXZ)tr.position);
		}

		public override void OnExit()
		{
			MoveEnd();
		}
	}
}
