namespace Combat
{
	internal static class GranUtility
	{

		public static TR CalcWaitPosition(Character grandew, float distance = 1.5f, float degree = 90f)
		{
			Character master = grandew.Master;
			Character enemy = master.Enemy;
			return CalcWaitPosition(master, grandew, enemy, distance, degree);
		}

		public static TR CalcWaitPosition(Character master, Character grandew, Character enemy, float distance, float degree)
		{
			FXZ dirToTarget = (enemy != null) ? master.DirToEnemy2D : master.Dir2D;
			bool isLeft = master.IsLeftInScreenSpace;
			FXZ target = master.Pos2D;
			float rad = degree * 0.017453292f;
			if (!isLeft)
			{
				rad = degree * -0.017453292f;
			}

			TR point = CalcPoint(target, dirToTarget, rad, distance);
			TR result = default(TR);
			result.rotation = master.transform.rotation;
			result.position = new UnityEngine.Vector3(point.position.x, master.transform.position.y, point.position.z);
			return result;
		}

		private static TR CalcPoint(FXZ target, FXZ dirToTarget, float rad, float distance)
		{
			FXZ rotated = FXZ.Rotate(-dirToTarget, rad);
			UnityEngine.Vector3 position = target + rotated * distance;
			UnityEngine.Vector3 forward = -rotated;
			return new TR(position, forward);
		}

		public static FXZ CalcBehindAttackLine3(Character grandew, float ratio, float angle, float distance)
		{
			Character master = grandew.Master;
			Character enemy = grandew.Enemy;
			if (master == null || enemy == null)
			{
				return FXZ.Zero;
			}

			return CalcBehindAttackLine4(grandew, master.Pos2D, enemy.Pos2D, ratio, angle, distance);
		}

		public static FXZ CalcBehindAttackLine4(Character grandew, FXZ plpos, FXZ enpos, float ratio, float angle, float distance)
		{
			Character master = grandew.Master;
			if (master == null)
			{
				return FXZ.Zero;
			}

			if (!master.IsLeftInScreenSpace)
			{
				angle = -angle;
			}

			FXZ diff = enpos - plpos;
			FXZ dir = diff.normalized;
			FXZ lerp = FXZ.Lerp(plpos, enpos, ratio);
			return lerp - FXZ.Rotate(dir, angle * 0.017453292f) * distance;
		}
	}
}
