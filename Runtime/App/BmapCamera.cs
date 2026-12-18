using UnityEngine;

namespace App
{
	public abstract class BmapCamera : SingletonMonoBehaviour<BmapCamera>
	{
		private Camera m_Camera;
		private void Start()
		{
			m_Camera = GetComponent<Camera>();
		}

		public Camera GetCamera()
		{
			return m_Camera;
		}

		protected BmapCamera()
		{
		}
	}
}
