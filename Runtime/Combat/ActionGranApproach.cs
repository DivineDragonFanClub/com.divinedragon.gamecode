namespace Combat
{
	internal sealed class ActionGranApproach : ActionGranBase
	{
		private float m_WorldArrivalTime;
		public override string Name
		{
			get
			{
				return "GranApproach";
			}
		}

		public static bool IsAvailable(Character chr, float worldArrivalTIme)
		{
			if (worldArrivalTIme != 0f)
			{
				if (chr.Master.WeaponStyle == WeaponStyle.Hit || chr.WeaponStyle != WeaponStyle.Hit)
				{
					TR tr = CalcAttackTR(chr);
					FXZ target = tr.position;
					FXZ pos = chr.Pos2D;
					float masterSqr = FXZ.SqrDistance(pos, chr.Master.Pos2D);
					float targetSqr = FXZ.SqrDistance(pos, target);
					if (masterSqr <= 1f || 9f <= targetSqr)
					{
						return 0.16666667f <= worldArrivalTIme - CombatTimespace.Time;
					}
				}
			}

			return false;
		}

		public ActionGranApproach(Character chr, float worldArrivalTime) : base(chr)
		{
			m_WorldArrivalTime = worldArrivalTime;
		}

		public override void OnEnter()
		{
			float remaining = m_WorldArrivalTime - CombatTimespace.Time;
			if (0.4f <= remaining)
			{
				TR tr = CalcAttackTR(CP);
				FXZ target = tr.position;
				if (1f <= FXZ.SqrDistance(CP.Pos2D, target))
				{
					if (UnityEngine.Mathf.Abs(tr.position.y - CP.transform.position.y) <= 2f)
					{
						FXZ goal = tr.position;
						float distance = RunTo(goal);
						if (distance <= 0f)
						{
							return;
						}

						CP.Timespace.PerAnimationPlaybackRate = distance / remaining;
						return;
					}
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
