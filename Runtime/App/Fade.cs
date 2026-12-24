using System;
using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public class Fade
	{
		public enum Layer
		{
			System,
			Skip,
			Talk,
			Combat,
			Current
		}

		private class FadeLayer
		{
			private Color m_FromColor;
			private Color m_ToColor;
			private float m_Duration;
			private float m_Elapsed;
			public Color ToColor
			{
				get
				{
					return m_ToColor;
				}
			}

			public void Exec(Color toColor, float duration)
			{
				Color current = GetColor();
				if (current.a == 0f)
				{
					current = new Color(toColor.r, toColor.g, toColor.b, 0f);
				}

				if (toColor.a == 0f)
				{
					toColor = new Color(current.r, current.g, current.b, 0f);
				}

				m_FromColor = current;
				m_ToColor = toColor;
				m_Duration = duration;
				m_Elapsed = 0f;
			}

			public bool Tick(float deltaTime)
			{
				if (m_Elapsed < m_Duration)
				{
					m_Elapsed = Mathf.Clamp(m_Elapsed + deltaTime, 0f, m_Duration);
					return true;
				}

				return false;
			}

			public Color GetColor()
			{
				if (m_Elapsed < m_Duration)
				{
					return Color.Lerp(m_FromColor, m_ToColor, m_Elapsed / m_Duration);
				}

				return m_ToColor;
			}

			public bool IsActive()
			{
				return m_Elapsed < m_Duration;
			}

			public bool IsAlive()
			{
				if (m_Elapsed < m_Duration)
				{
					return true;
				}

				return m_ToColor.a != 0f;
			}

			public FadeLayer()
			{
				m_FromColor = new Color(0f, 0f, 0f, 0f);
				m_ToColor = new Color(0f, 0f, 0f, 0f);
			}
		}

		private class ProcFade : ProcInst
		{
			private FadeLayer[] m_FadeLayer;
			private FadeLayer Current
			{
				get
				{
					return m_FadeLayer[(int)s_Layer];
				}
			}

			public static void Create(Color toColor, float duration)
			{
				ProcFade proc = s_Proc;
				if (proc == null)
				{
					if (toColor.a == 0f)
					{
						return;
					}

					proc = new ProcFade();
					proc.CreateNoDesc(Proc.GetRootLow());
				}
				else
				{
					FadeLayer layer = proc.Current;
					if (layer.IsAlive() && duration != 0f && proc.Current.ToColor.a == toColor.a)
					{
						return;
					}
				}

				FadeLayer current = proc.Current;
				Color fromColor = current.GetColor();
				if (fromColor.a == 0f)
				{
					fromColor = new Color(toColor.r, toColor.g, toColor.b, 0f);
				}

				Color target = toColor;
				if (target.a == 0f)
				{
					target = new Color(fromColor.r, fromColor.g, fromColor.b, 0f);
				}

				current.Exec(target, duration);
				if (!(duration > 0f))
				{
					SetImageColor(s_Layer, toColor);
				}
			}

			private ProcFade()
			{
				s_Proc = this;
				m_FadeLayer = new FadeLayer[4];
				m_FadeLayer[0] = new FadeLayer();
				m_FadeLayer[1] = new FadeLayer();
				m_FadeLayer[2] = new FadeLayer();
				m_FadeLayer[3] = new FadeLayer();
			}

			protected override void OnDispose()
			{
				s_Proc = null;
			}

			protected override void OnTick()
			{
				IsFadeOut();
				bool isAlive = false;
				for (int i = Num; i < Num + Num; i++)
				{
					if (m_FadeLayer[i - Num].Tick(GameTime.VsyncFixedTime))
					{
						SetImageColor((Layer)(i - Num), m_FadeLayer[i - Num].GetColor());
					}

					isAlive |= m_FadeLayer[i - Num].IsAlive();
				}

				if (!isAlive)
				{
					Delete();
				}
			}

			public bool IsActive(Layer layer)
			{
				return m_FadeLayer[(int)layer].IsActive();
			}
		}

		private class ProcFadeWait : ProcInst
		{
			private Layer m_Layer;
			public ProcFadeWait(Layer layer)
			{
				m_Layer = layer;
			}

			protected override void OnTick()
			{
				if (!IsActive(m_Layer))
				{
					Delete();
				}
			}
		}

		private class ProcDescFade : ProcDescUser
		{
			private Layer m_Layer;
			protected ProcDescFade(Layer layer)
			{
				m_Layer = layer;
			}

			protected Layer GetLayer()
			{
				if (m_Layer != Layer.Current)
				{
					return m_Layer;
				}

				return s_Layer;
			}
		}

		private class ProcDescInOut : ProcDescFade
		{
			private Color m_Color;
			private float m_Duration;
			private bool m_IsIn;
			public ProcDescInOut(Layer layer, Color color, float duration, bool isIn) : base(layer)
			{
				m_Color = color;
				m_Duration = duration;
				m_IsIn = isIn;
			}

			public override Result Execute(ProcInst inst)
			{
				Layer layer = GetLayer();
#if UNITY_EDITOR || !UNITY_SWITCH
				// Viewer diagnostic: which sequence fades the screen (the viewer has no map scene to fade back in).
				UnityEngine.Debug.Log("[CombatViewer] Fade " + (m_IsIn ? "in" : "out") + " on " + layer + " requested by " + (inst != null ? inst.GetType().FullName + " '" + inst.Name + "'" : "null"));
#endif
				if (m_IsIn)
				{
					FadeIn(layer, m_Duration);
				}
				else
				{
					FadeOut(layer, m_Color, m_Duration);
				}

				return Result.NextImm;
			}
		}

		private class ProcDescWait : ProcDescFade
		{
			public ProcDescWait(Layer layer) : base(layer)
			{
			}

			public override Result Execute(ProcInst inst)
			{
				if (!WaitBind(inst, GetLayer()))
				{
					return Result.NextImm;
				}

				return Result.Next;
			}
		}

		public const int Num = 4;
		public const float VeryFast = 0.125f;
		public const float Fast = 0.25f;
		public const float Normal = 0.5f;
		public const float Slow = 1f;
		public const float VerySlow = 2f;
		private static ProcFade s_Proc;
		private static Color[] s_Colors;
		private static Layer s_Layer;
		private static Stack<Layer> s_Statck;
		public static void Initialize()
		{
			s_Colors = new Color[4];
			s_Colors[0] = new Color(0f, 0f, 0f, 0f);
			s_Colors[1] = new Color(0f, 0f, 0f, 0f);
			s_Colors[2] = new Color(0f, 0f, 0f, 0f);
			s_Colors[3] = new Color(0f, 0f, 0f, 0f);
			s_Layer = Layer.System;
			s_Statck = new Stack<Layer>(32);
		}

		public static Color GetImageColor(Layer layer)
		{
			if (s_Colors == null)
			{
				return new Color(0f, 0f, 0f, 0f);
			}

			return s_Colors[(int)layer];
		}

		public static void SetImageColor(Layer layer, Color color)
		{
			if (s_Colors != null)
			{
				s_Colors[(int)layer] = color;
			}
		}

		public static void FadeOut(float duration = 0.5f)
		{
			FadeOut(new Color(0f, 0f, 0f, 1f), duration);
		}

		public static void FadeOut(Color color, float duration = 0.5f)
		{
			ProcFade.Create(new Color(color.r, color.g, color.b, 1f), duration);
		}

		public static void FadeIn(Layer layer, float duration = 0.5f)
		{
			s_Statck.Push(s_Layer);
			s_Layer = layer;
			ProcFade.Create(new Color(0f, 0f, 0f, 0f), duration);
			s_Layer = s_Statck.Pop();
		}

		public static void FadeOut(Layer layer, float duration = 0.5f)
		{
			FadeOut(layer, new Color(0f, 0f, 0f, 1f), duration);
		}

		public static void FadeOut(Layer layer, Color color, float duration = 0.5f)
		{
			s_Statck.Push(s_Layer);
			s_Layer = layer;
			ProcFade.Create(new Color(color.r, color.g, color.b, 1f), duration);
			s_Layer = s_Statck.Pop();
		}

		public static bool IsActive(Layer layer)
		{
			if (s_Proc != null)
			{
				return s_Proc.IsActive(layer);
			}

			return false;
		}

		public static bool IsFadeOut()
		{
			if (IsFadeOut(Layer.System))
			{
				return true;
			}

			if (IsFadeOut(Layer.Skip))
			{
				return true;
			}

			if (IsFadeOut(Layer.Talk))
			{
				return true;
			}

			return IsFadeOut(Layer.Combat);
		}

		public static bool IsFadeOut(Layer layer)
		{
			if (s_Colors != null)
			{
				return s_Colors[(int)layer].a >= 1f;
			}

			return false;
		}

		public static bool WaitBind(ProcInst super, Layer layer = Layer.Current)
		{
			if (layer == Layer.Current)
			{
				layer = s_Layer;
			}

			if (s_Proc != null && s_Proc.IsActive(layer))
			{
				new ProcFadeWait(layer).CreateBindNoDesc(super);
				return true;
			}

			return false;
		}

		public static ProcDesc BlackOut(float duration, Layer layer = Layer.Current)
		{
			return new ProcDescInOut(layer, Color.black, duration, false);
		}

		public static ProcDesc FadeWait(Layer layer = Layer.Current)
		{
			return new ProcDescWait(layer);
		}

		public Fade()
		{
		}
	}
}
