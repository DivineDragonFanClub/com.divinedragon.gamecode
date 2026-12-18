using UnityEngine;

namespace Combat
{
	public abstract class PrivateEffectCatalog : ScriptableObject
	{
		public GameObject TrailMeshPrefab;
		public GameObject AppearEffect;
		public GameObject DisappearEffect;
		public GameObject SyncHitEffect;
		public GameObject GuardEffectPrefab;
		public string GuardEffectNodeName;
		protected PrivateEffectCatalog()
		{
		}
	}
}
