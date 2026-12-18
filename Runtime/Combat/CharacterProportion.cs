using System;
using UniRx;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	public sealed class CharacterProportion : MonoBehaviour
	{
		public ProportionParameters ProportionParameters;
		private float shadowScaleAll;
		private float shadowScaleLegs;
		private float shadowScaleFeet;
		private CharacterJoint _chrJoint;
		private Character _cp;
		private CharacterJoint CharacterJoint
		{
			get
			{
				if (_chrJoint == null)
				{
					_chrJoint = GetComponent<CharacterJoint>();
				}

				return _chrJoint;
			}
		}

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

		private bool isShadowScaleOne()
		{
			return shadowScaleAll == 1f && shadowScaleLegs == 1f && shadowScaleFeet == 1f;
		}

		private void Start()
		{
			Character cp = CP;
			if (cp == null)
			{
				return;
			}

			CharacterBuilder builder = cp.Builder;
			if (builder == null || builder.Appearance == null || builder.Appearance.AnimSet == null)
			{
				return;
			}

			cp.CallOnSetupDone(delegate
			{
				CharacterSignal signal = cp.Signal;
				if (signal)
				{
					signal.Subject体格標準化.Subscribe(delegate (Character c)
					{
						Swap();
					}).AddToWorldDisposer(base.gameObject);
				}
			});
		}

		public void Reset()
		{
			if (isShadowScaleOne())
			{
				return;
			}

			Swap();
		}

		private void Swap()
		{
			bool changed = sw(ref shadowScaleAll, ref ProportionParameters.ScaleAll);
			changed |= sw(ref shadowScaleLegs, ref ProportionParameters.ScaleLegs);
			changed |= sw(ref shadowScaleFeet, ref ProportionParameters.ScaleFeet);
			if (changed)
			{
				ProportionParameters.Flush();
			}

			static bool sw(ref float A, ref float B)
			{
				float num = A;
				if (num != B)
				{
					A = B;
					B = num;
					return true;
				}

				return false;
			}
		}

		private void LateUpdate()
		{
			CharacterJoint j = CharacterJoint;
			if (j == null)
			{
				return;
			}

			ProportionParameters.Calculate(j);
		}

		public void CommitChanges()
		{
			CharacterJoint j = CharacterJoint;
			if (j == null)
			{
				return;
			}

			ProportionParameters.Calculate(j);
		}

		public CharacterProportion()
		{
			ProportionParameters = new ProportionParameters();
			shadowScaleAll = 1f;
			shadowScaleLegs = 1f;
			shadowScaleFeet = 1f;
		}
	}
}
