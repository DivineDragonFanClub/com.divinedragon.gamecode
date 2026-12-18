using System.Runtime.InteropServices;
using UnityEngine;

namespace Combat
{
	public static class SignalArgsReaderWriter_Hit
	{
		public static bool HitIsDummy(this AnimationEvent ev)
		{
			if (ev != null)
			{
				return Bit.Get(ev.intParameter, 1, 28) != 0;
			}

			return false;
		}

		public static SlashType HitSlashType(this AnimationEvent ev, [Optional] Character CP)
		{
			if (ev == null && CP)
			{
				if (CP.WeaponStyle == WeaponStyle.Shoot)
				{
					return SlashType.Sting;
				}

				return SlashType.Magic;
			}

			return (SlashType)Bit.Get(ev.intParameter, 2, 24);
		}

		public static Vector3 HitSlashDir(this AnimationEvent ev)
		{
			if (ev != null)
			{
				return IntVec3.Decode(ev.intParameter);
			}

			return Vector3.forward;
		}

		public static float HitstopScaleAsFloat(this AnimationEvent ev)
		{
			if (ev != null)
			{
				switch (Bit.Get(ev.intParameter, 2, 21))
				{
					case 1:
						return 0.5f;
					case 2:
						return 0.25f;
					case 3:
						return 0f;
				}
			}

			return 1f;
		}
	}
}
