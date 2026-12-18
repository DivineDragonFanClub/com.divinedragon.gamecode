using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public class RenderManager
	{
		private static Stack<float> s_ScaleStack = new Stack<float>();
		private static Stack<float> s_ScaleStackOnGpuSaved = new Stack<float>();
		private static Stack<float> s_LodBiasStack = new Stack<float>();
		private static Stack<float> s_LodBiasStackOnGpuSaved = new Stack<float>();
		private static Stack<int> s_BlurStack = new Stack<int>();
		private static Stack<Color> s_ColorStack = new Stack<Color>();
		private static Stack<float> s_ColorRateStack = new Stack<float>();
		private static Stack<float> s_CrossFadeAnimationDuration = new Stack<float>();
		public static void PushRenderScale(string name)
		{
			if (StructTemplate<GameParam>.IsExist(name))
			{
				PushRenderScale(GameParam.GetFloat(name));
				return;
			}

			PushRenderScale(1f);
		}

		public static void PushRenderScale(float scale)
		{
			s_ScaleStack?.Push(scale);
			s_ScaleStackOnGpuSaved?.Push(scale);
			CommitScale();
		}

		public static void PopRenderScale()
		{
			s_ScaleStack?.Pop();
			s_ScaleStackOnGpuSaved?.Pop();
			CommitScale();
		}

		private static T GetStackPeek<T>(Stack<T> stack, T def)
		{
			if (stack != null && stack.Count > 0)
			{
				return stack.Peek();
			}

			return def;
		}

		private static void CommitScale()
		{
			Stack<float> stack = CustomRP.Settings.IsGpuPerformanceModeBoost() ? s_ScaleStack : s_ScaleStackOnGpuSaved;
			CustomRP.Settings.SetRenderScale(GetStackPeek(stack, 1f));
		}

		public RenderManager()
		{
		}
	}
}
