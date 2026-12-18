using UnityEngine;

namespace App
{
	public class UnitAnim
	{
		public enum Types
		{
			None,
			StandBy,
			IdleRelax,
			IdleNormal,
			RunLoop,
			Start,
			Attack,
			Shoot,
			Special,
			Rod,
			Dance,
			MagicWeapon,
			Event1,
			Event2,
			Event3,
			Event4,
			Num
		}

		public enum Times
		{
			Zero,
			Slow,
			Normal,
			Fast,
			VeryFast,
			VerySlow
		}

		private static string[, ] s_StateNames;
		private static readonly AnimatorClipInfo s_NullClip;
		private static readonly AnimatorStateInfo s_NullState;

		private static float GetTime(Times time)
		{
			switch (time)
			{
				case Times.Slow:
					return 0.5f;
				case Times.Normal:
					return 0.25f;
				case Times.Fast:
					return 0.125f;
				case Times.VeryFast:
					return 0.0625f;
				case Times.VerySlow:
					return 1f;
				default:
					return 0f;
			}
		}

		private static float GetTime(Times time, Animator animator)
		{
			float result = GetTime(time);
			if (animator != null && animator.speed != 0f)
			{
				result /= animator.speed;
			}

			return result;
		}

		public static bool IsLoop(Types type)
		{
			return type >= Types.StandBy && type <= Types.RunLoop;
		}

		public static bool IsExitToIdle(Types type)
		{
			return type >= Types.Start && type <= Types.Event4;
		}

		public static int GetPriority(Types type)
		{
			return type == Types.RunLoop ? 1 : 0;
		}

		public static bool HasState(Animator animator, string name)
		{
			if (animator != null && animator.runtimeAnimatorController != null)
			{
				return animator.HasState(0, Animator.StringToHash(name));
			}

			return false;
		}

		public static void Play(Animator animator, string name, Times transitionDuration = Times.Zero)
		{
			if (animator != null && animator.runtimeAnimatorController != null)
			{
				if (HasState(animator, name))
				{
					animator.CrossFadeInFixedTime(name, GetTime(transitionDuration, animator));
				}
			}
		}

		public static void Play(Animator animator, Types type, ItemData.Kinds kind, Times transitionDuration = Times.Zero)
		{
			if (s_StateNames != null)
			{
				Play(animator, s_StateNames[(int)kind, (int)type], transitionDuration);
			}
		}

		public static void Play(Animator[] animators, Types type, ItemData.Kinds kind, Times transitionDuration = Times.Zero)
		{
			if (animators != null)
			{
				foreach (Animator animator in animators)
				{
					Play(animator, type, kind, transitionDuration);
				}
			}
		}

		public static AnimatorClipInfo GetCurrentClipInfo(Animator animator)
		{
			if (animator != null && animator.runtimeAnimatorController != null)
			{
				AnimatorClipInfo[] clipInfos = animator.GetNextAnimatorClipInfo(0);
				if (clipInfos.Length == 0)
				{
					clipInfos = animator.GetCurrentAnimatorClipInfo(0);
					if (clipInfos.Length == 0)
					{
						return s_NullClip;
					}
				}

				int last = clipInfos.Length - 1;
				return clipInfos[last];
			}

			return s_NullClip;
		}

		public static AnimatorStateInfo GetCurrentStateInfo(Animator animator)
		{
			if (animator != null && animator.runtimeAnimatorController != null)
			{
				AnimatorStateInfo stateInfo = animator.GetNextAnimatorStateInfo(0);
				if (stateInfo.length != 0f)
				{
					return animator.GetNextAnimatorStateInfo(0);
				}

				stateInfo = animator.GetCurrentAnimatorStateInfo(0);
				if (stateInfo.length != 0f)
				{
					return animator.GetCurrentAnimatorStateInfo(0);
				}
			}

			return s_NullState;
		}

		public static bool IsFinished(Animator animator, Times restTime)
		{
			AnimatorClipInfo clipInfo = GetCurrentClipInfo(animator);
			AnimatorStateInfo stateInfo = GetCurrentStateInfo(animator);
			if (clipInfo.clip != null)
			{
				float length = clipInfo.clip.length;
				return length - length * stateInfo.normalizedTime <= GetTime(restTime, animator);
			}

			return false;
		}

		public static bool IsFinished(Animator[] animators, Times restTime)
		{
			if (animators == null)
			{
				return true;
			}

			foreach (Animator animator in animators)
			{
				if (IsFinished(animator, restTime))
				{
					return true;
				}
			}

			return false;
		}

		public static void SetSpeed(Animator[] animators, float speed)
		{
			if (animators != null)
			{
				foreach (Animator animator in animators)
				{
					animator.speed = speed;
				}
			}
		}

		public UnitAnim()
		{
		}
	}
}
