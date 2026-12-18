using UnityEngine;

namespace App
{
	internal class CameraController : SingletonMonoBehaviour<CameraController>
	{
		private int m_Hash;
		private CameraParameter m_Original;
		private CameraParameter m_Operation;
		private bool m_Updated;
		public float m_NearClipPlane;
		public float m_FarClipPlane;
		private float m_MouseX;
		private float m_MouseY;

		private void Start()
		{
			m_Updated = false;
		}

		private void LateUpdate()
		{
			if (!SingletonMonoBehaviour<CameraController>.IsBind())
			{
				m_Hash = 0;
			}

			if (m_NearClipPlane != 0f)
			{
				Camera main = Camera.main;
				if (main != null)
				{
					main.nearClipPlane = m_NearClipPlane;
					main.farClipPlane = m_FarClipPlane;
				}
			}
		}

		public CameraController()
		{
			;
		}
	}
}
