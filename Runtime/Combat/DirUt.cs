using UnityEngine;

namespace Combat
{
	public static class DirUt
	{
		public static void VecToDir2(in Vector3 slashDir, out Dir out_dir1, out Dir out_dir2)
		{
			float x = slashDir.x;
			float z = slashDir.z;
			float y = slashDir.y * 3f;
			Vector3Int dirs = new Vector3Int(0, 2, 4);
			if (x < 0f)
			{
				dirs.x = 1;
				x = -x;
			}

			if (y < 0f)
			{
				dirs.y = 3;
				y = -y;
			}

			if (z < 0f)
			{
				dirs.z = 5;
				z = -z;
			}

			if (x < y)
			{
				int tmp = dirs.x;
				dirs.x = dirs.y;
				dirs.y = tmp;
				if (z > y)
				{
					int tmp2 = dirs.x;
					dirs.x = dirs.z;
					dirs.z = tmp2;
				}
			}
			else if (z > x)
			{
				int tmp3 = dirs.x;
				dirs.x = dirs.z;
				dirs.z = tmp3;
			}

			out_dir1 = (Dir)dirs.x;
			out_dir2 = (Dir)dirs.y;
		}
	}
}
