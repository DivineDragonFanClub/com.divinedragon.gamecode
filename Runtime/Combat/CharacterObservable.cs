using System;
using UniRx;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterObservable : IDisposable
	{
		private Character CP;
		public Subject<Character> OnSetupDone = new Subject<Character>();
		public Subject<int> OnAnimChanged = new Subject<int>();
		public Subject<(float, int)> OnArrivalTimePredicted = new Subject<(float, int)>();
		public Subject<(float, WeaponStyle)> OnHitTimePredicted = new Subject<(float, WeaponStyle)>();
		public Subject<(Character, GameObject)> OnWeaponDropped = new Subject<(Character, GameObject)>();
		public Subject<Unit> OnFocusPlayer = new Subject<Unit>();
		public Subject<Unit> OnFocusEnemy = new Subject<Unit>();
		public Subject<AnimationEvent> OnActionDamage = new Subject<AnimationEvent>();
		public Subject<Character> OnImpactAdjusted = new Subject<Character>();
		public Subject<Character> OnPostAttackBackstep = new Subject<Character>();
		public CharacterObservable(Character owner)
		{
			CP = owner;
			OnFocusEnemy.Subscribe(delegate (Unit _)
			{
				if (CP == null)
				{
					return;
				}

				if (Side.IsPairedGrandew(CP.Side))
				{
					return;
				}

				CombatRecord record = CP.Record;
				if (record == null)
				{
					return;
				}

				bool changeForce;
				if (record.CombatStyle.Any(CombatStyle.Crosscut))
				{
					changeForce = true;
				}
				else if (record.CombatStyle.Any(CombatStyle.Sky) && record.CurrentPhase.IsDeadSomeone())
				{
					changeForce = record.CurrentPhase.detail.Any(Phase.Detail.LastAttack);
				}
				else
				{
					changeForce = false;
				}

				App.SingletonMonoBehaviour<CameraManager>.Instance?.UpdateSituation(CameraSituation.EnterDamage, changeForce);
			}).AddToWorldDisposer(CP?.gameObject);
		}

		public void Dispose()
		{
			OnAnimChanged = Kaneko.CompleteDispose<int>(OnAnimChanged);
			OnArrivalTimePredicted = Kaneko.CompleteDispose<(float, int)>(OnArrivalTimePredicted);
			OnHitTimePredicted = Kaneko.CompleteDispose<(float, WeaponStyle)>(OnHitTimePredicted);
			OnWeaponDropped = Kaneko.CompleteDispose<(Character, UnityEngine.GameObject)>(OnWeaponDropped);
			OnFocusPlayer = Kaneko.CompleteDispose<UniRx.Unit>(OnFocusPlayer);
			OnFocusEnemy = Kaneko.CompleteDispose<UniRx.Unit>(OnFocusEnemy);
			OnActionDamage = Kaneko.CompleteDispose<UnityEngine.AnimationEvent>(OnActionDamage);
			OnImpactAdjusted = Kaneko.CompleteDispose<Character>(OnImpactAdjusted);
			OnPostAttackBackstep = Kaneko.CompleteDispose<Character>(OnPostAttackBackstep);
		}
	}
}
