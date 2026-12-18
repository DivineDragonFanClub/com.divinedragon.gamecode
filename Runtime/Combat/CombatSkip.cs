using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CombatSkip : MonoBehaviour
	{
		private enum State
		{
			Prohibited,
			Waiting,
			FadeOut,
			Cleanup1,
			Cleanup2,
			Cleanup3,
			FadeIn,
			End
		}

		private State state;
		private bool isSoundSkipEnable;
		public bool IsSkipping
		{
			get
			{
				return (int)state > 1 && state != State.End;
			}
		}

		public bool IsBlackout
		{
			get
			{
				return (int)state > 3 && state != State.End;
			}
		}

		public bool IsWaiting
		{
			get
			{
				return state == State.Waiting;
			}
		}

		public bool IsSkipped
		{
			get
			{
				return (int)state > 1;
			}
		}

		private void NextState()
		{
			state++;
		}

		public void Enable()
		{
			if (state == State.Prohibited)
			{
				state = State.Waiting;
			}
		}

		public void Skip()
		{
			if (state == State.Waiting)
			{
				state = State.FadeOut;
			}
		}

		private bool IsInstantComeback(CombatRecord rec)
		{
			if (rec != null)
			{
				if (((int)rec.CombatStyle & 0x22000000) != 0)
				{
					return true;
				}

				if (rec.Calculator != null)
				{
					return !rec.Calculator.IsCombatGrow();
				}
			}

			return false;
		}

		private void InstantComeback()
		{
			CombatWorld instance = CombatWorld.Instance;
			Character[] characters = instance.Characters;
			for (int i = 0; i < 14; i++)
			{
				if (characters[i])
				{
					if (characters[i].FSM != null)
					{
						characters[i].FSM.Clear();
					}
				}
			}

			if (instance.FSMBuilder != null)
			{
				instance.FSMBuilder.BuildSkipover();
			}

			App.GameSound.PostEvent("Skip_Start");
			App.GameSound.PostEvent("Skip_End");
			state = State.End;
		}

		public void Disable()
		{
			if (state == State.Waiting)
			{
				state = State.End;
			}
		}

		private void Start()
		{
			App.GameSkip.PushState();
			App.GameSkip.Disable();
		}

		private void OnDestroy()
		{
			if (isSoundSkipEnable)
			{
				App.GameSound.PostEvent("Skip_End");
				isSoundSkipEnable = false;
			}

			App.GameSkip.PopState();
		}

		private void Update()
		{
			switch (state)
			{
				case State.FadeOut:
					App.GameSound.PostEvent("Skip_Start");
					isSoundSkipEnable = true;
					App.Fade.FadeOut(App.Fade.Layer.Combat, 0.125f);
					NextState();
					break;
				case State.Cleanup1:
					if (!App.Fade.IsActive(App.Fade.Layer.Combat))
					{
						Cleanup1();
						NextState();
					}

					break;
				case State.Cleanup2:
					Cleanup2();
					NextState();
					break;
				case State.Cleanup3:
					state = State.FadeIn;
					break;
				case State.FadeIn:
					Cleanup4();
					App.GameSound.PostEvent("Skip_End");
					isSoundSkipEnable = false;
					App.Fade.FadeIn(App.Fade.Layer.Combat, 0.125f);
					NextState();
					break;
			}
		}

		private void Cleanup1()
		{
			CombatWorld world = CombatWorld.Instance;
			if (world == null)
			{
				return;
			}

			CombatRecord record = world.Record;
			if (record == null)
			{
				return;
			}

			if (((int)record.CombatStyle & 0x22000000) != 0 || (record.Calculator != null && !record.Calculator.IsCombatGrow()))
			{
				InstantComeback();
				return;
			}

			if (world.CharaDragonic[0] != null)
			{
				Kaneko.Destroy(world.CharaDragonic[0].gameObject);
				if ((object)world.Characters[0] != null)
				{
					world.Characters[0].DitherFade.SetFadeAlpha(1f);
				}
			}

			if (world.CharaDragonic[1] != null)
			{
				Kaneko.Destroy(world.CharaDragonic[1].gameObject);
				if ((object)world.Characters[1] != null)
				{
					world.Characters[1].DitherFade.SetFadeAlpha(1f);
				}
			}

			if (world.CharaDragonic[2] != null)
			{
				Kaneko.Destroy(world.CharaDragonic[2].gameObject);
				if ((object)world.Characters[2] != null)
				{
					world.Characters[2].DitherFade.SetFadeAlpha(1f);
				}
			}

			if (world.CharaDragonic[3] != null)
			{
				Kaneko.Destroy(world.CharaDragonic[3].gameObject);
				if ((object)world.Characters[3] != null)
				{
					world.Characters[3].DitherFade.SetFadeAlpha(1f);
				}
			}

			int brokenSide = world.Record.PhaseArray.GetBrokenSide();
			if (brokenSide >= 0)
			{
				Character broken = world.Characters[brokenSide];
				if (broken)
				{
					broken.GameStatus.Stun();
				}
			}

			world.Observable.OnSkipCombat.OnNext(UniRx.Unit.Default);
		}

		private void Cleanup2()
		{
			CombatWorld world = CombatWorld.Instance;
			if (world == null)
			{
				return;
			}

			InstanceCache cache = InstanceCache.Instance;
			if (cache)
			{
				cache.Cleanup();
			}

			world.Record.PhaseArray.SetCurrentToLast();
			world.Observable.OnPhaseAdvanced.OnNext(world.Record.PhaseArray.Current);
			world.InstantOutHUD();
			GameObject[] combatObjects = GameObject.FindGameObjectsWithTag("CombatS");
			foreach (GameObject combatObject in combatObjects)
			{
				Kaneko.Destroy(combatObject);
			}

			SkipCharacters(world);
			if (CombatWorldDisposer.CompositeDisposable != null)
			{
				CombatWorldDisposer.CompositeDisposable.Dispose();
			}

			world.Record.Location.LocateForSkip(world.Characters);
			App.SingletonMonoBehaviour<CameraManager>.Instance.UpdateSituation(CameraSituation.FinInterrupt, false);
			App.SingletonMonoBehaviour<CameraManager>.Instance.UpdateSituation(CameraSituation.CombatEnd, false);
			CustomRP.Settings.SetCustomEV((CustomRP.Settings.CustomEVType)0, 0f);
			foreach (Character character in world.Characters)
			{
				if (character)
				{
					var radialBlur = character.SignalObserver.RadialBlur;
					if (radialBlur != null)
					{
						radialBlur.intensity.value = 0f;
						break;
					}
				}
			}

			world.FSMBuilder.BuildSkipover();
		}

		private static void CleanupHUDs(CombatWorld world)
		{
			world.Record.PhaseArray.SetCurrentToLast();
			world.Observable.OnPhaseAdvanced.OnNext(world.Record.PhaseArray.Current);
			world.InstantOutHUD();
		}

		private static void SkipCharacters(CombatWorld world)
		{
			bool skipped = false;
			Character[] characters = world.Characters;
			for (int i = 0; i < characters.Length; i++)
			{
				Character character = characters[i];
				if (character)
				{
					skipped |= character.SkipCombat();
				}
			}

			Character[] chainAttackers = world.ChainAttackers;
			if (chainAttackers != null && chainAttackers.Length > 0)
			{
				for (int i = 0; i < chainAttackers.Length; i++)
				{
					Character chainAttacker = chainAttackers[i];
					if (chainAttacker)
					{
						chainAttacker.SkipCombat();
					}
				}
			}

			if (skipped)
			{
				CombatTimespace.SimulatePhysics(2f, 0.05f);
			}
		}

		private void Cleanup4()
		{
			App.Framework.GCCollectLow();
			CombatWorld.Instance.Timespace.ResetWorldAndUserTimeScale();
			CameraManager.Instance.Stabilize();
		}

		public CombatSkip()
		{
		}
	}
}
