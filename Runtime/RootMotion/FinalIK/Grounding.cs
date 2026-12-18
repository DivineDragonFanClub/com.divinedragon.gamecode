using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	[Serializable]
	public class Grounding
	{
		[Serializable]
		public enum Quality
		{
			Fastest,
			Simple,
			Best
		}

		public class Leg
		{
			public bool isGrounded { get; private set; }
			public Vector3 IKPosition { get; private set; }

			public Quaternion rotationOffset;
			public bool initiated { get; private set; }
			public float heightFromGround { get; private set; }
			public Vector3 velocity { get; private set; }
			public Transform transform { get; private set; }
			public float IKOffset { get; private set; }

			public bool invertFootCenter;
			public RaycastHit heelHit { get; private set; }
			public RaycastHit capsuleHit { get; private set; }

			private Grounding grounding;
			private double lastTime;
			private double deltaTime;
			private Vector3 lastPosition;
			private Quaternion toHitNormal;
			private Quaternion r;
			private Vector3 up;
			private bool doOverrideFootPosition;
			private Vector3 overrideFootPosition;
			private Vector3 transformPosition;

			public void Initiate(Grounding grounding, Transform transform)
			{
				initiated = false;
				this.grounding = grounding;
				this.transform = transform;
				up = Vector3.up;
				IKPosition = transform.position;
				rotationOffset = Quaternion.identity;
				initiated = true;
				lastPosition = this.transform.position;
				lastTime = Time.timeAsDouble;
			}

			public void Process()
			{
				if (!initiated)
					return;
				if (grounding.maxStep <= 0f)
					return;
				transformPosition = doOverrideFootPosition ? overrideFootPosition : transform.position;
				doOverrideFootPosition = false;
				deltaTime = Time.timeAsDouble - lastTime;
				lastTime = Time.timeAsDouble;
				if (deltaTime == 0.0)
					return;
				up = grounding.up;
				heightFromGround = float.PositiveInfinity;
				velocity = (transformPosition - lastPosition) / (float)deltaTime;
				lastPosition = transformPosition;
				Vector3 prediction = velocity * grounding.prediction;
				if (grounding.footRadius <= 0f)
					grounding.quality = Grounding.Quality.Fastest;
				isGrounded = false;
				switch (grounding.quality)
				{
					case Grounding.Quality.Best:
						heelHit = GetRaycastHit(invertFootCenter ? -grounding.GetFootCenterOffset() : Vector3.zero);
						capsuleHit = GetCapsuleHit(prediction);
						if (heelHit.collider != null || capsuleHit.collider != null)
							isGrounded = true;
						SetFootToPlane(capsuleHit.normal, capsuleHit.point, heelHit.point);
						break;
					case Grounding.Quality.Simple:
						heelHit = GetRaycastHit(Vector3.zero);
						Vector3 f = grounding.GetFootCenterOffset();
						if (invertFootCenter)
							f = -f;
						RaycastHit heelHit2 = GetRaycastHit(prediction + f);
						Vector3 right = grounding.root.right * grounding.footRadius * 0.5f;
						RaycastHit heelHit3 = GetRaycastHit(right);
						if (heelHit.collider != null || heelHit2.collider != null || heelHit3.collider != null)
							isGrounded = true;
						Vector3 planeNormal = Vector3.Cross(heelHit2.point - heelHit.point, heelHit3.point - heelHit.point).normalized;
						if (Vector3.Dot(planeNormal, up) < 0f)
							planeNormal = -planeNormal;
						SetFootToPlane(planeNormal, heelHit.point, heelHit.point);
						break;
					case Grounding.Quality.Fastest:
						RaycastHit hit = GetRaycastHit(prediction);
						SetFootToPoint(hit.normal, hit.point);
						if (hit.collider != null)
							isGrounded = true;
						break;
				}

				float offsetTarget = Mathf.Clamp(heightFromGround, -grounding.maxStep, grounding.maxStep);
				if (!grounding.rootGrounded)
					offsetTarget = 0f;
				IKOffset = Interp.LerpValue(IKOffset, offsetTarget, grounding.footSpeed, grounding.footSpeed);
				IKOffset = Mathf.Lerp(IKOffset, offsetTarget, grounding.footSpeed * (float)deltaTime);
				float legHeight = grounding.GetVerticalOffset(transformPosition, grounding.root.position);
				float currentMaxOffset = Mathf.Clamp(grounding.maxStep - legHeight, 0f, grounding.maxStep);
				IKOffset = Mathf.Clamp(IKOffset, -currentMaxOffset, IKOffset);
				r = Quaternion.Slerp(r, GetRotationOffsetTarget(), grounding.footRotationSpeed * (float)deltaTime);
				IKPosition = transformPosition - up * IKOffset;
				float footRotationWeight = grounding.footRotationWeight;
				rotationOffset = r;
				if (footRotationWeight < 1f)
				{
					rotationOffset = Quaternion.Slerp(Quaternion.identity, r, footRotationWeight);
				}
			}

			private RaycastHit GetCapsuleHit(Vector3 offsetFromHeel)
			{
				RaycastHit hit = new RaycastHit();
				Vector3 footCenter = grounding.GetFootCenterOffset();
				if (invertFootCenter)
				{
					footCenter = -footCenter;
				}

				Vector3 offset = transformPosition + footCenter;
				Vector3 point;
				if (grounding.overstepFallsDown)
				{
					point = offset - up * grounding.maxStep;
				}
				else
				{
					point = new Vector3(offset.x, grounding.root.position.y, offset.z);
				}

				hit.point = point;
				hit.normal = up;
				float step = grounding.maxStep;
				Vector3 point1 = offset + up * step;
				Vector3 point2 = point1 + offsetFromHeel;
				if (Physics.CapsuleCast(point1, point2, grounding.footRadius, -up, out hit, step + step, grounding.layers, QueryTriggerInteraction.Ignore))
				{
					if (float.IsNaN(hit.point.x))
					{
						hit.point = offset - up * grounding.maxStep * 2f;
						hit.normal = up;
					}
				}

				if (hit.point == Vector3.zero && hit.normal == Vector3.zero)
				{
					if (grounding.overstepFallsDown)
					{
						offset -= up * grounding.maxStep;
					}
					else
					{
						offset.y = grounding.root.position.y;
					}

					hit.point = offset;
				}

				return hit;
			}

			private RaycastHit GetRaycastHit(Vector3 offsetFromHeel)
			{
				RaycastHit hit = new RaycastHit();
				Vector3 origin = transformPosition + offsetFromHeel;
				if (grounding.overstepFallsDown)
				{
					origin -= up * grounding.maxStep;
				}
				else
				{
					origin.y = grounding.root.position.y;
				}

				hit.point = origin;
				hit.normal = up;
				if (grounding.maxStep > 0f)
				{
					origin = transformPosition + offsetFromHeel + up * grounding.maxStep;
					Physics.Raycast(origin, -up, out hit, grounding.maxStep * 2f, grounding.layers, QueryTriggerInteraction.Ignore);
					if (hit.point == Vector3.zero && hit.normal == Vector3.zero)
					{
						if (grounding.overstepFallsDown)
						{
							origin = transformPosition + offsetFromHeel - up * grounding.maxStep;
						}
						else
						{
							origin = transformPosition + offsetFromHeel;
							origin.y = grounding.root.position.y;
						}

						hit.point = origin;
					}
				}

				return hit;
			}

			private void SetFootToPoint(Vector3 normal, Vector3 point)
			{
				Vector3 currentUp = up;
				if (grounding.quality != Grounding.Quality.Best)
				{
					normal = Vector3.RotateTowards(up, normal, grounding.maxFootRotationAngle * 0.017453292f, (float)deltaTime);
				}

				toHitNormal = Quaternion.FromToRotation(currentUp, normal);
				float offset = grounding.GetVerticalOffset(transformPosition, point);
				Vector3 p2 = grounding.root.position - up * grounding.heightOffset;
				float groundOffset = grounding.GetVerticalOffset(transformPosition, p2);
				heightFromGround = offset - groundOffset;
			}

			private void SetFootToPlane(Vector3 planeNormal, Vector3 planePoint, Vector3 heelHitPoint)
			{
				Vector3 up = this.up;
				if (grounding.quality != Grounding.Quality.Best)
				{
					planeNormal = Vector3.RotateTowards(up, planeNormal, grounding.maxFootRotationAngle * 0.017453292f, (float)deltaTime);
				}

				toHitNormal = Quaternion.FromToRotation(up, planeNormal);
				float offset = grounding.GetVerticalOffset(transformPosition, V3Tools.LineToPlane(transformPosition + up * grounding.maxStep, -up, planeNormal, planePoint)) - grounding.GetVerticalOffset(transformPosition, grounding.root.position - up * grounding.heightOffset);
				heightFromGround = offset;
				float heelOffset = grounding.GetVerticalOffset(transformPosition, heelHitPoint) - grounding.GetVerticalOffset(transformPosition, grounding.root.position - up * grounding.heightOffset);
				heightFromGround = Mathf.Clamp(heightFromGround, float.NegativeInfinity, heelOffset);
			}

			private Quaternion GetRotationOffsetTarget()
			{
				if (grounding.maxFootRotationAngle <= 0f)
				{
					return Quaternion.identity;
				}

				if (grounding.maxFootRotationAngle >= 180f)
				{
					return toHitNormal;
				}

				return Quaternion.RotateTowards(Quaternion.identity, toHitNormal, grounding.maxFootRotationAngle);
			}

			public Leg()
			{
				rotationOffset = Quaternion.identity;
				up = Vector3.up;
			}
		}

		public class Pelvis
		{
			public Vector3 IKOffset { get; private set; }
			public float heightOffset { get; private set; }

			private Grounding grounding;
			private Vector3 lastRootPosition;
			private float damperF;
			private bool initiated;
			private double lastTime;
			public void Initiate(Grounding grounding)
			{
				this.grounding = grounding;
				initiated = true;
				lastRootPosition = this.grounding.root.transform.position;
				lastTime = Time.timeAsDouble;
			}

			public void Process(float lowestOffset, float highestOffset, bool isGrounded)
			{
				if (initiated)
				{
					double deltaTime = Time.timeAsDouble - lastTime;
					lastTime = Time.timeAsDouble;
					if (0.0 < deltaTime)
					{
						float target = lowestOffset + highestOffset;
						if (!grounding.rootGrounded)
						{
							target = 0f;
						}

						heightOffset = Mathf.Lerp(heightOffset, target, grounding.pelvisSpeed * (float)deltaTime);
						Vector3 deltaPosition = grounding.root.position - lastRootPosition;
						lastRootPosition = grounding.root.position;
						damperF = Interp.LerpValue(damperF, isGrounded ? 1f : 0f, 1f, 10f);
						heightOffset -= grounding.GetVerticalOffset(deltaPosition, Vector3.zero) * grounding.pelvisDamper * damperF;
						IKOffset = grounding.up * heightOffset;
					}
				}
			}

			public Pelvis()
			{
			}
		}

		public LayerMask layers;
		public float maxStep;
		public float heightOffset;
		public float footSpeed;
		public float footRadius;
		[HideInInspector]
		public float footCenterOffset;
		public float prediction;
		public float footRotationWeight;
		public float footRotationSpeed;
		public float maxFootRotationAngle;
		public bool rotateSolver;
		public float pelvisSpeed;
		public float pelvisDamper;
		public float lowerPelvisWeight;
		public float liftPelvisWeight;
		public float rootSphereCastRadius;
		public bool overstepFallsDown;
		public Quality quality;
		public Leg[] legs { get; private set; }
		public Pelvis pelvis { get; private set; }
		public bool isGrounded { get; private set; }
		public Transform root { get; private set; }
		public RaycastHit rootHit { get; private set; }

		private bool initiated;
		public bool rootGrounded
		{
			get
			{
				return rootHit.distance < maxStep * 2f;
			}
		}

		public Vector3 up
		{
			get
			{
				if (rotateSolver)
				{
					if (!(root.up == Vector3.up))
					{
						return root.up;
					}
				}

				return Vector3.up;
			}
		}

		public RaycastHit GetRootHit(float maxDistanceMlp = 10f)
		{
			RaycastHit hit = new RaycastHit();
			Vector3 up = this.up;
			Vector3 point = Vector3.zero;
			foreach (Leg leg in legs)
			{
				point += leg.transform.position;
			}

			point /= legs.Length;
			hit.point = point - up * maxStep * 10f;
			hit.distance = (maxDistanceMlp + 1f) * maxStep;
			if (maxStep > 0f)
			{
				Vector3 origin = point + up * maxStep;
				if (quality == Quality.Best)
				{
					Physics.SphereCast(origin, rootSphereCastRadius, -this.up, out hit, (maxDistanceMlp + 1f) * maxStep, layers, QueryTriggerInteraction.Ignore);
				}
				else
				{
					Physics.Raycast(origin, -up, out hit, (maxDistanceMlp + 1f) * maxStep, layers, QueryTriggerInteraction.Ignore);
				}
			}

			return hit;
		}

		public bool IsValid(ref string errorMessage)
		{
			if (root == null)
			{
				errorMessage = "Root transform is null. Can't initiate Grounding.";
			}
			else if (legs == null)
			{
				errorMessage = "Grounding legs is null. Can't initiate Grounding.";
			}
			else if (pelvis == null)
			{
				errorMessage = "Grounding pelvis is null. Can't initiate Grounding.";
			}
			else
			{
				if (legs.Length != 0)
				{
					return true;
				}

				errorMessage = "Grounding has 0 legs. Can't initiate Grounding.";
			}

			return false;
		}

		public void Initiate(Transform root, Transform[] feet)
		{
			this.root = root;
			initiated = false;
			rootHit = new RaycastHit();
			if (legs == null)
			{
				legs = new Leg[feet.Length];
			}

			if (legs.Length != feet.Length)
			{
				legs = new Leg[feet.Length];
			}

			for (int i = 0; i < feet.Length; i++)
			{
				if (legs[i] == null)
				{
					legs[i] = new Leg();
				}
			}

			if (pelvis == null)
			{
				pelvis = new Pelvis();
			}

			string error = string.Empty;
			if (IsValid(ref error))
			{
				if (Application.isPlaying)
				{
					for (int i = 0; i < feet.Length; i++)
					{
						legs[i].Initiate(this, feet[i]);
					}

					pelvis.Initiate(this);
					initiated = true;
				}
			}
			else
			{
				Warning.Log(error, root, false);
			}
		}

		public void Update()
		{
			if (!initiated)
			{
				return;
			}

			if ((int)layers == 0)
			{
				Warning.Log("Grounding layers are set to nothing. Please add a ground layer.", root, false);
			}

			maxStep = UnityEngine.Mathf.Clamp(maxStep, 0f, maxStep);
			footRadius = UnityEngine.Mathf.Clamp(footRadius, 0.0001f, maxStep);
			pelvisDamper = UnityEngine.Mathf.Clamp(pelvisDamper, 0f, 1f);
			rootSphereCastRadius = UnityEngine.Mathf.Clamp(rootSphereCastRadius, 0.0001f, rootSphereCastRadius);
			maxFootRotationAngle = UnityEngine.Mathf.Clamp(maxFootRotationAngle, 0f, 90f);
			prediction = UnityEngine.Mathf.Clamp(prediction, 0f, prediction);
			footSpeed = UnityEngine.Mathf.Clamp(footSpeed, 0f, footSpeed);
			rootHit = GetRootHit(10f);
			isGrounded = false;
			float maxOffset = float.NegativeInfinity;
			float minOffset = float.PositiveInfinity;
			foreach (Leg leg in legs)
			{
				leg.Process();
				if (leg.IKOffset > maxOffset)
				{
					maxOffset = leg.IKOffset;
				}

				if (leg.IKOffset < minOffset)
				{
					minOffset = leg.IKOffset;
				}

				if (leg.isGrounded)
				{
					isGrounded = true;
				}
			}

			maxOffset = UnityEngine.Mathf.Max(maxOffset, 0f);
			minOffset = UnityEngine.Mathf.Min(minOffset, 0f);
			pelvis.Process(lowerPelvisWeight * -maxOffset, liftPelvisWeight * -minOffset, isGrounded);
		}

		public float GetVerticalOffset(Vector3 p1, Vector3 p2)
		{
			if (rotateSolver)
			{
				if (!(root.up == Vector3.up))
				{
					Quaternion inverse = Quaternion.Inverse(root.rotation);
					return (inverse * (p1 - p2)).y;
				}
			}

			return p1.y - p2.y;
		}

		public Vector3 GetFootCenterOffset()
		{
			Vector3 forward = root.forward;
			float radius = footRadius;
			Vector3 forward2 = root.forward;
			float offset = footCenterOffset;
			return new Vector3(forward.x * radius + forward2.x * offset, forward.y * radius + forward2.y * offset, forward.z * radius + forward2.z * offset);
		}

		public Grounding()
		{
			maxStep = 0.5f;
			footSpeed = 2.5f;
			footRadius = 0.15f;
			prediction = 0.05f;
			footRotationWeight = 1f;
			footRotationSpeed = 7f;
			maxFootRotationAngle = 45f;
			pelvisSpeed = 5f;
			lowerPelvisWeight = 1f;
			rootSphereCastRadius = 0.1f;
			overstepFallsDown = true;
			quality = Quality.Best;
		}
	}
}
