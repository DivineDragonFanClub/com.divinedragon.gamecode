using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class Map
	{

		public static readonly int Layer_CameraTransparent = LayerMask.NameToLayer("Camera_Transparent");
		public const int LOD_COUNT = 6;
		public const float CELL_SIZE = 5f;
		public const float CELL_INV = 0.2f;
		public const float CELL_HALF = 2.5f;
		public const float CELL_QUATER = 1.25f;
		public const float CELL_OCTER = 0.625f;
		public const float CELL_OFFSET = 0.125f;
		public const float CELL_SLOPE = 1.75f;
		public static readonly Vector3 CELL_SIZE3 = new Vector3(5f, 5f, 5f);
		public const float RAY_RADUIS = 5f / 128f;
		public const float RAY_OFFSET = 5f / 128f;
		public static readonly Vector3[] RAY_OFFSETS = new Vector3[5]
		{
			new Vector3(0.0390625f, 0f, -0.0390625f),
			new Vector3(-0.0390625f, 0f, -0.0390625f),
			new Vector3(-0.0390625f, 0f, 0.0390625f),
			new Vector3(0.0390625f, 0f, 0.0390625f),
			new Vector3(0f, 0f, 0f)
		};
		public static readonly Vector3[] CELL_OFFSETS = new Vector3[5]
		{
			new Vector3(0f, 0f, 5f),
			new Vector3(5f, 0f, 5f),
			new Vector3(5f, 0f, 0f),
			new Vector3(0f, 0f, 0f),
			new Vector3(2.5f, 0f, 2.5f)
		};
		public const float OFFSET_RATIO = 1.0158731f;
		private static List<MapObject> s_EventList = new List<MapObject>(32);
		private static RaycastHit[] s_EventHits = new RaycastHit[32];
		private static readonly char[] AttributeSeparator = new char[1]
		{
			'_'
		};
		private static readonly int RenderLayerMask = LayerMask.GetMask("Default", "Map_Low", "Map_Detail", "Map_Common");
		private static readonly int ColliderLayerMask = LayerMask.GetMask("Height_Detail", "Height_Low", "Height_Over", "Height_Slope");
		private static readonly int AttributeLayerMask = LayerMask.GetMask("Height_Detail", "Water", "Map_Attr");
		private const float RAY_HEIGHT_EVENT = 500f;
		private const float RAY_HEIGHT_GROUND = 3f;
		private const float RAY_DISTANCE_GROUND = 30f;
		public static BindHolder s_UpdateBinder = new BindHolder();

		[MethodImpl((MethodImplOptions)256)]
		public static float GetHeight(Vector3 pos)
		{
			return GetHeight(pos.x, pos.z);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float GetHeight(float x, float z)
		{
			if (SingletonClass<MapHeight>.Instance == null)
			{
				return 0f;
			}

			return SingletonClass<MapHeight>.Instance.Get(new UnityEngine.Vector3(x, 0f, z), MapHeight.Layers.Over);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static float CellToWorld(int v)
		{
			return (v + 256) * 5f + 2.5f + -1280f;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int WorldToCell(float v)
		{
			return (int)((v + 1280f) * 0.2f) - 256;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Vector3 CellToWorld(int x, int z)
		{
			float worldX = CellToWorld(x);
			float worldZ = CellToWorld(z);
			return new Vector3(worldX, GetHeight(worldX, worldZ), worldZ);
		}

		private static MapObject GetEventObject(int x, int z, MapObject.Kinds kind)
		{
			foreach (MapObject mapObject in GetEventObjects(x, z))
			{
				if (mapObject.m_Kind == kind)
				{
					return mapObject;
				}
			}

			return null;
		}

		private static List<MapObject> GetEventObjects(int x, int z)
		{
			string[] layerNames = new string[]
			{
				"Event_Trigger"
			};
			int layerMask = LayerMask.GetMask(layerNames);
			s_EventList.Clear();
			Ray ray = new Ray(new Vector3((x + 256) * CELL_SIZE + CELL_HALF + CELL_OFFSET, 500f, (z + 256) * CELL_SIZE + CELL_HALF + CELL_OFFSET), new Vector3(0f, -1f, 0f));
			int count = Physics.RaycastNonAlloc(ray, s_EventHits, 1000f, layerMask);
			for (int i = 0; i < count; i++)
			{
				MapObject item = s_EventHits[i].transform.GetComponentInParent<MapObject>();
				if (item != null)
				{
					s_EventList.Add(item);
				}
			}

			return s_EventList;
		}

		public static GroundAttribute GetGroundAttribute(Vector3 pos)
		{
			Vector3 origin;
			origin.y = pos.y + 3f;
			origin.x = pos.x + 0f;
			origin.z = pos.z + 0f;
			return GetGroundAttribute(origin, 0.0390625f, new Vector3(0f, -1f, 0f), 30f, AttributeLayerMask);
		}

		public static GroundAttribute GetGroundAttribute(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask)
		{
			RaycastHit hit = default(RaycastHit);
			if (SingletonMonoBehaviour<GroundOverlap>.Instance != null)
			{
				return SingletonMonoBehaviour<GroundOverlap>.Instance.GetAttribute();
			}

			if (Physics.SphereCast(origin, radius, direction, out hit, maxDistance, layerMask))
			{
				return GetGroundAttribute(ref hit);
			}

			return null;
		}

		private static GroundAttribute GetGroundAttribute(ref RaycastHit hit)
		{
			string attributeName = GetAttributeName(hit);
			GroundAttribute result = null;
			if (!string.IsNullOrEmpty(attributeName))
			{
				string[] names = attributeName.Split(AttributeSeparator, System.StringSplitOptions.RemoveEmptyEntries);
				string name = names.Length < 2 ? names[0] : names[1];
				result = StructData<GroundAttribute>.TryGet(name);
			}

			return result;
		}

		private static string GetAttributeName(RaycastHit hit)
		{
			IPaintGetter paintGetter = null;
			MeshRenderer meshRenderer = null;
			if (!(hit.collider != null))
			{
				return null;
			}

			GameObject gameObject = hit.collider.gameObject;
			if (!(gameObject != null))
			{
				return null;
			}

			if (gameObject.TryGetComponent<IPaintGetter>(out paintGetter))
			{
				string name = paintGetter.Get(hit.point.x, hit.point.z);
				if (!string.IsNullOrEmpty(name))
				{
					return name;
				}
			}

			UnityEngine.Object target = gameObject;
			if (hit.collider.sharedMaterial != null)
			{
				target = hit.collider.sharedMaterial;
			}
			else
			{
				if (gameObject.TryGetComponent<MeshRenderer>(out meshRenderer) && meshRenderer.sharedMaterial != null)
				{
					target = meshRenderer.sharedMaterial;
				}
				else
				{
					MapObject mapObject = gameObject.GetComponentInParent<MapObject>();
					if (mapObject != null)
					{
						target = mapObject.gameObject;
					}
				}
			}

			return target.name;
		}

		private static void SetEnable(Transform transform, bool enable, int renderMask, int colliderMask)
		{
			Renderer renderer = null;
			Collider collider = null;
			if (transform != null)
			{
				int layerMask = 1 << transform.gameObject.layer;
				if ((layerMask & renderMask) != 0 && transform.TryGetComponent<Renderer>(out renderer))
				{
					renderer.enabled = enable;
				}

				if ((layerMask & (colliderMask | renderMask)) != 0 && transform.TryGetComponent<Collider>(out collider))
				{
					collider.enabled = enable;
				}

				for (int index = 0; index < transform.childCount; index++)
				{
					SetEnable(transform.GetChild(index), enable, renderMask, colliderMask);
				}
			}
		}

		public static void SetColliderEnable(Transform transform, bool enable)
		{
			SetEnable(transform, enable, 0, ColliderLayerMask);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static int GetRange(Unit unit, Unit target)
		{
			if (unit == null)
			{
				return 0;
			}

			if (target == null)
			{
				return 0;
			}

			int unitX = unit.X;
			int unitZ = unit.Z;
			int unitSize = unit.Person == null ? 1 : unit.Person.BmapSize;
			int targetX = target.X;
			int targetZ = target.Z;
			int targetSize = target.Person == null ? 1 : target.Person.BmapSize;
			if ((targetSize | unitSize) != 1)
			{
				int bestUnitX = unitX;
				int bestUnitZ = unitZ;
				int bestTargetX = targetX;
				int bestTargetZ = targetZ;
				int minDist = 0xff;
				if (unitSize == 1 && targetSize != 1)
				{
					if (targetSize == 0)
					{
						return 0;
					}

					for (int z = targetZ; z != targetZ + targetSize; z++)
					{
						for (int x = targetX; x != targetX + targetSize; x++)
						{
							int dist = UnityEngine.Mathf.Abs(x - unitX) + UnityEngine.Mathf.Abs(z - unitZ);
							if (dist < minDist)
							{
								minDist = dist;
								bestTargetX = x;
								bestTargetZ = z;
							}
						}
					}
				}
				else if (unitSize == 1 || targetSize != 1)
				{
					if (targetSize == 0)
					{
						return 0;
					}

					if (unitSize == 0)
					{
						return 0;
					}

					for (int tz = targetZ; tz != targetZ + targetSize; tz++)
					{
						for (int tx = targetX; tx != targetX + targetSize; tx++)
						{
							for (int uz = unitZ; uz != unitZ + unitSize; uz++)
							{
								for (int ux = unitX; ux != unitX + unitSize; ux++)
								{
									int dist = UnityEngine.Mathf.Abs(tx - ux) + UnityEngine.Mathf.Abs(tz - uz);
									if (dist < minDist)
									{
										minDist = dist;
										bestUnitX = ux;
										bestUnitZ = uz;
										bestTargetX = tx;
										bestTargetZ = tz;
									}
								}
							}
						}
					}
				}
				else
				{
					if (unitSize == 0)
					{
						return 0;
					}

					for (int z = unitZ; z != unitZ + unitSize; z++)
					{
						for (int x = unitX; x != unitX + unitSize; x++)
						{
							int dist = UnityEngine.Mathf.Abs(targetX - x) + UnityEngine.Mathf.Abs(targetZ - z);
							if (dist < minDist)
							{
								minDist = dist;
								bestUnitX = x;
								bestUnitZ = z;
							}
						}
					}
				}

				unitX = bestUnitX;
				unitZ = bestUnitZ;
				targetX = bestTargetX;
				targetZ = bestTargetZ;
				if (minDist == 0xff)
				{
					return 0;
				}
			}

			return UnityEngine.Mathf.Abs(targetX - unitX) + UnityEngine.Mathf.Abs(targetZ - unitZ);
		}

		public static MapObject GetCannonObject(Vector3 pos)
		{
			int x = (int)((pos.x + 1280f) * CELL_INV) - 256;
			int z = (int)((pos.z + 1280f) * CELL_INV) - 256;
			return GetEventObject(x, z, (MapObject.Kinds)8);
		}

		public static bool GetBreakableRect(int x, int z, out int x1, out int z1, out int x2, out int z2)
		{
			x1 = x;
			z1 = z;
			x2 = x;
			z2 = z;
			MapOverlap.Data data = MapOverlap.GetData(x, z);
			if (data != null && data.CanBreakable())
			{
				return true;
			}

			bool result = false;
			App.Force.Type forceType = SingletonClass<MapSituation>.Instance.CurrentForceType;
			List<MapInspector> inspectors = MapInspectors.Inspectors;
			for (int i = 0; i < inspectors.Count; i++)
			{
				MapInspector inspector = inspectors[i];
				if (inspector.IsInside(x, z) && inspector.CanBreakable(forceType))
				{
					x1 = UnityEngine.Mathf.Min(x1, inspector.X1);
					z1 = UnityEngine.Mathf.Min(z1, inspector.Z1);
					x2 = UnityEngine.Mathf.Max(x2, inspector.X2);
					z2 = UnityEngine.Mathf.Max(z2, inspector.Z2);
					result = true;
				}
			}

			return result;
		}

		public static Vector3 BreakableCenterPosition(int x, int z)
		{
			int minX = 0;
			int minZ = 0;
			int maxX = 0;
			int maxZ = 0;
			UnityEngine.Vector3 result = UnityEngine.Vector3.zero;
			if (GetBreakableRect(x, z, out minX, out minZ, out maxX, out maxZ))
			{
				result.x = (CellToWorld(minX) + CellToWorld(maxX)) * 0.5f;
				result.z = (CellToWorld(minZ) + CellToWorld(maxZ)) * 0.5f;
			}
			else
			{
				result.x = CellToWorld(x);
				result.z = CellToWorld(z);
			}

			result.y = GetHeight(result.x, result.z);
			return result;
		}

		public Map()
		{
		}

		static Map()
		{
			Layer_CameraTransparent = LayerMask.NameToLayer("Camera_Transparent");
			CELL_SIZE3 = new Vector3(5f, 5f, 5f);
			RAY_OFFSETS = new Vector3[5]
			{
				new Vector3(0.0390625f, 0f, -0.0390625f),
				new Vector3(-0.0390625f, 0f, -0.0390625f),
				new Vector3(-0.0390625f, 0f, 0.0390625f),
				new Vector3(0.0390625f, 0f, 0.0390625f),
				new Vector3(0f, 0f, 0f)
			};
			CELL_OFFSETS = new Vector3[5]
			{
				new Vector3(0f, 0f, 5f),
				new Vector3(5f, 0f, 5f),
				new Vector3(5f, 0f, 0f),
				new Vector3(0f, 0f, 0f),
				new Vector3(2.5f, 0f, 2.5f)
			};
			s_EventList = new List<MapObject>(32);
			s_EventHits = new RaycastHit[32];
			AttributeSeparator = new char[1]
			{
				'_'
			};
			RenderLayerMask = LayerMask.GetMask("Default", "Map_Low", "Map_Detail", "Map_Common");
			ColliderLayerMask = LayerMask.GetMask("Height_Detail", "Height_Low", "Height_Over", "Height_Slope");
			AttributeLayerMask = LayerMask.GetMask("Height_Detail", "Water", "Map_Attr");
			s_UpdateBinder = new BindHolder();
		}
	}
}
