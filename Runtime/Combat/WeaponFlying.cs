using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	internal sealed class WeaponFlying : MonoBehaviour
	{
		private Character CP;
		private Rigidbody m_Rigidbody;
		private Vector3 m_PrevPos;
		private const float InitialLife = 10f;
		private float m_TimeToHit;
		private float m_Life;
		private float m_AngularVelocity;
		private GameObject m_TrailGO;
		private bool collided;
		private bool inWater;
		public void Initialize(Character owner, Parabola para, float angularVelocity)
		{
			CP = owner;
			base.tag = "CombatS";
			m_AngularVelocity = angularVelocity;
			m_PrevPos = para.in_StartPos;
			m_TimeToHit = para.out_FlyingTime;
			base.transform.position = para.in_StartPos;
			if (angularVelocity == 0f)
			{
				base.transform.forward = para.out_InitialVelocity;
			}
			else
			{
				base.transform.rotation = CP.transform.rotation * Quaternion.Euler(0f, 0f, -90f);
			}

			m_Rigidbody = base.gameObject.AddComponent<Rigidbody>();
			m_Rigidbody.mass = para.in_Mass;
			m_Rigidbody.useGravity = true;
			m_Rigidbody.isKinematic = false;
			m_Rigidbody.velocity = para.out_InitialVelocity;
			m_Rigidbody.maxAngularVelocity = 50f;
			m_Rigidbody.angularVelocity = base.transform.TransformDirection(new Vector3(0f, m_AngularVelocity, 0f));
			WeaponTossUtility.AddJustFitBoxCollider(base.gameObject, CP.Joint.r_wpn1_loc.gameObject, 0.8f);
			SetupLayer(base.transform);
			m_Life = 10f;
			static void SetupLayer(Transform t)
			{
				Renderer[] componentsInChildren = t.GetComponentsInChildren<Renderer>();
				foreach (Renderer renderer in componentsInChildren)
				{
					if (!renderer.name.StartsWith("ShadowMesh"))
					{
						renderer.gameObject.layer = Layer.Shift.ArrowsBeforeHit;
					}
				}

				Rigidbody[] componentsInChildren2 = t.GetComponentsInChildren<Rigidbody>();
				foreach (Rigidbody rigidbody in componentsInChildren2)
				{
					if (!rigidbody.name.StartsWith("ShadowMesh"))
					{
						rigidbody.gameObject.layer = Layer.Shift.ArrowsAfterHit;
					}
				}
			}
		}

		public void AttachTrailEffect(GameObject effectPrefab, string nodeName)
		{
			Transform transform = base.transform.FindInChildren(nodeName);
			if (transform)
			{
				m_TrailGO = EffectHandle.Create(effectPrefab, transform, false);
				m_TrailGO.transform.localPosition = Vector3.zero;
			}
		}

		public void HitAndDelete()
		{
			FadeoutTrailEffect();
			Object.Destroy(base.gameObject);
		}

		public void Drop()
		{
			FadeoutTrailEffect();
			m_Rigidbody.velocity = Vector3.zero;
			m_Rigidbody.angularVelocity = App.Random.Combat.insideUnitSphere * 25f;
		}

		public void Knockoff(in Vector3 worldHitDir)
		{
			FadeoutTrailEffect();
			m_Rigidbody.velocity = Vector3.zero;
			m_Rigidbody.AddForce(worldHitDir * 8f + App.Random.Combat.insideUnitSphere * 4f, ForceMode.Impulse);
			m_Rigidbody.maxAngularVelocity = 25f;
			m_Rigidbody.angularVelocity = App.Random.Combat.insideUnitSphere * 25f;
		}

		private void FadeoutTrailEffect(bool stopAndClear = false)
		{
			if (!(m_TrailGO == null))
			{
				m_AngularVelocity = 1f;
				m_TrailGO.transform.SetParent(null);
				EffectHandle component = m_TrailGO.GetComponent<EffectHandle>();
				if (component)
				{
					if (stopAndClear)
					{
						component.StopAndClear();
					}
					else
					{
						component.Stop();
					}
				}

				m_TrailGO = null;
			}
		}

		private void Update()
		{
			Vector3 position = base.transform.position;
			if (m_AngularVelocity == 0f)
			{
				float x = position.x - m_PrevPos.x;
				float y = position.y - m_PrevPos.y;
				float z = position.z - m_PrevPos.z;
				if ((double)(x * x + y * y + z * z) > 0.0001)
				{
					Vector3 forward = default(Vector3);
					forward.x = x;
					forward.y = y;
					forward.z = z;
					base.transform.forward = forward;
				}
			}

			m_PrevPos = position;
			m_TimeToHit -= Time.deltaTime;
			m_Life -= Time.deltaTime;
			if (!(m_Life > 0f))
			{
				FadeoutTrailEffect();
				Object.Destroy(base.gameObject);
			}
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (!inWater)
			{
				Vector3 position = base.transform.position;
				App.GroundAttribute groundAttribute = App.Map.GetGroundAttribute(position);
				if (groundAttribute != null && groundAttribute.Particle == "Water")
				{
					Vector3 pos = position.ToXHZ();
					collided = true;
					inWater = true;
					EffectCatalog.Create("Footstep_02_Water", pos);
					EffectCatalog.Create("Footstep_02_Water", pos);
					EffectCatalog.Create("Footstep_02_Water", pos);
					CP.Observable.OnWeaponDropped.OnNext((CP, base.gameObject));
					FadeoutTrailEffect(true);
					Object.Destroy(base.gameObject);
				}
			}

			if (!collided)
			{
				collided = true;
				CP.Observable.OnWeaponDropped.OnNext((CP, base.gameObject));
				FadeoutTrailEffect();
			}
		}

		public WeaponFlying()
		{
		}
	}
}
