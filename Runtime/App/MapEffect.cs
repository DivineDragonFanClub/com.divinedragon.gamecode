using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class MapEffect : SingletonClass<MapEffect>
	{
		private class LocationNode : Pool.Node
		{
			public string Name;
			public Vector3 Position;
			public Quaternion Rotation;
			public ResourceObject Effect;
			public override void OnEnter()
			{
			}

			public override void OnExit()
{}
			public LocationNode()
			{
				return;
			}
		}

		private class LocationPool : Pool.List<LocationNode>
		{
			public LocationPool() : base(256)
			{
			}
		}

		private static GameObject s_Root;
		private LocationPool m_Pool;

		public static GameObject TryCreateRoot()
		{
			if (s_Root == null)
			{
				s_Root = Ut.TryCreateRootObject("EffectRoot");
			}

			return s_Root;
		}

		protected override void OnCreate()
		{
			foreach (EffectData effect in StructData<EffectData>.GetList())
			{
				int resident = (int)effect.Resident;
				if (resident == 3)
				{
					ResourceManager.LoadGlobalAsync<UnityEngine.GameObject>(effect.GetPath((EffectData.Modes)0), null);
					ResourceManager.LoadGlobalAsync<UnityEngine.GameObject>(effect.GetPath(EffectData.Modes.Bmap), null);
				}
				else if (resident == 2)
				{
					ResourceManager.LoadGlobalAsync<UnityEngine.GameObject>(effect.GetPath(EffectData.Modes.Bmap), null);
				}
				else if (resident == 1)
				{
					ResourceManager.LoadGlobalAsync<UnityEngine.GameObject>(effect.GetPath((EffectData.Modes)0), null);
				}
			}
		}

		protected override void OnUpdate()
		{
			MapImage mapImage = SingletonClass<MapImage>.Instance;
			if (mapImage != null)
			{
				GameObject root = s_Root;
				if (root != null)
				{
					for (int index = 0; index < root.transform.childCount; index++)
					{
						Transform child = root.transform.GetChild(index);
						int x = (int)((child.position.z + 1280f) * 0.2f) - 256;
						int z = (int)((child.position.x + 1280f) * 0.2f) - 256;
						if (((mapImage.Z2 - z) * (z - mapImage.Z1) | (mapImage.X2 - x) * (x - mapImage.X1)) >= 0)
						{
							byte terrainId = mapImage.Terrain.Get(x, z);
							TerrainData terrainData = StructData<TerrainData>.TryGet(terrainId);
							bool isRoof = terrainData.IsRoof();
							if (isRoof == child.gameObject.activeSelf)
							{
								child.gameObject.SetActive(!isRoof);
							}
						}
					}
				}
			}
		}

		public static bool Play(string name, UnitModel model)
		{
			if (!model)
			{
				return false;
			}

			var position = model.GetEffectPosition();
			var rotation = UnityEngine.Quaternion.identity;
			return Play(name, position, rotation);
		}

		public static bool Play(string name, Vector3 position, Quaternion rotation)
		{
			EffectSequence seq;
			if (StructData<EffectSequence>.TryGet(name, out seq))
			{
				return Play(seq, position, rotation);
			}

			EffectData data;
			if (StructData<EffectData>.TryGet(name, out data))
			{
				return Play(data, position, rotation);
			}

			return false;
		}

		private static bool CanPlaying()
		{
			if (Fade.IsFadeOut())
			{
				return false;
			}

			return !MapHistory.RewindIsPreviewing();
		}

		public static bool Play(EffectSequence seq, Vector3 position, Quaternion rotation)
		{
			bool canPlay = CanPlaying();
			bool result = false;
			if (seq != null && canPlay)
			{
				GameObject parent = TryCreateRoot();
				seq.PlaySequence(EffectData.Modes.Bmap, parent, position, rotation);
				result = true;
			}

			return result;
		}

		public static bool Play(EffectData data, Vector3 position, Quaternion rotation)
		{
			bool canPlay = CanPlaying();
			bool result = false;
			if (data != null && canPlay)
			{
				GameObject parent = TryCreateRoot();
				data.PlayBmap(parent)?.SetPosition(position)?.SetRotation(rotation);
				result = true;
			}

			return result;
		}

		public MapEffect()
		{
			m_Pool = new LocationPool();
		}
	}
}
