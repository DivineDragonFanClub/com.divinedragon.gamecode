using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using App;

namespace Combat
{
	internal sealed class ActionTransform : ActionBase
	{
		private enum State
		{
			Begin,
			Transform,
			Finish
		}

		private bool m_DoPlayer;
		private bool m_DoEnemy;
		private State m_State;
		private IDisposable m_Coroutine;
		public override string Name
		{
			get
			{
				return "Transform";
			}
		}

		public ActionTransform(bool doPlayer, bool doEnemy) : base(null)
		{
			m_DoPlayer = doPlayer;
			m_State = State.Begin;
			m_DoEnemy = doEnemy;
			if (doPlayer)
			{
				CombatWorld.Instance.Characters[0].WillPlay(-0x240bcaf7);
			}

			if (m_DoEnemy)
			{
				CombatWorld.Instance.Characters[1].WillPlay(-0x240bcaf7);
			}
		}

		public override void OnUpdate()
		{
			if (m_State != State.Finish)
			{
				if (m_State == State.Begin)
				{
					m_Coroutine = Kaneko.Coroutine(Transform);
					m_State = State.Transform;
				}

				return;
			}

			Exit();
		}

		public override void Dispose()
		{
			if (m_Coroutine == null)
			{
				return;
			}

			m_Coroutine.Dispose();
			m_Coroutine = null;
		}

		private IEnumerator Transform()
		{
			while (SingletonMonoBehaviour<CameraManager>.Instance.TransitionProgress < 0.5f)
			{
				yield return null;
			}

			if (m_DoPlayer)
			{
				CombatWorld.Instance.CharaDragonic[0].Play(0x1ff6f12c);
			}

			if (m_DoEnemy)
			{
				CombatWorld.Instance.CharaDragonic[1].Play(0x1ff6f12c);
			}

			while (SingletonMonoBehaviour<CameraManager>.Instance.TransitionProgress < 1f)
			{
				yield return null;
			}

			for (int i = 0; !Fade.IsFadeOut() && i <= 0x59; i++)
			{
				yield return null;
			}

			for (int j = 0; j < 4; j++)
			{
				if (CombatWorld.Instance.Characters[j] != null)
				{
					if (CombatWorld.Instance.Characters[j].DitherFade.GetAlpha() < 1f)
					{
						CombatWorld.Instance.Characters[j].DitherFade.SetFadeAlpha(1f);
						CombatWorld.Instance.Characters[j].Play(-0x240bcaf7);
					}
				}

				if (CombatWorld.Instance.CharaDragonic[j] != null)
				{
					CombatWorld.Instance.CharaDragonic[j].IsVisible = false;
				}
			}

			yield return null;
			yield return null;
			SingletonMonoBehaviour<CameraManager>.Instance.UpdateSituation(CameraSituation.DragonChange);
			Fade.FadeIn(Fade.Layer.Combat, CombatWorld.Instance.Config.TimeDragonTransformFadeIn);
			while (Fade.IsActive(Fade.Layer.Combat))
			{
				yield return null;
			}

			while ((m_DoPlayer && !CombatWorld.Instance.Characters[0].IsIdle) || (m_DoEnemy && !CombatWorld.Instance.Characters[1].IsIdle))
			{
				yield return null;
			}

			m_State = State.Finish;
		}
	}
}
