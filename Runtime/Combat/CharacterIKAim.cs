using App;
using RootMotion.FinalIK;
using UniRx;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterIKAim : MonoBehaviour
	{
		private Character _cp;
		private AimIK aimIK;
		public Parabola Parabola { get; set; }

		public Vector3 AnimAimDir;
		public Vector3 CurrentAimDir;
		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		private void OnDisable()
		{
			if (aimIK)
			{
				aimIK.enabled = false;
			}
		}

		private void OnEnable()
		{
			if (aimIK)
			{
				aimIK.enabled = true;
			}
		}

		private void Start()
		{
			GetComponent<Character>().CallOnSetupDone(this, MyStart, null, MyLateUpdate);
		}

		private void MyStart()
		{
			ItemData.Kinds weaponKind = CP.Builder.WeaponKind;
			if (weaponKind != ItemData.Kinds.Bow && weaponKind != ItemData.Kinds.Lance)
			{
				return;
			}

			aimIK = GetComponentInChildren<AimIK>();
			if (aimIK == null)
			{
				return;
			}

			Transform clavicle = CP.Joint.l_cla_jnt;
			if (clavicle)
			{
				GameObject aimTransform = new GameObject("AimTransform");
				aimTransform.transform.SetParent(clavicle);
				aimTransform.transform.localPosition = Vector3.zero;
				aimIK.solver.transform = aimTransform.transform;
			}

			CP.Signal.Subject発射.Subscribe(delegate (Character _)
			{
				Aim(0f, 0.2f);
			}).AddTo(gameObject);
		}

		private void MyLateUpdate()
		{
			if (aimIK == null || aimIK.solver.IKPositionWeight <= 0f)
			{
				return;
			}

			if (AnimAimDir.IsNotZero())
			{
				aimIK.solver.transform.forward = AnimAimDir;
			}

			aimIK.solver.IKPosition = aimIK.solver.transform.position + CurrentAimDir;
		}

		public void AimOn()
		{
			if (Parabola != null)
			{
				Vector3 shootDir = CP.PlayingStore.LocalShootDir;
				float scale = 1f / new Vector2(shootDir.x, shootDir.z).magnitude;
				Vector3 velocity = Parabola.out_InitialVelocity;
				CurrentAimDir = velocity.normalized;
				Vector3 flat = new Vector3(velocity.x, 0f, velocity.z).normalized;
				AnimAimDir = new Vector3(flat.x, shootDir.y * scale, flat.z).normalized;
				Aim(1f, 0.33333334f);
				Parabola = null;
			}
		}

		private void AimOff()
		{
			Aim(0f, 0.2f);
		}

		public void Skip()
		{
			Aim(0f, 0f);
			aimIK = null;
		}

		private void Aim(float endWeight, float endTime)
		{
			if (aimIK == null)
			{
				return;
			}

			float startWeight = aimIK.solver.IKPositionWeight;
			if (endTime != 0f)
			{
				CP.ManualTween(endTime, delegate (float progress)
				{
					if (aimIK == null)
					{
						return false;
					}

					float middle = startWeight + (endWeight - startWeight) * 0.5f;
					float remain = 0.5f - (progress + -0.5f);
					aimIK.solver.IKPositionWeight = (progress < 0.5f) ? (startWeight + (middle - startWeight) * (progress * progress * progress) * 8f) : (endWeight + (endWeight - middle) * (remain * remain * remain) * -8f);
					return true;
				}).AddTo(gameObject);
				return;
			}

			aimIK.solver.IKPositionWeight = endWeight;
		}

		public CharacterIKAim()
		{
		}
	}
}
