using System.Runtime.InteropServices;
using UnityEngine;

namespace Combat
{
	internal abstract class ActionObservable : ActionDisposerHolder
	{
		protected ActionObservable([Optional] Character chr, [Optional] Phase phase) : base(chr, phase)
		{
		}

		public override void OnEnter()
		{
			Decorators decorators = m_Phase.Decorators;
			if (decorators)
			{
				foreach (Decorator decorator in decorators)
				{
					decorator.Activate(CP.Side, m_Phase, m_ActionDisposer);
					decorator.OnEnter();
				}
			}
		}

		public override void OnUpdate()
		{
			Decorators decorators = m_Phase.Decorators;
			if (decorators)
			{
				foreach (Decorator decorator in decorators)
				{
					decorator.OnUpdate();
				}
			}
		}

		public override void OnExit()
		{
			Decorators decorators = m_Phase.Decorators;
			if (decorators)
			{
				foreach (Decorator decorator in decorators)
				{
					decorator.OnExit();
				}
			}

			base.OnExit();
		}

		protected virtual void OnEnterAttack()
		{
			Decorators decorators = m_Phase.Decorators;
			if (decorators)
			{
				foreach (Decorator decorator in decorators)
				{
					decorator.OnEnterAttack();
				}
			}
		}

		protected virtual void OnHitPassed(AnimationEvent ev)
		{
			Decorators decorators = m_Phase.Decorators;
			if (decorators)
			{
				foreach (Decorator decorator in decorators)
				{
					decorator.OnHitPassed(ev);
				}
			}
		}
	}
}
