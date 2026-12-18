using UnityEngine;

namespace Combat
{
	public sealed class BakedMesh : MonoBehaviour
	{
		private MeshFilter _meshFilter;
		private MeshRenderer _meshRenderer;
		private bool twice;
		private bool isSkinnedMesh;
		private MeshFilter meshFilter
		{
			get
			{
				if (_meshFilter == null)
				{
					_meshFilter = GetComponent<MeshFilter>();
				}

				return _meshFilter;
			}
		}

		private MeshRenderer meshRenderer
		{
			get
			{
				if (_meshRenderer == null)
				{
					_meshRenderer = GetComponent<MeshRenderer>();
				}

				return _meshRenderer;
			}
		}

		public static BakedMesh Create(Transform parent)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.SetParent(parent);
			gameObject.AddComponent<MeshFilter>();
			gameObject.AddComponent<MeshRenderer>();
			return gameObject.AddComponent<BakedMesh>();
		}

		private void OnDestroy()
		{
			if (isSkinnedMesh)
			{
				Kaneko.Destroy(meshFilter.sharedMesh);
			}
		}

		public void BakeFrom(SkinnedMeshRenderer skmesh, bool omit2nd = false)
		{
			if (!twice || !omit2nd)
			{
				Mesh mesh = meshFilter.sharedMesh;
				if (mesh == null)
				{
					mesh = new Mesh();
				}

				skmesh.BakeMesh(mesh);
				meshFilter.sharedMesh = mesh;
				isSkinnedMesh = true;
			}

			meshRenderer.materials = skmesh.materials;
			Vector3 position = skmesh.transform.position;
			transform.SetPositionAndRotation(position, skmesh.transform.rotation);
			twice = true;
		}

		public void BakeFrom(MeshFilter filter, MeshRenderer renderer)
		{
			if (!twice)
			{
				meshFilter.sharedMesh = filter.sharedMesh;
				meshRenderer.sharedMaterials = renderer.sharedMaterials;
			}

			Vector3 position = renderer.transform.position;
			transform.SetPositionAndRotation(position, renderer.transform.rotation);
			twice = true;
		}

		public BakedMesh()
		{
		}
	}
}
