using UniRx;
using UnityEngine;

namespace Combat
{
	public abstract class Decorator
	{
		protected int m_Side;
		public Phase m_Phase { get; protected set; }

		protected CompositeDisposable m_ActionDisposer;
		public abstract string Name { get; }

		public Character m_Master
		{
			get
			{
				return CombatWorld.Instance.Characters[m_Side];
			}
		}

		public void Activate(int side, Phase phase, CompositeDisposable cd)
		{
			m_Side = side;
			m_Phase = phase;
			m_ActionDisposer = cd;
		}

		public void UseOnArrivalTimePredicted()
		{
			CombatWorld.Instance.Characters[m_Side].Observable.OnArrivalTimePredicted.FirstOrDefault().Subscribe(delegate ((float, int) pair)
			{
				OnArrivalTimePredicted_(pair.Item1);
			}).AddTo(m_ActionDisposer);
		}

		public void UseOnEnemyDamage()
		{
			Character enemy = Side.ToEnemyChr(m_Side);
			if ((object)enemy != null)
			{
				enemy.Observable.OnActionDamage.FirstOrDefault().Subscribe(delegate (AnimationEvent ev)
				{
					OnEnemyDamage_(ev);
				}).AddTo(m_ActionDisposer);
			}
		}

		public virtual void OnEnter()
		{
		}

		public virtual void OnEnterAttack()
		{
		}

		public virtual void OnUpdate()
		{
		}

		public virtual void OnExit()
		{
		}

		public virtual void OnArrivalTimePredicted_(float worldArrivalTime)
		{
		}

		public virtual void OnHitPassed(AnimationEvent ev)
		{
		}

		public virtual void OnEnemyDamage_(AnimationEvent ev)
		{
		}

		protected Decorator()
		{
		}
	}
}
