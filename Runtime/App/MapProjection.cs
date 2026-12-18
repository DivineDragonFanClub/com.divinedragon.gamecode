using UnityEngine;

namespace App
{
	[ExecuteAlways]
	public abstract class MapProjection : SingletonMonoBehaviour<MapProjection>
	{
		public Texture m_Texture;
		public float m_OffsetX;
		public float m_OffsetY;
		public float m_SpeedX;
		public float m_SpeedY;
		public float m_Scale;
		public float m_Alpha;
		public Color32 m_SightSideColor;
		public Color32 m_SightDarkColor;
		public Color32 m_SightMaskColor;
		private Texture2D m_SightTexture;
		private Color32[] m_SightColors;
		private MapImageSight m_SightImage;
		private int m_SightWidth;
		private int m_SightHeight;
		private int m_MapProjectionTex;
		private int m_MapProjectionScale;
		private int m_MapProjectionAlpha;
		private int m_MapProjectionOffset;
		private int m_MapProjectionSpeed;

		private void OnEnable()
		{
			if (!gameObject.scene.name.Contains("Zone"))
			{
				Commit();
			}
		}

		private void OnDisable()
		{
			if (!gameObject.scene.name.Contains("Zone"))
			{
				Commit(null, 1f, 0f, 0f, 0f, 0f, 0f);
			}
		}

		public void Commit(Texture texture, float scale = 1f, float alpha = 0f, float offsetX = 0f, float offsetY = 0f, float speedX = 0f, float speedY = 0f)
		{
			Shader.SetGlobalTexture(m_MapProjectionTex, texture);
			Shader.SetGlobalFloat(m_MapProjectionScale, scale);
			Shader.SetGlobalFloat(m_MapProjectionAlpha, alpha);
			Shader.SetGlobalVector(m_MapProjectionOffset, new Vector4(offsetX, offsetY, 0f, 0f));
			Shader.SetGlobalVector(m_MapProjectionSpeed, new Vector4(speedX, speedY, 0f, 0f));
		}

		public void Commit(ViewMode.Mode mode)
		{
			bool isSightUsable = m_SightTexture != null;
			if (mode == ViewMode.Mode.Bmap && isSightUsable)
			{
				Commit(m_SightTexture, 160f, 1f, 0f, 0f, 0f, 0f);
				return;
			}

			if (m_Texture != null)
			{
				Commit(m_Texture, m_Scale, m_Alpha, m_OffsetX, m_OffsetY, m_SpeedX, m_SpeedY);
				return;
			}

			Commit(null, 1f, 0f, 0f, 0f, 0f, 0f);
		}

		public void Commit()
		{
			ViewMode.Mode mode = ViewMode.GetMode();
			if (mode == ViewMode.Mode.Bmap || mode == ViewMode.Mode.Combat)
			{
				mode = (ViewMode.GetTransition() <= ViewMode.ModeThreshold) ? ViewMode.Mode.Bmap : ViewMode.Mode.Combat;
			}

			Commit(mode);
		}
	}
}
