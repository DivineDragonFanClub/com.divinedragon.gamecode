using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public abstract class IKSolver
	{
		[Serializable]
		public class Point
		{
			public Transform transform;
			public float weight;
			public Vector3 solverPosition;
			public Quaternion solverRotation;
			public Vector3 defaultLocalPosition;
			public Quaternion defaultLocalRotation;
			public void StoreDefaultLocalState()
			{
				defaultLocalPosition = transform.localPosition;
				defaultLocalRotation = transform.localRotation;
			}

			public void FixTransform()
			{
				if (transform.localPosition != defaultLocalPosition)
				{
					transform.localPosition = defaultLocalPosition;
				}

				if (transform.localRotation != defaultLocalRotation)
				{
					transform.localRotation = defaultLocalRotation;
				}
			}

			public Point()
			{
				weight = 1f;
				solverRotation = Quaternion.identity;
			}
		}

		[Serializable]
		public class Bone : Point
		{
			public float length;
			public float sqrMag;
			public Vector3 axis;
			private RotationLimit _rotationLimit;
			private bool isLimited;
			public RotationLimit rotationLimit
			{
				get
				{
					if (!isLimited)
					{
						return null;
					}

					if (_rotationLimit == null)
					{
						_rotationLimit = transform.GetComponent<RotationLimit>();
					}

					isLimited = _rotationLimit != null;
					return _rotationLimit;
				}

				set
				{
					_rotationLimit = value;
					isLimited = value != null;
				}
			}

			public Bone()
			{
				axis = -Vector3.right;
				isLimited = true;
			}
		}

		[Serializable]
		public class Node : Point
		{
			public float length;
			public float effectorPositionWeight;
			public float effectorRotationWeight;
			public Vector3 offset;
			public Node()
			{
				;
			}
		}

		public delegate void UpdateDelegate();
		public delegate void IterationDelegate(int i);
		[HideInInspector]
		public bool executedInEditor;
		[HideInInspector]
		public Vector3 IKPosition;
		public float IKPositionWeight;
		public bool initiated { get; private set; }

		public UpdateDelegate OnPreInitiate;
		public UpdateDelegate OnPostInitiate;
		public UpdateDelegate OnPreUpdate;
		public UpdateDelegate OnPostUpdate;
		protected bool firstInitiation;
		[SerializeField]
		[HideInInspector]
		protected Transform root;

		public abstract bool IsValid(ref string message);
		public void Initiate(Transform root)
		{
			if (executedInEditor)
			{
				return;
			}

			if (OnPreInitiate != null)
			{
				OnPreInitiate();
			}

			if (root == null)
			{
			}

			this.root = root;
			initiated = false;
			string message = string.Empty;
			if (!IsValid(ref message))
			{
				Warning.Log(message, root);
				return;
			}

			OnInitiate();
			StoreDefaultLocalState();
			initiated = true;
			firstInitiation = false;
			if (OnPostInitiate != null)
			{
				OnPostInitiate();
			}
		}

		public void Update()
		{
			if (OnPreUpdate != null)
			{
				OnPreUpdate();
			}

			if (firstInitiation)
			{
				Initiate(root);
			}

			if (initiated)
			{
				OnUpdate();
				if (OnPostUpdate != null)
				{
					OnPostUpdate();
				}
			}
		}

		public abstract Point[] GetPoints();
		public abstract Point GetPoint(Transform transform);
		public abstract void FixTransforms();
		public abstract void StoreDefaultLocalState();
		protected abstract void OnInitiate();
		protected abstract void OnUpdate();

		public static Transform ContainsDuplicateBone(Bone[] bones)
		{
			for (int i = 0; i < bones.Length; i++)
			{
				for (int j = 0; j < bones.Length; j++)
				{
					if (i != j && bones[i].transform == bones[j].transform)
					{
						return bones[i].transform;
					}
				}
			}

			return null;
		}

		public static bool HierarchyIsValid(Bone[] bones)
		{
			for (int i = 1; i < bones.Length; i++)
			{
				if (!Hierarchy.IsAncestor(bones[i].transform, bones[i - 1].transform))
				{
					return false;
				}
			}

			return true;
		}

		protected IKSolver()
		{
			IKPositionWeight = 1f;
			firstInitiation = true;
		}
	}
}
