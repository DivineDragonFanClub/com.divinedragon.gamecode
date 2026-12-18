using App;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Combat
{
	internal sealed class WeaponTossUtility
	{
		public static void Toss(Character CP, float power = 8f, bool skipped = false)
		{
			if (CP.Builder.WeaponKind == ItemData.Kinds.Bow)
			{
				TossMain(CP, CP.Builder.Left, power, skipped);
				TossMain(CP, CP.Builder.Right, power, skipped);
			}
			else if (CP.Builder.WeaponKind != ItemData.Kinds.Fist)
			{
				TossMain(CP, CP.Builder.MainWeapon, power, skipped);
			}

			Transform transform = CP.Joint["l_shld_loc"];
			if ((bool)transform && transform.childCount > 0)
			{
				TossMain(CP, transform.GetChild(0).gameObject, power * 0.75f, skipped);
			}
		}

		private static void TossMain(Character CP, GameObject wep, float power = 8f, bool skipped = false)
		{
			if (wep == null)
			{
				return;
			}

			if (wep.transform.parent == null)
			{
				return;
			}

			if (wep.transform.parent.parent == null)
			{
				return;
			}

			Transform transform = wep.transform;
			transform.localScale = new Vector3(transform.localScale.x / transform.lossyScale.x, transform.localScale.y / transform.lossyScale.y, transform.localScale.z / transform.lossyScale.z);
			GameObject frac = Object.Instantiate(PublicObject.GetAsset<GameObject>("WeaponCollider"));
			if (frac == null)
			{
				return;
			}

			frac.layer = Layer.Shift.ArrowsAfterHit;
			Bounds bounds;
			Component component;
			MeshFilter meshFilter = wep.GetComponentInChildren<MeshFilter>();
			if ((bool)meshFilter && (bool)meshFilter.sharedMesh)
			{
				bounds = meshFilter.sharedMesh.bounds;
				bounds.center = bounds.center + meshFilter.transform.localPosition;
				component = meshFilter;
			}
			else
			{
				SkinnedMeshRenderer skinnedMeshRenderer = wep.GetComponentInChildren<SkinnedMeshRenderer>();
				if (skinnedMeshRenderer == null)
				{
					return;
				}

				if (skinnedMeshRenderer.sharedMesh == null)
				{
					return;
				}

				bounds = skinnedMeshRenderer.sharedMesh.bounds;
				component = skinnedMeshRenderer;
			}

			Transform transform2 = component.transform;
			frac.transform.SetPositionAndRotation(wep.transform.TransformPoint(bounds.center), wep.transform.rotation);
			frac.transform.localScale = new Vector3(bounds.size.x * transform2.localScale.x, bounds.size.y * transform2.localScale.y, bounds.size.z * transform2.localScale.z);
			frac.GetComponent<MeshRenderer>().enabled = false;
			wep.transform.SetParent(frac.transform, true);
			if (skipped)
			{
				FXZ fXZ = CP.Enemy.Dir2D * 1.5f + FXZ.insideUnitCircle * 0.7f;
				Vector3 position3 = frac.transform.position;
				Vector3 position = (position3 + fXZ).ToXHZ();
				float y = App.Random.Combat.GetMinMax(0f, 360f);
				float z = App.Random.Combat.GetMinMax(0f, 360f);
				Quaternion rotation = Quaternion.Euler(0f, y, z);
				position.y += 0.5f;
				frac.transform.SetPositionAndRotation(position, rotation);
			}
			else
			{
				frac.OnCollisionEnterAsObservable().Subscribe(delegate
				{
					CP.Observable.OnWeaponDropped.OnNext((CP, frac));
				});
				Vector3 direction = CP.Enemy.Dir2D;
				Vector3 force = Vector3.Normalize(direction + Vector3.up + Vector3.up);
				Rigidbody rigidbody = frac.GetComponent<Rigidbody>();
				rigidbody.AddForce(force * power, ForceMode.Impulse);
				Vector3 insideUnitSphere = App.Random.Combat.insideUnitSphere;
				float num = power * 0.25f;
				rigidbody.maxAngularVelocity = 25.132742f;
				rigidbody.angularVelocity = new Vector3(num * insideUnitSphere.x * 25.132742f, num * insideUnitSphere.y * 25.132742f, num * insideUnitSphere.z * 25.132742f);
			}
		}

		public static BoxCollider AddJustFitBoxCollider(GameObject go, GameObject meshGO, float scale = 1f)
		{
			MeshFilter componentInChildren = meshGO.GetComponentInChildren<MeshFilter>(true);
			if (componentInChildren == null)
			{
				return null;
			}

			Mesh sharedMesh = componentInChildren.sharedMesh;
			if (sharedMesh == null)
			{
				return null;
			}

			Vector3 size = sharedMesh.bounds.size;
			Vector3 center = sharedMesh.bounds.center;
			BoxCollider component = go.GetComponent<BoxCollider>();
			float x = size.x * scale;
			float y = size.y * scale;
			float z = size.z * scale;
			if (component != null && component.center == center && component.size == new Vector3(x, y, z))
			{
				return component;
			}

			BoxCollider boxCollider = go.AddComponent<BoxCollider>();
			boxCollider.center = center;
			boxCollider.size = new Vector3(x, y, z);
			return boxCollider;
		}

		public static float GetWeaponTipOffset(GameObject meshGO)
		{
			if (meshGO == null)
			{
				return 0f;
			}

			MeshFilter componentInChildren = meshGO.GetComponentInChildren<MeshFilter>();
			if (componentInChildren == null)
			{
				return 0f;
			}

			Mesh sharedMesh = componentInChildren.sharedMesh;
			if (sharedMesh == null)
			{
				return 0f;
			}

			return sharedMesh.bounds.max.z;
		}

		public WeaponTossUtility()
		{
		}
	}
}
