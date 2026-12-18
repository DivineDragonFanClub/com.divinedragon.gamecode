using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	public sealed class DressUtility
	{
		private HierarchyCache bodyCache;
		public HierarchyCache Cache
		{
			get
			{
				return bodyCache;
			}
		}

		public Transform this[string name]
		{
			get
			{
				return bodyCache[name];
			}
		}

		public DressUtility(Transform bodyRoot)
		{
			bodyCache = new HierarchyCache(bodyRoot);
		}

		public void TransplantDressOnlyBones(Transform dress)
		{
			HierarchyCache dressCache = new HierarchyCache(dress);
			foreach (KeyValuePair<string, Transform> pair in dressCache.Dic)
			{
				string key = pair.Key;
				Transform bone = pair.Value;
				if (bone.parent == null)
				{
					continue;
				}

				if (bodyCache[key] == null)
				{
					bodyCache.Dic.Add(key, bone);
					Transform newParent = bodyCache[bone.parent.name];
					if (newParent)
					{
						bone.SetParent(newParent, false);
					}
				}
			}
		}

		public void TransplantSkinnedMesh(GameObject dressGO, SkinnedMeshRenderer[] dressMeshes, string parentName = "meshGP")
		{
			Transform parent = bodyCache[parentName];
			if (parent == null)
			{
				return;
			}

			foreach (SkinnedMeshRenderer mesh in dressMeshes)
			{
				Transform[] bones = mesh.bones;
				Transform[] newBones = new Transform[bones.Length];
				for (int i = 0; i < bones.Length; i++)
				{
					Transform bone = bodyCache[bones[i].name];
					if (bone)
					{
						newBones[i] = bone;
					}
				}

				mesh.bones = newBones;
				mesh.gameObject.transform.SetParent(parent, false);
				mesh.rootBone = bodyCache[mesh.rootBone.name];
			}

			dressGO.Destroy();
		}

		public void TransplantMesh(GameObject accGO, string parentName = "meshGP")
		{
			Transform parent = bodyCache[parentName];
			if (parent == null)
			{
				return;
			}

			accGO.transform.SetParent(parent, false);
		}
	}
}
