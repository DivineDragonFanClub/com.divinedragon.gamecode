using UnityEngine;

namespace Combat
{
	internal static class FXZEx
	{
		private struct HitPoint
		{
			public Vector3 pos;
			public Vector3 nrm;
			public int colIndex;
		}

		private static int layerMask;
		private static int LayerMask
		{
			get
			{
				if (layerMask == 0)
				{
					if (!Application.isPlaying)
					{
						Layer.Initialize();
					}

					layerMask = Layer.Mask.Ground;
				}

				return layerMask;
			}
		}

		public static Vector3 ToXHZ(this Vector3 xyz)
		{
			RaycastHit hit = default(RaycastHit);
			Vector3 down = Vector3.down;
			int layerMask = LayerMask;
			Vector3 origin = xyz;
			origin.y = 520f;
			if (Physics.Raycast(origin, down, out hit, 600f, layerMask))
			{
				origin = hit.point;
			}
			else
			{
				origin.y = -100f;
			}

			return origin;
		}

		public static Vector3 ToXHZ(this FXZ xz)
		{
			return ((Vector3)xz).ToXHZ();
		}

		public static float SampleHeight(this Vector3 xyz)
		{
			return xyz.ToXHZ().y;
		}

		public static float SampleHeight(this FXZ xz)
		{
			return ((Vector3)xz).ToXHZ().y;
		}

		public static Vector4 ToABCD(this Vector3 xyz)
		{
			RaycastHit hit = default(RaycastHit);
			Vector3 origin = new Vector3(xyz.x, 520f, xyz.z);
			float x;
			float y;
			float z;
			float w;
			if (Physics.Raycast(origin, Vector3.down, out hit, 600f, FXZEx.LayerMask))
			{
				x = hit.normal.x;
				y = hit.normal.y;
				z = hit.normal.z;
				w = hit.point.y;
			}
			else
			{
				x = 0f;
				y = 1f;
				z = 0f;
				w = -100f;
			}

			return new Vector4(x, y, z, w);
		}

		public static Vector4 ToWideABCD(this Vector3 centerPos)
		{
			bool out_PlaneIsFlat = false;
			return centerPos.ToWideABCD(out out_PlaneIsFlat);
		}

		public static Vector4 ToWideABCD(this Vector3 centerPos, out bool out_PlaneIsFlat)
		{
			RaycastHit hit;
			Vector3 origin = new Vector3(centerPos.x, 520f, centerPos.z);
			if (Physics.SphereCast(origin, 0.05f, Vector3.down, out hit, 600f, LayerMask))
			{
				Vector3 center = hit.point;
				float height = center.y;
				Vector3 centerNormal = hit.normal;
				Vector3 normal = centerNormal;
				int centerTriangle = hit.triangleIndex;
				HitPoint[] points = new HitPoint[7];
				float rayHeight = height + 1f;
				out_PlaneIsFlat = true;
				float maxY = -float.MaxValue;
				bool missed = false;
				float sumY = 0f;
				int maxIndex = -2;
				int minIndex = -1;
				float minY = float.MaxValue;
				for (int i = 0; i < 7; i++)
				{
					float sin = Mathf.Sin((float)i * 0.8975979f);
					float cos = Mathf.Cos((float)i * 0.8975979f);
					float px = center.x + cos;
					float pz = center.z + sin;
					if (Physics.Linecast(new Vector3(center.x, rayHeight, center.z), new Vector3(px, rayHeight, pz), out hit, Layer.Mask.Objects))
					{
						px = hit.point.x - cos * 0.1f;
						pz = hit.point.z - sin * 0.1f;
					}

					if (Physics.SphereCast(new Vector3(px, rayHeight, pz), 0.05f, Vector3.down, out hit, 2f, LayerMask))
					{
						points[i].pos = hit.point;
						points[i].nrm = hit.normal;
						points[i].colIndex = hit.triangleIndex;
					}
					else
					{
						points[i].pos = new Vector3(px, height, pz);
						hit.normal = centerNormal;
						points[i].nrm = centerNormal;
						points[i].colIndex = centerTriangle;
						out_PlaneIsFlat = false;
						missed = true;
					}

					float y = hit.point.y;
					Vector3 hitNormal = hit.normal;
					normal.x += hitNormal.x;
					normal.y += hitNormal.y;
					normal.z += hitNormal.z;
					int colIndex = points[i].colIndex;
					if (y > maxY)
					{
						maxY = y;
						maxIndex = i;
					}

					sumY += y;
					if (y < minY)
					{
						minY = y;
						minIndex = i;
					}

					out_PlaneIsFlat = out_PlaneIsFlat && centerTriangle == colIndex && colIndex != -1;
				}

				if (missed || (minIndex != maxIndex && !out_PlaneIsFlat))
				{
					out_PlaneIsFlat = true;
					for (int j = 0; j < points.Length; j++)
					{
						Vector3 dir = new Vector3(points[j].pos.x - center.x, points[j].pos.y - height, points[j].pos.z - center.z).normalized;
						float dot = centerNormal.z * dir.z + centerNormal.x * dir.x + centerNormal.y * dir.y;
						if (dot < -0.052335955f || dot > 0.052335955f)
						{
							out_PlaneIsFlat = false;
							break;
						}
					}

					if (!out_PlaneIsFlat)
					{
						normal.Normalize();
						height = Mathf.Max(((maxY + minY) * 0.5f + sumY / 7f) * 0.5f, height);
						centerNormal = normal;
						if (minIndex >= 0)
						{
							Vector3 slope = new Vector3(points[minIndex].pos.x - points[maxIndex].pos.x, points[minIndex].pos.y - points[maxIndex].pos.y, points[minIndex].pos.z - points[maxIndex].pos.z).normalized;
							Vector3 side = new Vector3(0f - slope.z, 0f, slope.x).normalized;
							Vector3 up = Vector3.Cross(slope, side).normalized;
							float absY = Mathf.Abs(up.y);
							if (absY < normal.y)
							{
								centerNormal = new Vector3(up.y >= 0f ? up.x : 0f - up.x, absY, up.y >= 0f ? up.z : 0f - up.z);
							}
						}
					}
				}
				else
				{
					out_PlaneIsFlat = true;
				}

				return new Vector4(centerNormal.x, centerNormal.y, centerNormal.z, height);
			}

			out_PlaneIsFlat = false;
			float flatX = 0f;
			float flatY = 1f;
			float flatZ = 0f;
			float flatW = -100f;
			return new Vector4(flatX, flatY, flatZ, flatW);
		}
	}
}
