using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class MapHeight : SingletonClass<MapHeight>
	{
		public enum Layers
		{
			Under,
			Over,
			Num
		}

		public class CellInfo
		{
			public float[] heights;
			public Vector3[] normals;
			public int[] layers;
			public CellInfo()
			{
				heights = new float[5];
				normals = new UnityEngine.Vector3[5];
				layers = new int[5];
				Clear();
			}

			public void Clear()
			{
				for (int i = 0; i < 5; i++)
				{
					heights[i] = 0f;
					normals[i] = UnityEngine.Vector3.up;
					layers[i] = 0;
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Copy(CellInfo src)
			{
				for (int i = 0; i < 5; i++)
				{
					heights[i] = src.heights[i];
					normals[i] = src.normals[i];
					layers[i] = src.layers[i];
				}
			}
		}

		public class CellMap
		{
			private CellInfo[] m_Cells;
			private int m_LayerMaskA;
			private int m_LayerMaskB;
			public CellMap(int layerMaskA, int layerMaskB)
			{
				m_Cells = new CellInfo[1024];
				for (int i = 0; i < 1024; i++)
				{
					m_Cells[i] = new CellInfo();
				}

				m_LayerMaskA = layerMaskA;
				m_LayerMaskB = layerMaskB;
			}

			[MethodImpl((MethodImplOptions)256)]
			public float GetHeight(int x, int z, int index)
			{
				if (z < 0 || x < 0 || x > 31 || z > 31)
				{
					float rayX = x * 5f + Map.CELL_OFFSETS[index].x;
					float rayZ = z * 5f + Map.CELL_OFFSETS[index].z;
					UnityEngine.RaycastHit hit;
					if (!UnityEngine.Physics.Raycast(new UnityEngine.Vector3(rayX, 250f, rayZ), new UnityEngine.Vector3(0f, -1f, 0f), out hit, 500f, m_LayerMaskA) && !UnityEngine.Physics.Raycast(new UnityEngine.Vector3(rayX, 250f, rayZ), new UnityEngine.Vector3(0f, -1f, 0f), out hit, 500f, m_LayerMaskB))
					{
						return 0f;
					}

					return hit.point.y;
				}

				return m_Cells[x + z * 32].heights[index];
			}

			[MethodImpl((MethodImplOptions)256)]
			public CellInfo Get(int x, int z)
			{
				return m_Cells[x + z * 32];
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Update(int x, int z)
			{
				CellInfo cell = m_Cells[x + z * 32];
				for (int i = 0; i < 5; i++)
				{
					float px = (float)x * 5f + Map.CELL_OFFSETS[i].x + Map.RAY_OFFSETS[i].x;
					float pz = (float)z * 5f + Map.CELL_OFFSETS[i].z + Map.RAY_OFFSETS[i].z;
					UnityEngine.RaycastHit hit;
					if (UnityEngine.Physics.Raycast(new UnityEngine.Vector3(px, 250f, pz), new UnityEngine.Vector3(0f, -1f, 0f), out hit, 500f, m_LayerMaskA) || UnityEngine.Physics.Raycast(new UnityEngine.Vector3(px, 250f, pz), new UnityEngine.Vector3(0f, -1f, 0f), out hit, 500f, m_LayerMaskB))
					{
						cell.heights[i] = hit.point.y;
						cell.normals[i] = hit.normal;
						cell.layers[i] = hit.collider.gameObject.layer;
					}
					else
					{
						cell.heights[i] = 0f;
						cell.normals[i] = UnityEngine.Vector3.up;
						cell.layers[i] = 0;
					}
				}

				float baseHeight = cell.heights[4];
				cell.heights[0] = baseHeight + (cell.heights[0] - baseHeight) * 1.0158731f;
				cell.heights[1] = baseHeight + (cell.heights[1] - baseHeight) * 1.0158731f;
				cell.heights[2] = baseHeight + (cell.heights[2] - baseHeight) * 1.0158731f;
				cell.heights[3] = baseHeight + (cell.heights[3] - baseHeight) * 1.0158731f;
				float max = UnityEngine.Mathf.Max(UnityEngine.Mathf.Max(cell.heights[0], cell.heights[1]), UnityEngine.Mathf.Max(cell.heights[2], cell.heights[3]));
				float min = UnityEngine.Mathf.Min(UnityEngine.Mathf.Min(cell.heights[0], cell.heights[1]), UnityEngine.Mathf.Min(cell.heights[2], cell.heights[3]));
				if (max - min <= 5.25f)
				{
					cell.heights[0] = (float)(int)(cell.heights[0] * 10f) * 0.1f;
					cell.heights[1] = (float)(int)(cell.heights[1] * 10f) * 0.1f;
					cell.heights[2] = (float)(int)(cell.heights[2] * 10f) * 0.1f;
					cell.heights[3] = (float)(int)(cell.heights[3] * 10f) * 0.1f;
					cell.heights[4] = (float)(int)(cell.heights[4] * 10f) * 0.1f;
				}
				else
				{
					float flat = UnityEngine.Mathf.Max(UnityEngine.Mathf.Max(cell.heights[0], cell.heights[1]), UnityEngine.Mathf.Max(cell.heights[2], cell.heights[3]));
					flat = (float)(int)flat;
					cell.heights[0] = flat;
					cell.normals[0] = UnityEngine.Vector3.up;
					cell.heights[1] = flat;
					cell.normals[1] = UnityEngine.Vector3.up;
					cell.heights[2] = flat;
					cell.normals[2] = UnityEngine.Vector3.up;
					cell.heights[3] = flat;
					cell.normals[3] = UnityEngine.Vector3.up;
					cell.heights[4] = flat;
					cell.normals[4] = UnityEngine.Vector3.up;
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsLayerMask(int x, int z, int layerMask)
			{
				var layers = m_Cells[x + z * 32].layers;
				return ((1 << layers[0] | 1 << layers[1] | 1 << layers[2] | 1 << layers[3] | 1 << layers[4]) & layerMask) != 0;
			}
		}

		private class EdgeIndex
		{
			public int Index1;
			public int Index2;
			public EdgeIndex()
			{
			}
		}

		public const int R = 4;
		public const int N = 5;
		public const int W = 32;
		public const int H = 32;
		private CellMap[] m_CellMaps;
		private int[] m_LayerMasksA;
		private int[] m_LayerMasksB;
		private int m_LayerMaskOver;
		private static readonly Vector3 ZERO = new Vector3(0f, 0f, 0f);
		private static readonly EdgeIndex[] s_EdgeIndexes = new EdgeIndex[16]
		{
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			},
			new EdgeIndex
			{
				Index1 = 3,
				Index2 = 0
			},
			new EdgeIndex
			{
				Index1 = 1,
				Index2 = 2
			},
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			},
			new EdgeIndex
			{
				Index1 = 2,
				Index2 = 3
			},
			new EdgeIndex
			{
				Index1 = 3,
				Index2 = 3
			},
			new EdgeIndex
			{
				Index1 = 2,
				Index2 = 2
			},
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			},
			new EdgeIndex
			{
				Index1 = 0,
				Index2 = 1
			},
			new EdgeIndex
			{
				Index1 = 0,
				Index2 = 0
			},
			new EdgeIndex
			{
				Index1 = 1,
				Index2 = 1
			},
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			},
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			},
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			},
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			},
			new EdgeIndex
			{
				Index1 = 4,
				Index2 = 4
			}
		};

		public MapHeight()
		{
			m_LayerMaskOver = UnityEngine.LayerMask.GetMask("Height_Over");
			m_LayerMasksA = new int[2];
			m_LayerMasksA[1] = UnityEngine.LayerMask.GetMask("Height_Low", "Height_Over");
			m_LayerMasksA[0] = UnityEngine.LayerMask.GetMask("Height_Low");
			m_LayerMasksB = new int[2];
			m_LayerMasksB[1] = UnityEngine.LayerMask.GetMask("Height_Detail");
			m_LayerMasksB[0] = UnityEngine.LayerMask.GetMask("Height_Detail");
			m_CellMaps = new CellMap[2];
			m_CellMaps[0] = new CellMap(m_LayerMasksA[0], m_LayerMasksB[0]);
			m_CellMaps[1] = new CellMap(m_LayerMasksA[1], m_LayerMasksB[1]);
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Update(int x, int z)
		{
			m_CellMaps[1].Update(x, z);
			if (!m_CellMaps[1].IsLayerMask(x, z, m_LayerMaskOver))
			{
				m_CellMaps[0].Get(x, z).Copy(m_CellMaps[1].Get(x, z));
			}
			else
			{
				m_CellMaps[0].Update(x, z);
			}
		}

		protected override void OnUpdate()
		{
			if (MapImage.Instance)
			{
				int x1 = MapImage.Instance.X1;
				int z1 = MapImage.Instance.Z1;
				int x2 = MapImage.Instance.X2;
				int z2 = MapImage.Instance.Z2;
				for (int z = z1; z <= z2; z++)
				{
					for (int x = x1; x <= x2; x++)
					{
						Update(x, z);
					}
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public float Get(Vector3 pos, Layers layer)
		{
			float cellX = (pos.x + 1280f) * 0.2f;
			float cellZ = (pos.z + 1280f) * 0.2f;
			int ix = (int)cellX - 256;
			int iz = (int)cellZ - 256;
			float result;
			if (ix < 0 || iz < 0 || ix > 31 || iz > 31)
			{
				int layerMaskA = m_LayerMasksA[(int)layer];
				int layerMaskB = m_LayerMasksB[(int)layer];
				RaycastHit hit = default(RaycastHit);
				result = 0f;
				Vector3 origin = new Vector3(pos.x, 250f, pos.z);
				if (Physics.Raycast(origin, Vector3.down, out hit, 500f, layerMaskA) || Physics.Raycast(new Vector3(pos.x, 250f, pos.z), Vector3.down, out hit, 500f, layerMaskB))
				{
					result = hit.point.y;
				}
			}
			else
			{
				float bz = 5f;
				float ax = 0f;
				float fx = UnityEngine.Mathf.Clamp(pos.x - (float)ix * 5f, 0f, 5f);
				float fz = UnityEngine.Mathf.Clamp(pos.z - (float)iz * 5f, 0f, 5f);
				float ah;
				float bh;
				float az;
				if (fx <= fz)
				{
					if (fx + fz <= 5f)
					{
						ah = Get(ix, iz, 3, layer);
						bh = Get(ix, iz, 0, layer);
						az = 0f;
					}
					else
					{
						ah = Get(ix, iz, 0, layer);
						bh = Get(ix, iz, 1, layer);
						az = 5f;
						bz = 5f;
					}
				}
				else
				{
					ax = 5f;
					if (fx + fz <= 5f)
					{
						ah = Get(ix, iz, 2, layer);
						bh = Get(ix, iz, 3, layer);
						az = 0f;
						bz = 0f;
					}
					else
					{
						ah = Get(ix, iz, 1, layer);
						bh = Get(ix, iz, 2, layer);
						az = 5f;
						bz = 0f;
					}
				}

				float ch = Get(ix, iz, 4, layer);
				Vector3 lhs = new Vector3(az - ax, bh - ah, bz - az);
				Vector3 rhs = new Vector3(2.5f - ax, ch - ah, 2.5f - az);
				Vector3 normal = Vector3.Normalize(Vector3.Cross(lhs, rhs));
				float nx = normal.x;
				float ny = normal.y;
				float nz = normal.z;
				float dx = (fx - ax) * nx;
				float dz = (fz - az) * nz;
				float distTop = dz + dx + (1000f - ah) * ny;
				float distBottom = dz + dx + (-10000f - ah) * ny;
				if (((0f <= distTop) || (0f <= distBottom)) && ((distTop <= 0f) || (distBottom <= 0f)))
				{
					float planeD = az * nz + ax * nx + ah * ny;
					float lengthTop = UnityEngine.Mathf.Abs((fz * nz + fx * nx + ny * 1000f) - planeD);
					float lengthBottom = UnityEngine.Mathf.Abs((fz * nz + fx * nx + ny * -10000f) - planeD);
					result = (lengthTop / (lengthTop + lengthBottom)) * -11000f + 1000f;
				}
				else
				{
					result = 0f;
				}
			}

			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public float Get(float x, float z, Layers layer)
		{
			int ix = (int)((x + 1280f) * 0.2f) - 256;
			int iz = (int)((z + 1280f) * 0.2f) - 256;
			float result = 0f;
			if (ix < 0 || iz < 0 || ix > 31 || iz > 31)
			{
				int layerMask = m_LayerMasksA[(int)layer];
				int layerMaskOver = m_LayerMasksB[(int)layer];
				UnityEngine.RaycastHit hit;
				if (UnityEngine.Physics.Raycast(new UnityEngine.Vector3(x, 250f, z), UnityEngine.Vector3.down, out hit, 500f, layerMask) || UnityEngine.Physics.Raycast(new UnityEngine.Vector3(x, 250f, z), UnityEngine.Vector3.down, out hit, 500f, layerMaskOver))
				{
					result = hit.point.y;
				}
			}
			else
			{
				float cx = UnityEngine.Mathf.Clamp(x - (float)ix * 5f, 0f, 5f);
				float cz = UnityEngine.Mathf.Clamp(z - (float)iz * 5f, 0f, 5f);
				float ax;
				float az;
				float bz;
				float ah;
				float bh;
				if (cx <= cz)
				{
					if (cx + cz <= 5f)
					{
						ah = Get(ix, iz, 3, layer);
						bh = Get(ix, iz, 0, layer);
						ax = 0f;
						az = 0f;
						bz = 5f;
					}
					else
					{
						ah = Get(ix, iz, 0, layer);
						bh = Get(ix, iz, 1, layer);
						ax = 0f;
						az = 5f;
						bz = 5f;
					}
				}
				else
				{
					if (cx + cz <= 5f)
					{
						ah = Get(ix, iz, 2, layer);
						bh = Get(ix, iz, 3, layer);
						ax = 5f;
						az = 0f;
						bz = 0f;
					}
					else
					{
						ah = Get(ix, iz, 1, layer);
						bh = Get(ix, iz, 2, layer);
						ax = 5f;
						az = 5f;
						bz = 0f;
					}
				}

				float centerHeight = Get(ix, iz, 4, layer);
				UnityEngine.Vector3 lhs = new UnityEngine.Vector3(az - ax, bh - ah, bz - az);
				UnityEngine.Vector3 rhs = new UnityEngine.Vector3(2.5f - ax, centerHeight - ah, 2.5f - az);
				UnityEngine.Vector3 normal = UnityEngine.Vector3.Normalize(UnityEngine.Vector3.Cross(lhs, rhs));
				float px = (cx - ax) * normal.x;
				float pz = (cz - az) * normal.z;
				float top = pz + px + (1000f - ah) * normal.y;
				float bottom = pz + px + (-10000f - ah) * normal.y;
				if ((top >= 0f || bottom >= 0f) && (top <= 0f || bottom <= 0f))
				{
					float planeD = az * normal.z + ax * normal.x + ah * normal.y;
					float dist1 = UnityEngine.Mathf.Abs((cz * normal.z + cx * normal.x + normal.y * 1000f) - planeD);
					float dist2 = UnityEngine.Mathf.Abs((cz * normal.z + cx * normal.x + normal.y * -10000f) - planeD);
					result = (dist1 / (dist1 + dist2)) * -11000f + 1000f;
				}
			}

			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public float Get(int x, int z, int index, Layers layer)
		{
			return m_CellMaps[(int)layer].GetHeight(x, z, index);
		}
	}
}
