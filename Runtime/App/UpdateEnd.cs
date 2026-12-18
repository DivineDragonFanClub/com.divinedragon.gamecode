using UnityEngine;

namespace App
{
	public class UpdateEnd : MonoBehaviour
	{
		private void LateUpdate()
		{
			LoadingManager.Update();
			BackgroundManager.Update();
			FileManager.Update();
			ResourceManager.Update();
			ResourceManager.Update();
		}

		public UpdateEnd()
		{
		}
	}
}
