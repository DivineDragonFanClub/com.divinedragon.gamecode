using UnityEngine;

namespace Combat
{
	internal sealed class ActionGranFarAttack : ActionGranBase
	{
		private float m_WorldHitTime;
		public override string Name
		{
			get
			{
				return "GranFarAttack";
			}
		}

		public ActionGranFarAttack(Character chr, float worldHitTime) : base(chr)
		{
			m_WorldHitTime = worldHitTime;
		}

		public override void OnEnter()
		{
			Character ghr = CP;
			bool attackC = ghr.Master.PlayingHash == -0x530f334a;
			if (!ghr.Aura.IsVisible)
			{
				UnityEngine.Transform t = ghr.transform;
				TR tr = CalcAttackTR(CP);
				t.SetTR(tr);
				ghr.Aura.Appear();
			}
			else if (attackC)
			{
				ghr.Aura.Disappear();
			}

			ghr.Launcher.OnHitTimePredicted(m_WorldHitTime);
			CombinationHit combinationHit = new CombinationHit();
			combinationHit.Calc(ghr, m_WorldHitTime, false);
			combinationHit.PlayPerfectTiming(m_ActionDisposer, () =>
			{
				if (attackC)
				{
					UnityEngine.Transform t = ghr.transform;
					TR attackTR = CalcAttackTR(CP);
					t.SetTR(attackTR);
					ghr.Aura.Appear();
				}

				CharacterIKAim component = ghr.GetComponent<CharacterIKAim>();
				if ((object)component != null)
				{
					component.AimOn();
				}
			});
			System.IDisposable disposable = UniRx.ObservableExtensions.Subscribe(UniRx.Observable.FirstOrDefault(CP.Enemy.Observable.OnActionDamage), delegate (UnityEngine.AnimationEvent e)
			{
				Throwing componentInChildren = ghr.GetComponentInChildren<Throwing>();
				if (componentInChildren)
				{
					componentInChildren.FlyingHitReaction(CP.Phase);
				}
			});
			UniRx.DisposableExtensions.AddTo(disposable, m_ActionDisposer);
		}
	}
}
