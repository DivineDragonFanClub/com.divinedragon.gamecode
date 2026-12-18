using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public abstract class ParticleBugfixComponent : MonoBehaviour
	{
		private Transform targetNode;
		public void Wakeup(Transform node)
		{
			targetNode = node;
		}

		private void LateUpdate()
		{
			if (targetNode)
			{
				transform.SetPositionAndRotation(targetNode.position, targetNode.rotation);
			}
		}

		protected ParticleBugfixComponent()
		{
		}
	}
}
