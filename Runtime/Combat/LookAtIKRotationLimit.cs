using RootMotion.FinalIK;
using UnityEngine;

namespace Combat
{
	public abstract class LookAtIKRotationLimit : MonoBehaviour
	{
		private RotationLimit[] limits;
		private void Start()
		{
			LookAtIK component = GetComponent<LookAtIK>();
			if (component == null)
			{
				return;
			}

			limits = GetComponentsInChildren<RotationLimit>();
			if (limits != null && limits.Length != 0)
			{
				component.solver.OnPostUpdate += OnPostUpdate;
				RotationLimit[] array = limits;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].enabled = false;
				}
			}
		}

		private void OnDestroy()
		{
			LookAtIK component = GetComponent<LookAtIK>();
			if (component)
			{
				component.solver.OnPostUpdate -= OnPostUpdate;
			}
		}

		private void OnPostUpdate()
		{
			RotationLimit[] array = limits;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Apply();
			}
		}

		protected LookAtIKRotationLimit()
		{
		}
	}
}
