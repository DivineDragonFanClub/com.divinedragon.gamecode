using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	public class GrounderFBBIK : Grounder
	{
		[Serializable]
		public class SpineEffector
		{
			public FullBodyBipedEffector effectorType;
			public float horizontalWeight;
			public float verticalWeight;
			public SpineEffector()
			{
				horizontalWeight = 1f;
			}
		}

		public FullBodyBipedIK ik;
		public float spineBend = 2f;
		public float spineSpeed = 3f;
		public SpineEffector[] spine = new SpineEffector[0];
		private Transform[] feet = new Transform[2];
		private Vector3 spineOffset;
		private bool firstSolve;

		protected override void OpenUserManual()
{}
		protected override void OpenScriptReference()
{}
		public override void ResetPosition()
{}
		private void Update()
		{
			firstSolve = true;
			weight = Mathf.Clamp(weight, 0f, 1f);
			if (weight > 0f && !initiated && ik != null && ik.solver.initiated)
			{
				Initiate();
			}
		}

		private void FixedUpdate()
		{
			firstSolve = true;
		}

		private void LateUpdate()
		{
			firstSolve = true;
		}

		private void Initiate()
		{
			ik.solver.leftLegMapping.maintainRotationWeight = 1f;
			ik.solver.rightLegMapping.maintainRotationWeight = 1f;
			feet = new Transform[2];
			feet[0] = ik.solver.leftFootEffector.bone;
			feet[1] = ik.solver.rightFootEffector.bone;
			IKSolverFullBodyBiped fullBodySolver = ik.solver;
			fullBodySolver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(fullBodySolver.OnPreUpdate, new IKSolver.UpdateDelegate(OnSolverUpdate));
			solver.Initiate(ik.references.root, feet);
			initiated = true;
		}

		private void OnSolverUpdate()
		{
			if (!firstSolve)
			{
				return;
			}

			firstSolve = false;
			if (!base.enabled || !(weight > 0f))
			{
				return;
			}

			if (OnPreGrounder != null)
			{
				OnPreGrounder();
			}

			solver.Update();
			Transform pelvis = ik.references.pelvis;
			Vector3 pelvisPosition = pelvis.position;
			Vector3 pelvisOffset = solver.pelvis.IKOffset;
			pelvisPosition.x += pelvisOffset.x * weight;
			pelvisPosition.y += pelvisOffset.y * weight;
			pelvisPosition.z += pelvisOffset.z * weight;
			pelvis.position = pelvisPosition;
			SetLegIK(ik.solver.leftFootEffector, solver.legs[0]);
			SetLegIK(ik.solver.rightFootEffector, solver.legs[1]);
			if (spineBend != 0f)
			{
				spineSpeed = Mathf.Clamp(spineSpeed, 0f, spineSpeed);
				Vector3 spineOffsetTarget = GetSpineOffsetTarget();
				float lerpT = Mathf.Clamp01(Time.deltaTime * spineSpeed);
				spineOffset.x += (spineOffsetTarget.x * weight * spineBend - spineOffset.x) * lerpT;
				spineOffset.y += (spineOffsetTarget.y * weight * spineBend - spineOffset.y) * lerpT;
				spineOffset.z += (spineOffsetTarget.z * weight * spineBend - spineOffset.z) * lerpT;
				Vector3 up = ik.references.root.up;
				float magnitude = spineOffset.magnitude;
				for (int i = 0; i < spine.Length; i++)
				{
					IKEffector effector = ik.solver.GetEffector(spine[i].effectorType);
					SpineEffector spineEffector = spine[i];
					effector.positionOffset.x = effector.positionOffset.x + spineOffset.x * spineEffector.horizontalWeight + up.x * magnitude * spineEffector.verticalWeight;
					effector.positionOffset.y = effector.positionOffset.y + spineOffset.y * spineEffector.horizontalWeight + up.y * magnitude * spineEffector.verticalWeight;
					effector.positionOffset.z = effector.positionOffset.z + spineOffset.z * spineEffector.horizontalWeight + up.z * magnitude * spineEffector.verticalWeight;
				}
			}

			if (OnPostGrounder != null)
			{
				OnPostGrounder();
			}
		}

		private void SetLegIK(IKEffector effector, Grounding.Leg leg)
		{
			effector.positionOffset += (leg.IKPosition - effector.bone.position) * weight;
			effector.bone.rotation = Quaternion.Slerp(Quaternion.identity, leg.rotationOffset, weight) * effector.bone.rotation;
		}

		private void OnDestroy()
		{
			if (initiated && ik != null)
			{
				IKSolverFullBodyBiped fullBodySolver = ik.solver;
				fullBodySolver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(fullBodySolver.OnPreUpdate, new IKSolver.UpdateDelegate(OnSolverUpdate));
			}
		}

		public GrounderFBBIK()
		{
			return;
		}
	}
}
