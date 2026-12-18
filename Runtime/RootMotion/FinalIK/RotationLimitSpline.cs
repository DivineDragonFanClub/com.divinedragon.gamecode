using UnityEngine;

namespace RootMotion.FinalIK
{
	public abstract class RotationLimitSpline : RotationLimit
	{
		public float twistLimit;
		[SerializeField]
		[HideInInspector]
		public AnimationCurve spline;

		// Ghidra fill: RootMotion.FinalIK.RotationLimitSpline$$LimitRotation @ 0x7101ec2db0
		protected override Quaternion LimitRotation(Quaternion rotation)
		{
			Quaternion swing = LimitSwing(rotation);
			return LimitTwist(swing, axis, secondaryAxis, twistLimit);
		}

		// Ghidra fill: RootMotion.FinalIK.RotationLimitSpline$$LimitSwing @ 0x7101ec2e00
		public Quaternion LimitSwing(Quaternion rotation)
		{
			if (axis == Vector3.zero)
			{
				return rotation;
			}

			if (rotation == Quaternion.identity)
			{
				return rotation;
			}

			Vector3 swingAxis = rotation * axis;
			float angle = GetOrthogonalAngle(swingAxis, secondaryAxis, axis);
			float dot = Vector3.Dot(swingAxis, crossAxis);
			if (dot < 0f)
			{
				angle = 180f + (180f - angle);
			}

			float maxAngle = spline.Evaluate(angle);
			Quaternion swingRotation = Quaternion.FromToRotation(axis, swingAxis);
			Quaternion limitedSwingRotation = Quaternion.RotateTowards(Quaternion.identity, swingRotation, maxAngle);
			Quaternion toLimits = Quaternion.FromToRotation(swingAxis, limitedSwingRotation * axis);
			return toLimits * rotation;
		}
	}
}
