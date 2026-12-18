using System;
using System.Collections.Generic;

namespace App
{
	public class GameSkip : SingletonClass<GameSkip>
	{
		[Flags]
		private enum Status
		{
			Disable = 1,
			Trigger = 2,
			Escape = 4,
			ShortSkipable = 8,
			ShortSkipping = 0x10,
			TriggerAI = 0x20,
			DisableAISkip = 0x40
		}

		private enum Sequence
		{
			Tick,
			FadeOut,
			Executed,
			FadeIn
		}

		private Sequence m_Sequence;
		private Status m_Status;
		private Stack<Status> m_Statck;
		public GameSkip()
		{
			m_Sequence = Sequence.Tick;
			m_Status = Status.Disable;
			m_Statck = new Stack<Status>(32);
		}

		public static void Enable()
		{
			if (SingletonClass<GameSkip>.Instance != null)
			{
				SingletonClass<GameSkip>.Instance.m_Status &= ~Status.Disable;
			}
		}

		public static void Disable()
		{
			if (SingletonClass<GameSkip>.Instance != null)
			{
				SingletonClass<GameSkip>.Instance.m_Status |= Status.Disable;
			}
		}

		public static bool IsSkip()
		{
			if (SingletonClass<GameSkip>.Instance != null)
			{
				if ((uint)(SingletonClass<GameSkip>.Instance.m_Sequence - 1) < 2U)
				{
					if ((SingletonClass<GameSkip>.Instance.m_Status & (Status.Disable | Status.Escape)) == 0)
					{
						return true;
					}
				}
			}

			return false;
		}

		public static bool IsBlackOut()
		{
			if (SingletonClass<GameSkip>.Instance != null && SingletonClass<GameSkip>.Instance.m_Sequence == Sequence.Executed)
			{
				if ((SingletonClass<GameSkip>.Instance.m_Status & (Status.Disable | Status.Escape)) == 0)
				{
					return true;
				}
			}

			return false;
		}

		public static bool IsBlackOrFadeOut()
		{
			if (IsBlackOut())
			{
				return true;
			}

			return Fade.IsFadeOut();
		}

		public static bool IsFadeIn()
		{
			if (SingletonClass<GameSkip>.Instance != null && SingletonClass<GameSkip>.Instance.m_Sequence == Sequence.FadeIn)
			{
				return true;
			}

			return false;
		}

		public static void PushState()
		{
			if (SingletonClass<GameSkip>.Instance != null)
			{
				SingletonClass<GameSkip>.Instance.m_Statck.Push((Status)((int)SingletonClass<GameSkip>.Instance.m_Sequence & 9));
			}
		}

		public static void PopState()
		{
			if (SingletonClass<GameSkip>.Instance != null)
			{
				GameSkip skip = SingletonClass<GameSkip>.Instance;
				Status status = SingletonClass<GameSkip>.Instance.m_Statck.Pop();
				skip.m_Sequence = (Sequence)(((uint)SingletonClass<GameSkip>.Instance.m_Sequence & 0x10U) | (uint)status);
			}
		}
	}
}
