namespace Combat
{
	internal sealed class ActionGranDamage : ActionGranBase
	{
		private float m_TimeToEraseInAir;
		public override string Name
		{
			get
			{
				return "GranDamage";
			}
		}

		public ActionGranDamage(Character chr) : base(chr)
		{
			m_TimeToEraseInAir = float.MaxValue;
		}

		public override void OnEnter()
		{
			Phase phase = CP.Phase;
			int hash;
			if (phase.hitType.Any(Phase.HitType.Miss系))
			{
				if (!(CP.SqDistToPartner2D < 6.25f))
				{
					Exit();
					return;
				}

				hash = CP.IsLeftInScreenSpace ? Hash.EvasionL : Hash.EvasionR;
			}
			else if (phase.hitType.Any(Phase.HitType.Guard系))
			{
				hash = Hash.Guard;
			}
			else
			{
				bool isDead = phase.IsDeadDamager();
				CharacterAnimset animSet = CP.Builder.Appearance.AnimSet;
				if (isDead)
				{
					hash = animSet.SelectRandom(0, Hash.DieB, Hash.DieL, Hash.DieR);
					if (hash == 0)
					{
						hash = animSet.SelectRandom(0, Hash.DamageHigh, Hash.DamageMidB);
					}

					m_TimeToEraseInAir = 0.6f;
				}
				else
				{
					// Blob <PrivateImplementationDetails>.9CE72628 from global-metadata.dat (decomp printed { DamageHigh, DamageMidDU, DamageMidUD })
					hash = animSet.SelectRandom(0, new int[3] { Hash.DamageMidB, Hash.DamageMidDU, Hash.DamageMidUD });
				}

				if (hash == 0)
				{
					Exit();
					return;
				}
			}

			CP.Play(hash, (PlayFlags)0, -1f, -1f);
			CP.Turn.SetDir(CP.Master.DirToEnemy2D);
			UnityEngine.Vector3 position = CP.Joint.lookAt_loc_position;
			UnityEngine.Quaternion rotation = UnityEngine.Quaternion.identity;
			TR tr = new TR(position, rotation);
		}

		public override void OnUpdate()
		{
			m_TimeToEraseInAir -= CP.Timespace.DeltaTime;
			if (m_TimeToEraseInAir < 0f)
			{
				m_TimeToEraseInAir = float.MaxValue;
				CP.Aura.Disappear(0f, false);
			}

			if (CP.IsIdle)
			{
				Exit();
			}
		}

		public override void OnExit()
		{
			if (m_TimeToEraseInAir > 0f && m_TimeToEraseInAir < 1f)
			{
				m_TimeToEraseInAir = float.MaxValue;
				CP.Aura.Disappear(0f, false);
			}
		}
	}
}
