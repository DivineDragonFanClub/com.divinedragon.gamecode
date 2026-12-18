using System;
using TMPro;
using UnityEngine;

namespace App
{
	[ExecuteInEditMode]
	public abstract class TextMeshAnimation : MonoBehaviour
	{
		public enum EndType
		{
			Loop,
			ToNext,
			Wait,
			Hide,
			Delete
		}

		[Serializable]
		public class AnimationParams
		{
			public AnimationCurve OffsetCurveX;
			public AnimationCurve OffsetCurveY;
			public AnimationCurve RotationCurve;
			public AnimationCurve ScaleCurveX;
			public AnimationCurve ScaleCurveY;
			public AnimationCurve RedCurve;
			public AnimationCurve GreenCurve;
			public AnimationCurve BlueCurve;
			public AnimationCurve AlphaCurve;
			public PivotType m_PivotType;
			public float m_DelayTime;
			public DelayTimeType m_DelayTimeType;
			public EndType m_EndType;
			public bool m_StartFromRight;
			public float m_MaxIntervalTime;
			private float m_EndTime;

			public float GetDelayTime(int characterCount)
			{
				float delayTime = m_DelayTime;
				if (m_DelayTimeType == (DelayTimeType)1)
				{
					delayTime /= characterCount;
				}

				return UnityEngine.Mathf.Min(m_MaxIntervalTime, delayTime);
			}

			public bool IsEnd(float time)
			{
				return m_EndTime <= time;
			}

			public void SetWrapMode(WrapMode mode)
			{
				OffsetCurveX.preWrapMode = mode;
				OffsetCurveX.postWrapMode = mode;
				OffsetCurveY.preWrapMode = mode;
				OffsetCurveY.postWrapMode = mode;
				RotationCurve.preWrapMode = mode;
				RotationCurve.postWrapMode = mode;
				ScaleCurveX.preWrapMode = mode;
				ScaleCurveX.postWrapMode = mode;
				ScaleCurveY.preWrapMode = mode;
				ScaleCurveY.postWrapMode = mode;
				RedCurve.preWrapMode = mode;
				RedCurve.postWrapMode = mode;
				GreenCurve.preWrapMode = mode;
				GreenCurve.postWrapMode = mode;
				BlueCurve.preWrapMode = mode;
				BlueCurve.postWrapMode = mode;
				AlphaCurve.preWrapMode = mode;
				AlphaCurve.postWrapMode = mode;
			}

