using UnityEngine;

public class EngageParameters : MonoBehaviour
{
	public float ReferenceHeight;
	public float LowerLimit;
	public float UpperLimit;
	public EngageParameters()
	{
		ReferenceHeight = 1.5f;
		LowerLimit = 1.3f;
		UpperLimit = 1.6f;
	}
}
