using UnityEngine;

namespace Combat
{
	public sealed class CharacterIdleSMB : StateMachineBehaviour
	{
		private bool initialized;
		private bool available;
		private Character CP;
		private CharacterGameStatus GS;
		[Header("Dyingへ遷移するカーブ [0:Normal]～[1:Dying]")]
		public AnimationCurve TransitionCurve;
		private float m_Elapsed = -1f;
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (!initialized)
			{
				initialized = true;
				if (AnimName.IsVehicle(animator.runtimeAnimatorController.name))
				{
					return;
				}

				CP = animator.GetComponentInParent<Character>();
				if (CP == null)
				{
					return;
				}

				GS = CP.GameStatus;
				if (GS == null)
				{
					return;
				}

				if (GS.Unit == null)
				{
					return;
				}

				CP.IdleSMB = this;
				available = true;
			}
			else if (!available)
			{
				return;
			}

			CP.Timespace.ResetPerPlay();
			CharacterProportion proportion = CP.Proportion;
			if ((object)proportion != null)
			{
				proportion.Reset();
			}

			if ((GS.IsStun || GS.HP * 3 < GS.MaxHP) && !Side.IsPairedGrandew(CP.Side))
			{
				m_Elapsed = 0f;
				return;
			}

			m_Elapsed = -1f;
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (available && !(m_Elapsed < 0f))
			{
				m_Elapsed += CP.Timespace.DeltaTime;
				SetDying(Mathf.Clamp01(TransitionCurve.Evaluate(m_Elapsed)));
			}
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (available)
			{
				CP.SetAnimatorParameter(Hash.Dying, 0f);
			}
		}

		private void SetDying(float overwrite)
		{
			if (available)
			{
				if (CP.BodyAnimator.GetFloat(Hash.Dying) >= overwrite)
				{
					return;
				}

				CP.SetAnimatorParameter(Hash.Dying, overwrite);
				CP.PlayFacial(Hash.FacialPain, -1f);
			}
		}

		public void ForceDying()
		{
			if (m_Elapsed < 0f)
			{
				m_Elapsed = 0.3f;
			}
		}

		public CharacterIdleSMB()
		{
		}
	}
}
