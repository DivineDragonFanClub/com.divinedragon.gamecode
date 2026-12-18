using App;
using UniRx;
using UnityEngine;

namespace Combat
{
	internal sealed class Deco_RodWarp : Deco_Rod
	{
		private ItemData.UseTypes m_Use;
		private Character m_Target;
		private float m_FinalAlpha;
		public override string Name
		{
			get
{return default;}		}

		public static bool IsAvailable(DecoratorArgs that)
		{
			if (!that.m_Phase.hitType.Any(Phase.HitType.Miss))
			{
				switch (that.m_Master.GameStatus.RodUseType)
				{
					case ItemData.UseTypes.Warp:
					case ItemData.UseTypes.Rescue:
					case ItemData.UseTypes.Rewarp:
					case ItemData.UseTypes.Draw:
						return true;
				}
			}

			return false;
		}

		public override void OnEnter()
		{
			UseOnEnemyDamage();
			m_Use = CombatWorld.Instance.Characters[m_Side].GameStatus.RodUseType;
			if (m_Use == ItemData.UseTypes.Rewarp)
			{
				m_Target = CombatWorld.Instance.Characters[m_Side];
			}
			else
			{
				if (m_Use != ItemData.UseTypes.Warp && m_Use != ItemData.UseTypes.Rescue && m_Use != ItemData.UseTypes.Draw)
				{
					return;
				}

				m_Target = Side.ToEnemyChr(m_Side);
				m_Phase.DamageHash = 0;
			}

			m_FinalAlpha = ((m_Use == ItemData.UseTypes.Rescue || m_Use == ItemData.UseTypes.Draw) ? 1f : 0f);
			CombatWorld.Instance.Observable.OnSkipCombat.Subscribe(delegate
			{
				UpdateAlpha();
				m_Target.PlayInstant(1432961145);
			}).AddTo(m_ActionDisposer);
		}

		public override void OnHitPassed(AnimationEvent ev)
		{
			Kaneko.DoLater(0.1f, () =>
			{
				if (m_Phase.hitType.Any(Phase.HitType.Miss))
				{
					return;
				}

				UpdateAlpha();
			}).AddTo(m_ActionDisposer);
		}

		private void UpdateAlpha()
		{
			m_Target.IsVisible = m_FinalAlpha != 0f;
			m_Target.DitherFade.SetFadeAlpha(m_FinalAlpha);
			if (m_Target.CombatStartFadeDisposable != null)
			{
				m_Target.CombatStartFadeDisposable.Dispose();
			}
		}

		public Deco_RodWarp()
		{
		}
	}
}
