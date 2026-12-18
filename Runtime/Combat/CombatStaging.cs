using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CombatStaging : MonoBehaviour
	{
		public void Attach(int side, Character chr)
		{
			chr.name = Side.ToName(side);
			chr.transform.SetParent(transform);
		}

		public CombatStaging()
		{
		}
	}
}
