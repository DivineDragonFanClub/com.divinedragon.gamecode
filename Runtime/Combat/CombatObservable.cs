using UniRx;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CombatObservable : MonoBehaviour
	{
		public Subject<Phase> OnPhaseAdvanced;
		public Subject<PhaseArray> OnAttackRightChanged;
		public Subject<AnimationEvent> OnHitPassed;
		public Subject<Unit> OnHitstopEnd;
		public Subject<Unit> OnSkipCombat;
		private void OnDestroy()
		{
			OnPhaseAdvanced = OnPhaseAdvanced.CompleteDispose();
			OnAttackRightChanged = OnAttackRightChanged.CompleteDispose();
			OnHitPassed = OnHitPassed.CompleteDispose();
			OnHitstopEnd = OnHitstopEnd.CompleteDispose();
			OnSkipCombat = OnSkipCombat.CompleteDispose();
		}

		public CombatObservable()
		{
			OnPhaseAdvanced = new Subject<Phase>();
			OnAttackRightChanged = new Subject<PhaseArray>();
			OnHitPassed = new Subject<AnimationEvent>();
			OnHitstopEnd = new Subject<Unit>();
			OnSkipCombat = new Subject<Unit>();
		}
	}
}
