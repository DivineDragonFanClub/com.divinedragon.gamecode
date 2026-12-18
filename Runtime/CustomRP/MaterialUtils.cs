using System.Collections.Generic;
using UnityEngine;

namespace CustomRP
{
	public class MaterialUtils
	{
		private static MaterialUtils s_Instance;
		private readonly string DitherAlphaKeyword;
		private readonly string DitherAlphaKeyProp;
		private readonly string DitherAlphaValueProp;
		private int m_DitherAlphaKeyProp;
		private int m_DitherAlphaValueProp;
		public static MaterialUtils Instance
		{
			get
			{
				if (s_Instance == null)
				{
					s_Instance = new MaterialUtils();
				}

				return s_Instance;
			}
		}

		private MaterialUtils()
		{
			DitherAlphaKeyword = "_KEY_DITHER_ALPHA";
			DitherAlphaKeyProp = "_Key_DitherAlpha";
			DitherAlphaValueProp = "_DitherAlphaValue";
			m_DitherAlphaKeyProp = Shader.PropertyToID(DitherAlphaKeyProp);
			m_DitherAlphaValueProp = Shader.PropertyToID(DitherAlphaValueProp);
		}

		public void EnableDitherAlphaWithAutoQueue(Material mat)
		{
			if (mat.HasProperty(m_DitherAlphaKeyProp))
			{
				mat.EnableKeyword(DitherAlphaKeyword);
				mat.SetFloat(m_DitherAlphaKeyProp, 1f);
				int renderQueue = mat.renderQueue;
				if (renderQueue == -1)
				{
					renderQueue = mat.shader.renderQueue;
				}

				if (renderQueue < 2450)
				{
					mat.renderQueue = 2450;
				}
			}
		}

		public void EnableDitherAlpha(List<Material> mats)
		{
			if (mats != null)
			{
				int? count = new int? (mats.Count);
				if (count.HasValue && 0 < count.GetValueOrDefault())
				{
					int i = 0;
					do
					{
						if (mats[i] != null)
						{
							Material material = mats[i];
							if (material.HasProperty(m_DitherAlphaKeyProp))
							{
								material.EnableKeyword(DitherAlphaKeyword);
								material.SetFloat(m_DitherAlphaKeyProp, 1f);
							}
						}

						count = new int? (mats.Count);
					}
					while (count.HasValue && ++i < count.GetValueOrDefault());
				}
			}
		}

		public void DisableDitherAlpha(List<Material> mats)
		{
			if (mats != null)
			{
				int? count = new int? (mats.Count);
				if (count.HasValue && 0 < count.GetValueOrDefault())
				{
					int i = 0;
					do
					{
						if (mats[i] != null)
						{
							Material material = mats[i];
							if (material.HasProperty(m_DitherAlphaKeyProp))
							{
								material.DisableKeyword(DitherAlphaKeyword);
								material.SetFloat(m_DitherAlphaKeyProp, 0f);
							}
						}

						count = new int? (mats.Count);
					}
					while (count.HasValue && ++i < count.GetValueOrDefault());
				}
			}
		}

		public void EnableDitherAlphaWithAutoQueue(Material[] mats)
		{
			if (mats != null)
			{
				int? count = new int? (mats.Length);
				if (count.HasValue && 0 < count.GetValueOrDefault())
				{
					int i = 0;
					do
					{
						if (mats[i] != null)
						{
							EnableDitherAlphaWithAutoQueue(mats[i]);
						}

						count = new int? (mats.Length);
					}
					while (count.HasValue && ++i < count.GetValueOrDefault());
				}
			}
		}

		public void SetDitherAlphaValue(Material[] mats, float alpha)
		{
			if (mats != null)
			{
				int? count = new int? (mats.Length);
				if (count.HasValue && 0 < count.GetValueOrDefault())
				{
					int i = 0;
					do
					{
						if (mats[i] != null)
						{
							mats[i].SetFloat(m_DitherAlphaValueProp, alpha);
						}

						count = new int? (mats.Length);
					}
					while (count.HasValue && ++i < count.GetValueOrDefault());
				}
			}
		}

		public void SetDitherAlphaValue(List<Material> mats, float alpha)
		{
			if (mats != null)
			{
				int? count = new int? (mats.Count);
				if (count.HasValue && 0 < count.GetValueOrDefault())
				{
					int i = 0;
					do
					{
						if (mats[i] != null)
						{
							mats[i].SetFloat(m_DitherAlphaValueProp, alpha);
						}

						count = new int? (mats.Count);
					}
					while (count.HasValue && ++i < count.GetValueOrDefault());
				}
			}
		}

		public bool HasDitherProperty(Material[] mats)
		{
			if (mats != null)
			{
				int? count = new int? (mats.Length);
				if (count.HasValue && 0 < count.GetValueOrDefault())
				{
					int i = 0;
					do
					{
						if (mats[i] != null && mats[i].HasProperty(m_DitherAlphaKeyProp))
						{
							return true;
						}

						count = new int? (mats.Length);
					}
					while (count.HasValue && ++i < count.GetValueOrDefault());
				}
			}

			return false;
		}

		public void SetParticleAlpha(Material[] materials, float alpha)
		{
			for (int i = 0; i < materials.Length; i++)
			{
				SetParticleAlpha(materials[i], alpha);
			}
		}

		public void SetParticleAlpha(List<Material> materials, float alpha)
		{
			foreach (Material material in materials)
			{
				SetParticleAlpha(material, alpha);
			}
		}

		public void SetParticleAlpha(Material material, float alpha)
		{
			if (material && material.HasProperty("_GameColor"))
			{
				Color value = material.GetColor("_GameColor");
				value.a = alpha;
				material.SetColor("_GameColor", value);
			}
		}
	}
}
