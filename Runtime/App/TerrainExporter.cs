using UnityEngine;

namespace App
{
	[ExecuteAlways]
	public abstract class TerrainExporter : MonoBehaviour
	{
		[HideInInspector]
		[SerializeField]
		private Vector3 m_TerrainSize;
		[SerializeField]
		[HideInInspector]
		private string m_OriginalTerrainGuid;

		protected TerrainExporter()
		{
		}
	}
}
