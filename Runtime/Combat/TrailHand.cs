using UnityEngine;

namespace Combat
{
	internal struct TrailHand
	{
		public TrailVertexSupplier Supplier;
		public TrailMesh Mesh;
		public Transform RootNode;
		public Transform TipNode;
		public bool IsAlive
		{
			get
			{
				return RootNode && TipNode && Supplier != null && (object)Mesh != null && Mesh.IsAlive;
			}
		}

		public bool SetRootAndTipTransform(Transform t, string rootName, string tipName)
		{
			RootNode = t.FindInChildren(rootName);
			TipNode = t.FindInChildren(tipName);
			return RootNode && TipNode;
		}

		public void Clear()
		{
			Supplier.Clear();
		}

		public void Update(float dt)
		{
			if (IsAlive)
			{
				Vector3 rootPos = RootNode.position;
				Vector3 tipPos = TipNode.position;
				Supplier.Update(dt, in rootPos, in tipPos);
				Supplier.SendToMesh(Mesh.PosRoot, Mesh.PosTip);
				Mesh.Alpha = Supplier.Alpha;
			}
		}
	}
}
