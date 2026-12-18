using UnityEngine;
using UnityEngine.UI;

namespace App
{
	public abstract class Flipbook : MonoBehaviour
	{
		public enum Mode
		{
			Loop,
			Stop,
			StopAndHide,
			DeleteObject
		}

		public Vector2 m_patterns;
		public float m_span;
		public bool m_animateStrength;
		public float m_strength;
		public float m_strengthCycle;
		public Mode m_mode;
		public bool m_autoPlay;
		private bool m_playing;
		private int m_spanIndex;
		private int m_strengthCycleIndex;
		private int m_patternIndex;
		private int m_patternCount;
		private Material m_material;
		private string m_targetTexture;
		private int m_targetTextureId;
		private string m_targetStrength;
		private int m_targetStrengthId;

		private float Frac(float val)
		{
			return val - (float)(int)val;
		}

		private Vector2 GetUvOffset()
		{
			float rate = (float)m_patternIndex / m_patterns.x;
			Vector2 offset;
			offset.x = Frac(rate);
			offset.y = 1f - (float)((int)rate + 1) / m_patterns.y;
			return offset;
		}

		private Vector2 GetUvScale()
		{
			Vector2 scale;
			scale.x = 1f / m_patterns.x;
			scale.y = 1f / m_patterns.y;
			return scale;
		}

		private void SetUvOffset()
		{
			if (m_targetTextureId != 0)
			{
				m_material.SetTextureOffset(m_targetTextureId, GetUvOffset());
			}
		}

		private void SetUvScale()
		{
			if (m_targetTextureId != 0)
			{
				m_material.SetTextureScale(m_targetTextureId, GetUvScale());
			}
		}

		private void Awake()
		{
			if (!m_autoPlay && m_mode == Mode.StopAndHide)
			{
				gameObject.SetActive(false);
			}
		}

		private void OnDestroy()
		{
			Object.Destroy(m_material);
			m_material = null;
		}

		private void Start()
		{
			if (m_autoPlay)
			{
				Image image = null;
				m_targetTextureId = 0;
				m_targetStrengthId = 0;
				if (m_material == null && TryGetComponent<Image>(out image) && image.material != null)
				{
					Material material = Object.Instantiate<Material>(image.material);
					image.material = material;
					m_material = material;
				}

				if (m_material != null)
				{
					if (m_material.HasProperty(m_targetStrength))
					{
						m_targetStrengthId = Shader.PropertyToID(m_targetStrength);
					}

					if (m_material.HasProperty(m_targetTexture))
					{
						m_targetTextureId = Shader.PropertyToID(m_targetTexture);
					}
				}

				m_spanIndex = 0;
				m_strengthCycleIndex = 0;
				m_patternIndex = 0;
				m_patterns.x = Mathf.Max(1f, m_patterns.x);
				m_patterns.y = Mathf.Max(1f, m_patterns.y);
				m_patternCount = (int)(m_patterns.y * m_patterns.x);
				if (m_targetStrengthId != 0)
				{
					float strength;
					if (m_animateStrength)
					{
						strength = m_strength * (1f - (float)System.Math.Cos((double)((float)m_strengthCycleIndex / m_strengthCycle) * 6.283185307179586)) * 0.5f;
					}
					else
					{
						strength = m_strength;
					}

					m_material.SetFloat(m_targetStrengthId, strength);
				}

				SetUvScale();
				SetUvOffset();
				m_playing = true;
				gameObject.SetActive(true);
			}
		}

		public void Update()
		{
			if (!m_playing)
			{
				return;
			}

			m_strengthCycleIndex++;
			if (m_strengthCycle <= (float)m_strengthCycleIndex)
			{
				m_strengthCycleIndex = 0;
			}

			if (m_targetStrengthId != 0)
			{
				float strength;
				if (m_animateStrength)
				{
					strength = m_strength * (1f - (float)System.Math.Cos((double)((float)m_strengthCycleIndex / m_strengthCycle) * 6.283185307179586)) * 0.5f;
				}
				else
				{
					strength = m_strength;
				}

				m_material.SetFloat(m_targetStrengthId, strength);
			}

			m_spanIndex++;
			if ((float)m_spanIndex < m_span)
			{
				return;
			}

			m_spanIndex = 0;
			m_patternIndex++;
			bool finished;
			if (m_patternIndex < m_patternCount || m_mode != Mode.Loop)
			{
				finished = m_patternCount <= m_patternIndex;
			}
			else
			{
				m_patternIndex = 0;
				finished = m_patternCount < 1;
			}

			if (finished)
			{
				m_playing = false;
				if (m_mode == Mode.DeleteObject)
				{
					Object.Destroy(gameObject);
				}
				else if (m_mode == Mode.StopAndHide)
				{
					gameObject.SetActive(false);
				}

				return;
			}

			SetUvOffset();
		}

		protected Flipbook()
		{
			m_patterns = new Vector2(1f, 1f);
			m_span = 1f;
			m_strength = 1f;
			m_strengthCycle = 30f;
			m_autoPlay = true;
			m_targetTexture = "_MainTex";
			m_targetStrength = "_Strength";
		}
	}
}
