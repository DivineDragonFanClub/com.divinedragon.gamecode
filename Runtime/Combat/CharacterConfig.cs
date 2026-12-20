using UniRx;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterConfig : MonoBehaviour
	{
		[SerializeField]
		private float InitialDebugPlaybackRate;
		[SerializeField]
		private float InitialBackwardCancelRatio;
		[SerializeField]
		private float InitialHeavinessFactor;
		[SerializeField]
		private float InitialAgilityFactor;
		[SerializeField]
		private float InitialHitRatio;
		[SerializeField]
		private float InitialCriticalRatio;
		[SerializeField]
		private float InitialGuardRatio;
		[SerializeField]
		private float InitialDamageRatio;
		[SerializeField]
		private float InitialAttackRatio;
		private ReactiveProperty<float> rxDebugPlaybackRate = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxBackwardCancelRatio = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxHeavinessFactor = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxAgilityFactor = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxHitRatio = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxCriticalRatio = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxGuardRatio = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxDamageRatio = new ReactiveProperty<float>();
		private ReactiveProperty<float> rxAttackRatio = new ReactiveProperty<float>();
		private Character _cp;
		public float DebugPlaybackRate
		{
			get
			{
				return rxDebugPlaybackRate.Value;
			}

			set
			{
				rxDebugPlaybackRate.Value = value;
			}
		}

		public float BackwardCancelRatio
		{
			get
			{
				return rxBackwardCancelRatio.Value;
			}

			set
			{
				rxBackwardCancelRatio.Value = value;
			}
		}

		public float HeavinessFactor
		{
			get
			{
				return rxHeavinessFactor.Value;
			}

			set
			{
				rxHeavinessFactor.Value = value;
			}
		}

		public float AgilityFactor
		{
			get
			{
				return rxAgilityFactor.Value;
			}

			set
			{
				rxAgilityFactor.Value = value;
			}
		}

		public float HitRatio
		{
			get
			{
				return rxHitRatio.Value;
			}

			set
			{
				rxHitRatio.Value = value;
			}
		}

		public float CriticalRatio
		{
			get
			{
				return rxCriticalRatio.Value;
			}

			set
			{
				rxCriticalRatio.Value = value;
			}
		}

		public float GuardRatio
		{
			get
			{
				return rxGuardRatio.Value;
			}

			set
			{
				rxGuardRatio.Value = value;
			}
		}

		public float DamageRatio
		{
			get
			{
				return rxDamageRatio.Value;
			}

			set
			{
				rxDamageRatio.Value = value;
			}
		}

		public float AttackRatio
		{
			get
			{
				return rxAttackRatio.Value;
			}

			set
			{
				rxAttackRatio.Value = value;
			}
		}

		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		private void Reset()
		{
			rxDebugPlaybackRate.Value = 1f;
			rxBackwardCancelRatio.Value = 0.5f;
			rxHeavinessFactor.Value = 0.8f;
			rxAgilityFactor.Value = 1.2f;
			rxHitRatio.Value = 0.3f;
			rxCriticalRatio.Value = 0.3f;
			rxGuardRatio.Value = 0.4f;
			rxDamageRatio.Value = 0.4f;
			rxAttackRatio.Value = 0.5f;
		}

		private void Load()
		{
			if (InitialDebugPlaybackRate == 0f)
			{
				return;
			}

			rxDebugPlaybackRate.Value = InitialDebugPlaybackRate;
			rxBackwardCancelRatio.Value = InitialBackwardCancelRatio;
			rxHeavinessFactor.Value = InitialHeavinessFactor;
			rxAgilityFactor.Value = InitialAgilityFactor;
			rxHitRatio.Value = InitialHitRatio;
			rxCriticalRatio.Value = InitialCriticalRatio;
			rxGuardRatio.Value = InitialGuardRatio;
			rxDamageRatio.Value = InitialDamageRatio;
			rxAttackRatio.Value = InitialAttackRatio;
		}

		public void Save()
		{
			InitialDebugPlaybackRate = rxDebugPlaybackRate.Value;
			InitialBackwardCancelRatio = rxBackwardCancelRatio.Value;
			InitialHeavinessFactor = rxHeavinessFactor.Value;
			InitialAgilityFactor = rxAgilityFactor.Value;
			InitialHitRatio = rxHitRatio.Value;
			InitialCriticalRatio = rxCriticalRatio.Value;
			InitialGuardRatio = rxGuardRatio.Value;
			InitialDamageRatio = rxDamageRatio.Value;
			InitialAttackRatio = rxAttackRatio.Value;
		}

		private void Start()
		{
			CP.CallOnSetupDone(StartImpl);
		}

		public void StartImpl()
		{
			Reset();
		}

		private void OnDestroy()
		{
			if (CP == null)
			{
				return;
			}

			if (rxBackwardCancelRatio.Value + rxHitRatio.Value + rxCriticalRatio.Value + rxGuardRatio.Value + rxDamageRatio.Value + rxAttackRatio.Value != 0f)
			{
				RuntimeEditorPrefs.SetFloat("DebugPlaybackRate", rxDebugPlaybackRate.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("BackwardCancelRatio", rxBackwardCancelRatio.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("HeavinessFactor", rxHeavinessFactor.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("AgilityFactor", rxAgilityFactor.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("HitRatio", rxHitRatio.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("CriticalRatio", rxCriticalRatio.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("GuardRatio", rxGuardRatio.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("DamageRatio", rxDamageRatio.Value, CP.Side);
				RuntimeEditorPrefs.SetFloat("AttackRatio", rxAttackRatio.Value, CP.Side);
			}
		}

		internal void InternalGUI() // viewer: called by CombatViewer.BuildViewerUI (the editor caller was stripped)
		{
			if (CombatWorld.Instance == null)
			{
				return;
			}

			if (SharedCanvas.Canvas == null)
			{
				return;
			}

			VerticalLayoutUI verticalLayoutUI = new VerticalLayoutUI(SharedCanvas.Canvas, SharedCanvas.XY(CP.Side << 4 | 8, 2));
			verticalLayoutUI.DefaultWidgetWidth = (float)Screen.width / 2.2f;
			verticalLayoutUI.Slider("キャラ速度(開発用)", 0.35f, rxDebugPlaybackRate, 0f, 1f);
			verticalLayoutUI.Slider("後キャン発動位置", 0.35f, rxBackwardCancelRatio, 0f, 1f);
			verticalLayoutUI.Slider("重い動作速度", 0.35f, rxHeavinessFactor, 0.5f, 1.5f);
			verticalLayoutUI.Slider("素早い動作速度", 0.35f, rxAgilityFactor, 0.5f, 1.5f);
			verticalLayoutUI.Slider("命中率", 0.35f, rxHitRatio, 0f, 1f);
			verticalLayoutUI.Slider("命中時必殺率", 0.35f, rxCriticalRatio, 0f, 1f);
			verticalLayoutUI.Slider("ミス時相手ガード率", 0.35f, rxGuardRatio, 0f, 1f);
			verticalLayoutUI.Slider("与える打撃の強度", 0.35f, rxDamageRatio, 0f, 1f);
			verticalLayoutUI.Space(8f);
			VerticalLayoutUI.MinimizeLeft(verticalLayoutUI.Button("リセット", () => Reset()));
			if (CP.Side == 1)
			{
				verticalLayoutUI.Space(8f);
				verticalLayoutUI.Slider("右キャラ攻撃率", 0.35f, rxAttackRatio, 0f, 1f);
			}
		}

		public int GetAttackSideByDice()
		{
			Character character = GetComponent<Character>();
			if (character.Side == 0)
			{
				character = character.Enemy;
			}

			float value = character.Config.rxAttackRatio.Value;
			return Random.value < value ? 1 : 0;
		}

		public Phase MakePhaseD()
		{
			Phase phase = new Phase();
			phase.detail = (Phase.Detail)0;
			phase.kind = Phase.Kind.Attack;
			phase.AttackSide = CP.Side;
			phase.DamageRatio = rxDamageRatio.Value;
			phase.MaxHP[0] = 10;
			phase.MaxHP[1] = 10;
			phase.HP[0] = 10;
			phase.HP[1] = 10;
			if (!(rxHitRatio.Value > Random.value))
			{
				phase.hitType = Phase.HitType.Miss;
				if (Random.value < rxGuardRatio.Value)
				{
					phase.hitType = Phase.HitType.Guard;
				}
			}
			else
			{
				phase.hitType = Phase.HitType.Hit;
				if (Random.value < rxCriticalRatio.Value)
				{
					phase.hitType |= Phase.HitType.Critical;
				}

				if (rxDamageRatio.Value == 1f)
				{
					int damageSide = phase.DamageSide;
					phase.MaxHP[damageSide] = 1;
					phase.Damage[damageSide] = 1;
					phase.HP[damageSide] = 0;
					Character character = CombatWorld.Instance.Characters[phase.AttackSide];
					character.FSM.Add(new ActionWaitTime(character, 3f));
				}
			}

			phase.AttackHash = CP.Builder.Appearance.AnimSet.SelectRandomAttack12345();
			phase.DamageHash = 0;
			return phase;
		}

		private static bool IN(float value)
		{
			return Random.value < value;
		}
	}
}
