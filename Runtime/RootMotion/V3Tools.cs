using UnityEngine;

namespace RootMotion
{
	public static class V3Tools
	{

		public static Vector3 ExtractVertical(Vector3 v, Vector3 verticalAxis, float weight)
		{
			if (weight == 0f)
			{
				return Vector3.zero;
			}

			return Vector3.Project(v, verticalAxis) * weight;
		}

		public static Vector3 ExtractHorizontal(Vector3 v, Vector3 normal, float weight)
		{
			if (weight == 0f)
			{
				return Vector3.zero;
			}

			Vector3 tangent = v;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			return Vector3.Project(v, tangent) * weight;
		}

		public static Vector3 ClampDirection(Vector3 direction, Vector3 normalDirection, float clampWeight, int clampSmoothing, out bool changed)
		{
			changed = false;
			if (clampWeight <= 0f)
			{
				return direction;
			}

			if (clampWeight >= 1f)
			{
				changed = true;
				return normalDirection;
			}

			float angle = Vector3.Angle(normalDirection, direction);
			float dot = angle / -180f + 1f;
			if (dot > clampWeight)
			{
				return direction;
			}

			changed = true;
			float targetClampMlp = clampWeight > 0f ? Mathf.Clamp(1f - (clampWeight - dot) / (1f - dot), 0f, 1f) : 1f;
			float clampMlp = clampWeight > 0f ? Mathf.Clamp(dot / clampWeight, 0f, 1f) : 1f;
			for (int i = 0; i < clampSmoothing; i++)
			{
				clampMlp = Mathf.Sin(clampMlp * 3.1415927f * 0.5f);
			}

			return Vector3.Slerp(normalDirection, direction, clampMlp * targetClampMlp);
		}

		public static Vector3 LineToPlane(Vector3 origin, Vector3 direction, Vector3 planeNormal, Vector3 planePoint)
		{
			float dot = Vector3.Dot(direction, planeNormal);
			if (dot == 0f)
			{
				return Vector3.zero;
			}

			float distance = Vector3.Dot(planePoint - origin, planeNormal) / dot;
			return origin + direction.normalized * distance;
		}
	}
}
