using UnityEngine;

namespace RootMotion
{
	public class Hierarchy
	{

		public static Object ContainsDuplicate(Object[] objects)
		{
			for (int i = 0; i < objects.Length; i++)
			{
				for (int j = 0; j < objects.Length; j++)
				{
					if (i != j && objects[i] == objects[j])
					{
						return objects[i];
					}
				}
			}

			return null;
		}

		public static bool IsAncestor(Transform transform, Transform ancestor)
		{
			if (transform == null)
			{
				return true;
			}

			if (ancestor == null)
			{
				return true;
			}

			if (transform.parent == null)
			{
				return false;
			}

			if (transform.parent == ancestor)
			{
				return true;
			}

			return IsAncestor(transform.parent, ancestor);
		}

		public Hierarchy()
		{
		}
	}
}