			public AnimationParams()
			{
				OffsetCurveX = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 0f), new UnityEngine.Keyframe(1f, 0f));
				OffsetCurveY = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 0f), new UnityEngine.Keyframe(1f, 0f));
				RotationCurve = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 0f), new UnityEngine.Keyframe(1f, 0f));
				ScaleCurveX = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 1f), new UnityEngine.Keyframe(1f, 0f));
				ScaleCurveY = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 1f), new UnityEngine.Keyframe(1f, 0f));
				RedCurve = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 1f), new UnityEngine.Keyframe(1f, 1f));
				GreenCurve = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 1f), new UnityEngine.Keyframe(1f, 1f));
				BlueCurve = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 1f), new UnityEngine.Keyframe(1f, 1f));
				AlphaCurve = new UnityEngine.AnimationCurve(new UnityEngine.Keyframe(0f, 1f), new UnityEngine.Keyframe(1f, 1f));
				m_DelayTime = 0.1f;
				m_EndType = TextMeshAnimation.EndType.Wait;
				m_MaxIntervalTime = 999.9f;
				m_EndTime = 1f;
			}
		}

		public enum DelayTimeType
		{
			Interval,
			Total
		}

		public enum PivotType
		{
			Center,
			BaseLine
		}

		public AnimationParams[] Params;
		private TMP_Text m_TextComponent;
		private bool m_IsAnimation;
		private bool m_IsFirstFrame;
		private int m_NowAnimationIndex;
		private float m_NowTime;
		[HideInInspector]
		public bool isUnscaledDeltaTime { get; set; }

		private void Awake()
		{
			m_TextComponent = base.gameObject.GetComponent<TMP_Text>();
			m_NowAnimationIndex = 0;
			m_NowTime = 0f;
			if (Params != null && Params.Length != 0)
			{
				m_TextComponent.color = new Color(Params[0].RedCurve.Evaluate(0f), Params[0].GreenCurve.Evaluate(0f), Params[0].BlueCurve.Evaluate(0f), Params[0].AlphaCurve.Evaluate(0f));
			}
		}

		private void Update()
		{
			if (m_IsAnimation)
			{
				if (!m_IsFirstFrame)
				{
					float deltaTime = isUnscaledDeltaTime ? GameTime.UnscaledDeltaTime : GameTime.DeltaTime;
					m_NowTime += deltaTime;
				}
				else
				{
					m_IsFirstFrame = false;
				}

				AnimationText();
			}
		}

		private void AnimationText()
		{
			if (m_TextComponent == null)
			{
				return;
			}

			AnimationParams animationParams = Params[m_NowAnimationIndex];
			animationParams.SetWrapMode(animationParams.m_EndType == EndType.Loop ? WrapMode.Loop : WrapMode.Once);
			m_TextComponent.havePropertiesChanged = true;
			m_TextComponent.ForceMeshUpdate();
			var textInfo = m_TextComponent.textInfo;
			int characterCount = textInfo.characterCount;
			if (characterCount != 0)
			{
				Vector3 min = m_TextComponent.bounds.min;
				Vector3 max = m_TextComponent.bounds.max;
				float delayTime = animationParams.GetDelayTime(characterCount);
				for (int i = 0; i < characterCount; i++)
				{
					if (!textInfo.characterInfo[i].isVisible)
					{
						continue;
					}

					int index = animationParams.m_StartFromRight ? characterCount - 1 - i : i;
					float time = Mathf.Max(0f, m_NowTime - delayTime * index);
					int vertexIndex = textInfo.characterInfo[i].vertexIndex;
					int materialReferenceIndex = textInfo.characterInfo[i].materialReferenceIndex;
					Vector3[] vertices = textInfo.meshInfo[materialReferenceIndex].vertices;
					Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
					Vector2 pivot = Vector2.zero;
					PivotType pivotType = animationParams.m_PivotType;
					if (pivotType == PivotType.Center)
					{
						pivot.x = (vertices[vertexIndex].x + vertices[vertexIndex + 2].x) * 0.5f;
						pivot.y = (vertices[vertexIndex].y + vertices[vertexIndex + 2].y) * 0.5f;
					}
					else if (pivotType == PivotType.BaseLine)
					{
						pivot.x = (vertices[vertexIndex].x + vertices[vertexIndex + 2].x) * 0.5f;
						pivot.y = textInfo.characterInfo[i].baseLine;
					}

					for (int j = 0; j < 4; j++)
					{
						vertices[vertexIndex + j].x -= pivot.x;
						vertices[vertexIndex + j].y -= pivot.y;
					}

					Vector3 pos;
					pos.x = animationParams.OffsetCurveX.Evaluate(time);
					pos.y = animationParams.OffsetCurveY.Evaluate(time);
					pos.z = 0f;
					float scaleX = animationParams.ScaleCurveX.Evaluate(time);
					float scaleY = animationParams.ScaleCurveY.Evaluate(time);
					float rotZ = animationParams.RotationCurve.Evaluate(time);
					float red = animationParams.RedCurve.Evaluate(time);
					float green = animationParams.GreenCurve.Evaluate(time);
					float blue = animationParams.BlueCurve.Evaluate(time);
					float alpha = animationParams.AlphaCurve.Evaluate(time);
					Quaternion rotation = Quaternion.Euler(0f, 0f, rotZ);
					Vector3 scale = new Vector3(scaleX, scaleY, 1f);
					Matrix4x4 matrix = Matrix4x4.TRS(pos, rotation, scale);
					byte r = (byte)(red * 255f);
					byte g = (byte)(green * 255f);
					byte b = (byte)(blue * 255f);
					byte a = (byte)(alpha * 255f);
					for (int j = 0; j < 4; j++)
					{
						vertices[vertexIndex + j] = matrix.MultiplyPoint3x4(vertices[vertexIndex + j]);
						vertices[vertexIndex + j] += new Vector3(pivot.x, pivot.y, 0f);
						colors[vertexIndex + j].r = r;
						colors[vertexIndex + j].g = g;
						colors[vertexIndex + j].b = b;
						colors[vertexIndex + j].a = a;
					}
				}

				m_TextComponent.UpdateVertexData();
				if (animationParams.IsEnd(m_NowTime - delayTime * characterCount))
				{
					switch (animationParams.m_EndType)
					{
						case EndType.Delete:
							UnityEngine.Object.Destroy(gameObject);
							break;
						case EndType.Hide:
							gameObject.SetActive(false);
							break;
						case EndType.ToNext:
							StartAnimation((m_NowAnimationIndex + 1) % Params.Length);
							break;
					}
				}
			}
		}

		public void StartAnimation(int index)
		{
			if (index < 0 || index >= Params.Length)
			{
				index = UnityEngine.Mathf.Clamp(index, 0, Params.Length - 1);
			}

			m_IsAnimation = true;
			m_IsFirstFrame = true;
			m_NowAnimationIndex = index;
			m_NowTime = 0f;
			if (m_TextComponent != null)
			{
				m_TextComponent.enabled = true;
			}
		}

		public static void SetAsUnscaledInChildren(Transform root, bool v = true)
		{
			TextMeshAnimation[] componentsInChildren = root.GetComponentsInChildren<TextMeshAnimation>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].isUnscaledDeltaTime = v;
			}
		}

		protected TextMeshAnimation()
		{
			Params = new AnimationParams[1];
			m_IsAnimation = true;
			m_IsFirstFrame = true;
		}
	}
}
