using UnityEngine;

namespace App
{
	public abstract class ChildSuicide : MonoBehaviour
	{
		private void OnTransformChildrenChanged()
		{
			if (GetActiveChildCount() != 0)
			{
				return;
			}

			Object.Destroy(gameObject);
		}

		private int GetActiveChildCount()
		{
			int count = 0;
			if (transform.childCount >= 1)
			{
				int i = 0;
				do
				{
					if (transform.GetChild(i).gameObject.activeSelf)
					{
						count++;
					}

					i++;
				}
				while (i < transform.childCount);
			}

			return count;
		}

		protected ChildSuicide()
		{
		}
	}
}
