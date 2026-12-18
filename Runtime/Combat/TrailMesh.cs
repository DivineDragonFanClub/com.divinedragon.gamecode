using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Combat
{
	public abstract class TrailMesh : MonoBehaviour
	{
		public Vector3[] PosRoot { get; set; }
		public Vector3[] PosTip { get; set; }
		public float Alpha { get; set; }

		public string NumberOfJoints__ReadOnly;
		private List<Transform> JointsRoot;
		private List<Transform> JointsTip;
		private SkinnedMeshRenderer m_Renderer;
		private Material m_Material;
		private int m_HashColor;
		public bool IsAlive
		{
			get
			{
				return PosRoot != null && PosTip != null;
			}
		}

		protected void Start()
		{
			JointsRoot = new List<Transform>(80);
			JointsTip = new List<Transform>(80);
			foreach (Transform item in transform.GetComponentsInChildren<Transform>())
			{
				char c = item.name[0];
				if (c == 'r')
				{
					JointsRoot.Add(item);
				}
				else if (c == 't')
				{
					JointsTip.Add(item);
				}
			}

			PosRoot = new Vector3[JointsRoot.Count];
			PosTip = new Vector3[JointsTip.Count];
			Alpha = 0f;
			SkinnedMeshRenderer componentInChildren = GetComponentInChildren<SkinnedMeshRenderer>();
			if (!(componentInChildren == null))
			{
				componentInChildren.localBounds = new Bounds(Vector3.zero, Vector3.one * 1000000f);
				Material[] instanceMaterials = App.Ut.GetInstanceMaterials(componentInChildren);
				if (instanceMaterials.Length != 0)
				{
					m_Material = instanceMaterials[0];
				}

				m_HashColor = Shader.PropertyToID("_EnvColor");
				m_Renderer = GetComponentInChildren<SkinnedMeshRenderer>();
			}
		}

		private void OnDestroy()
		{
			if (m_Renderer)
			{
				Material[] materials = m_Renderer.materials;
				if (materials != null)
				{
					for (int i = materials.Length - 1; i >= 0; i--)
					{
						if (materials[i])
						{
							Object.Destroy(materials[i]);
							materials[i] = null;
						}
					}
				}
			}
		}

		protected void LateUpdate()
		{
			Vector3 Zaxis = default(Vector3);
			if (Alpha <= 0f)
			{
				m_Renderer.enabled = false;
				return;
			}

			Vector4 vector = m_Material.GetVector(m_HashColor);
			vector.w = Alpha;
			m_Material.SetVector(m_HashColor, vector);
			m_Renderer.enabled = true;
			Zaxis = Vector3.forward;
			int num = JointsRoot.Count - 1;
			for (int i = 0; i < num; i++)
			{
				Vector3[] posRoot = PosRoot;
				Vector3[] posTip = PosTip;
				Zaxis.y = posRoot[i + 1].y + posTip[i + 1].y - (posRoot[i].y + posTip[i].y);
				Zaxis.x = posRoot[i + 1].x + posTip[i + 1].x - (posRoot[i].x + posTip[i].x);
				Zaxis.z = posRoot[i + 1].z + posTip[i + 1].z - (posRoot[i].z + posTip[i].z);
				SendPosRot(i);
				num = JointsRoot.Count - 1;
			}

			SendPosRot(num);
			void SendPosRot(int index)
			{
				if (Zaxis.sqrMagnitude <= 0.0001)
				{
					JointsRoot[index].transform.position = PosRoot[index];
					JointsTip[index].transform.position = PosTip[index];
				}
				else
				{
					Vector3 forward;
					forward.y = PosTip[index].y - PosRoot[index].y;
					forward.x = PosTip[index].x - PosRoot[index].x;
					forward.z = PosTip[index].z - PosRoot[index].z;
					Quaternion rotation = Quaternion.LookRotation(forward, Zaxis);
					JointsRoot[index].SetPositionAndRotation(PosRoot[index], rotation);
					JointsTip[index].SetPositionAndRotation(PosTip[index], rotation);
				}
			}
		}

		protected TrailMesh()
		{
		}
	}
}
