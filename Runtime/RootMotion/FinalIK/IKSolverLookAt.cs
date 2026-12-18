using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class IKSolverLookAt : IKSolver
	{
		[Serializable]
		public class LookAtBone : Bone
		{
			public Vector3 baseForwardOffsetEuler;
			public Vector3 forward
			{
				get
				{
					return transform.rotation * axis;
				}
			}

			public LookAtBone()
			{
				axis = -Vector3.right;
				weight = 1f;
				solverRotation = Quaternion.identity;
			}

			public void Initiate(Transform root)
			{
				if (!(transform == null))
				{
					axis = Quaternion.Inverse(transform.rotation) * root.forward;
				}
			}

			public void LookAt(Vector3 direction, float weight)
			{
				Vector3 dir = transform.rotation * axis;
				Quaternion fromTo = Quaternion.FromToRotation(dir, direction);
				Quaternion rotation = transform.rotation;
				transform.rotation = Quaternion.Lerp(rotation, fromTo * rotation, weight);
			}
		}

		public Transform target;
		public LookAtBone[] spine;
		public LookAtBone head;
		public LookAtBone[] eyes;
		public float bodyWeight;
		public float headWeight;
		public float eyesWeight;
		public float clampWeight;
		public float clampWeightHead;
		public float clampWeightEyes;
		public int clampSmoothing;
		public AnimationCurve spineWeightCurve;
		public Vector3 spineTargetOffset;
		protected Vector3[] spineForwards;
		protected Vector3[] headForwards;
		protected Vector3[] eyeForward;
		private bool isDirty;
		protected bool spineIsValid
		{
			get
			{
				if (spine == null)
				{
					return false;
				}

				for (int i = 0; i < spine.Length; i++)
				{
					if (spine[i] == null)
					{
						return false;
					}

					if (spine[i].transform == null)
					{
						return false;
					}
				}

				return true;
			}
		}

		protected bool eyesIsValid
		{
			get
			{
				if (eyes == null)
				{
					return false;
				}

				for (int i = 0; i < eyes.Length; i++)
				{
					if (eyes[i] == null)
					{
						return false;
					}

					if (eyes[i].transform == null)
					{
						return false;
					}
				}

				return true;
			}
		}

		public void SetLookAtWeight(float weight)
		{
			IKPositionWeight = Mathf.Clamp(weight, 0f, 1f);
		}

		public override void StoreDefaultLocalState()
		{
			for (int i = 0; i < spine.Length; i++)
			{
				spine[i].StoreDefaultLocalState();
			}

			for (int i = 0; i < eyes.Length; i++)
			{
				eyes[i].StoreDefaultLocalState();
			}

			if (head != null && head.transform != null)
			{
				head.StoreDefaultLocalState();
			}
		}

		public override void FixTransforms()
		{
			if (!initiated)
				return;
			if (IKPositionWeight > 0f || isDirty)
			{
				for (int i = 0; i < spine.Length; i++)
				{
					spine[i].FixTransform();
				}

				for (int i = 0; i < eyes.Length; i++)
				{
					eyes[i].FixTransform();
				}

				if (head != null && head.transform != null)
				{
					head.FixTransform();
				}

				isDirty = false;
			}
		}

		public override bool IsValid(ref string message)
		{
			if (!spineIsValid)
			{
				message = "IKSolverLookAt spine setup is invalid. Can't initiate solver.";
				return false;
			}

			if (head == null)
			{
				message = "IKSolverLookAt head transform is null. Can't initiate solver.";
				return false;
			}

			if (!eyesIsValid)
			{
				message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
				return false;
			}

			if (spine.Length == 0 && head.transform == null && eyes.Length == 0)
			{
				message = "IKSolverLookAt eyes setup is invalid. Can't initiate solver.";
				return false;
			}

			Transform duplicate = ContainsDuplicateBone(spine);
			if (duplicate != null)
			{
				message = duplicate.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
				return false;
			}

			duplicate = ContainsDuplicateBone(eyes);
			if (duplicate != null)
			{
				message = duplicate.name + " is represented multiple times in a single IK chain. Can't initiate solver.";
				return false;
			}

			return true;
		}

		public override Point[] GetPoints()
{return default;}
		public override Point GetPoint(Transform transform)
		{
			for (int i = 0; i < spine.Length; i++)
			{
				if (spine[i].transform == transform)
				{
					return spine[i];
				}
			}

			for (int i = 0; i < eyes.Length; i++)
			{
				if (eyes[i].transform == transform)
				{
					return eyes[i];
				}
			}

			if (head.transform == transform)
			{
				return head;
			}

			return null;
		}

		protected override void OnInitiate()
		{
			if (firstInitiation || !Application.isPlaying)
			{
				if (spine.Length > 0)
				{
					IKPosition = spine[spine.Length - 1].transform.position + root.forward * 3f;
				}
				else if (head.transform != null)
				{
					IKPosition = head.transform.position + root.forward * 3f;
				}
				else if (eyes.Length > 0 && eyes[0].transform != null)
				{
					IKPosition = eyes[0].transform.position + root.forward * 3f;
				}
			}

			foreach (LookAtBone bone in spine)
			{
				bone.Initiate(root);
			}

			if (head != null)
			{
				head.Initiate(root);
			}

			foreach (LookAtBone bone in eyes)
			{
				bone.Initiate(root);
			}

			if (spineForwards == null || spineForwards.Length != spine.Length)
			{
				spineForwards = new Vector3[spine.Length];
			}

			if (headForwards == null)
			{
				headForwards = new Vector3[1];
			}

			if (eyeForward == null)
			{
				eyeForward = new Vector3[1];
			}
		}

		protected override void OnUpdate()
		{
			if (IKPositionWeight <= 0f)
			{
				return;
			}

			IKPositionWeight = Mathf.Clamp(IKPositionWeight, 0f, 1f);
			if (target != null)
			{
				IKPosition = target.position;
			}

			SolveSpine();
			SolveHead();
			SolveEyes();
		}

		protected void SolveSpine()
		{
			if (bodyWeight <= 0f)
			{
				return;
			}

			if (spine.Length == 0)
			{
				return;
			}

			UnityEngine.Vector3 direction = (IKPosition + spineTargetOffset - spine[spine.Length - 1].transform.position).normalized;
			GetForwards(ref spineForwards, spine[0].forward, direction, spine.Length, clampWeight);
			for (int i = 0; i < spine.Length; i++)
			{
				spine[i].LookAt(spineForwards[i], bodyWeight * IKPositionWeight);
			}
		}

		protected void SolveHead()
		{
			if (headWeight <= 0f)
			{
				return;
			}

			if (head.transform == null)
			{
				return;
			}

			Vector3 baseForward = (spine.Length > 0 && spine[spine.Length - 1].transform != null) ? spine[spine.Length - 1].forward : head.forward;
			Vector3 targetForward = Vector3.Lerp(baseForward, (IKPosition - head.transform.position).normalized, headWeight * IKPositionWeight).normalized;
			GetForwards(ref headForwards, baseForward, targetForward, 1, clampWeightHead);
			head.LookAt(headForwards[0], headWeight * IKPositionWeight);
		}

		protected void SolveEyes()
		{
			if (eyesWeight <= 0f)
				return;
			for (int i = 0; i < eyes.Length; i++)
			{
				Quaternion baseRotation = head.transform != null ? head.transform.rotation : (spine.Length > 0 ? spine[spine.Length - 1].transform.rotation : root.rotation);
				Vector3 baseAxis = head.transform != null ? head.axis : (spine.Length > 0 ? spine[spine.Length - 1].axis : root.forward);
				if (eyes[i].baseForwardOffsetEuler != Vector3.zero)
				{
					baseRotation *= Quaternion.Euler(eyes[i].baseForwardOffsetEuler);
				}

				Vector3 baseForward = baseRotation * baseAxis;
				GetForwards(ref eyeForward, baseForward, (IKPosition - eyes[i].transform.position).normalized, 0, clampWeightEyes);
				eyes[i].LookAt(eyeForward[0], eyesWeight * IKPositionWeight);
			}
		}

		protected Vector3[] GetForwards(ref Vector3[] forwards, Vector3 baseForward, Vector3 targetForward, int bones, float clamp)
		{
			float weight = 1f;
			if (clamp >= 1f || IKPositionWeight <= 0f)
			{
				for (int i = 0; i < forwards.Length; i++)
				{
					forwards[i] = baseForward;
				}

				return forwards;
			}

			float angle = Vector3.Angle(baseForward, targetForward);
			float dot = 1f;
			if (clamp > 0f)
			{
				dot = 1f - angle / 180f;
				weight = Mathf.Clamp(1f - (clamp - dot) / (1f - dot), 0f, 1f);
				dot = Mathf.Clamp(dot / clamp, 0f, 1f);
			}

			for (int i = 0; i < clampSmoothing; i++)
			{
				dot = Mathf.Sin(dot * 3.1415927f * 0.5f);
			}

			if (forwards.Length == 1)
			{
				forwards[0] = Vector3.Slerp(baseForward, targetForward, weight * dot);
			}
			else if (forwards.Length > 0)
			{
				for (int i = 0; i < forwards.Length; i++)
				{
					float curve = spineWeightCurve.Evaluate((1f / (forwards.Length - 1)) * i);
					forwards[i] = Vector3.Slerp(baseForward, targetForward, weight * dot * curve);
				}
			}

			return forwards;
		}

		public IKSolverLookAt()
		{
			spine = new LookAtBone[0];
			head = new LookAtBone();
			eyes = new LookAtBone[0];
			clampWeightHead = 0.5f;
			clampWeightEyes = 0.5f;
			bodyWeight = 0.5f;
			headWeight = 0.5f;
			eyesWeight = 1f;
			clampWeight = 0.5f;
			clampSmoothing = 2;
			spineWeightCurve = new AnimationCurve(new Keyframe(0f, 0.3f), new Keyframe(1f, 1f));
			spineForwards = new Vector3[0];
			headForwards = new Vector3[1];
			eyeForward = new Vector3[1];
			IKPositionWeight = 1f;
			firstInitiation = true;
		}
	}
}
