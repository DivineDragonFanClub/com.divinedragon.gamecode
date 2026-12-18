using UnityEngine;

namespace RootMotion.FinalIK
{
	public abstract class Grounder : MonoBehaviour
	{
		public delegate void GrounderDelegate();
		public float weight;
		public Grounding solver;
		public GrounderDelegate OnPreGrounder;
		public GrounderDelegate OnPostGrounder;
		public bool initiated { get; protected set; }

		public abstract void ResetPosition();
		protected Vector3 GetSpineOffsetTarget()
		{
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < solver.legs.Length; i++)
			{
				zero += GetLegSpineBendVector(solver.legs[i]);
			}

			return zero;
		}

		private Vector3 GetLegSpineBendVector(Grounding.Leg leg)
		{
			Vector3 spineTangent = GetLegSpineTangent(leg);
			float num = (Vector3.Dot(solver.root.forward, spineTangent.normalized) + 1f) * 0.5f;
			float magnitude = (leg.IKPosition - leg.transform.position).magnitude;
			return spineTangent * num * magnitude;
		}

		private Vector3 GetLegSpineTangent(Grounding.Leg leg)
		{
			Vector3 tangent = leg.transform.position - solver.root.position;
			if (solver.rotateSolver && solver.root.up != Vector3.up)
			{
				Vector3 normal = solver.root.up;
				Vector3.OrthoNormalize(ref normal, ref tangent);
			}

			return tangent;
		}

		protected abstract void OpenUserManual();
		protected abstract void OpenScriptReference();
		protected Grounder()
		{
			weight = 1f;
			solver = new Grounding
			{
				maxStep = 0.5f,
				footSpeed = 2.5f,
				footRadius = 0.15f,
				lowerPelvisWeight = 1f,
				prediction = 0.05f,
				footRotationWeight = 1f,
				footRotationSpeed = 7f,
				maxFootRotationAngle = 45f,
				pelvisSpeed = 5f,
				rootSphereCastRadius = 0.1f,
				overstepFallsDown = true,
				quality = Grounding.Quality.Best
			};
		}
	}
}
