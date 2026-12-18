using App;
using UnityEngine;

public class MapUI : SingletonMonoBehaviour<MapUI>
{
	[SerializeField]
	private AnimationCurve m_UpDownCurve;
	[SerializeField]
	private AnimationCurve m_ScaleCurve;
	[SerializeField]
	private float m_CannonIconOffset;
	private float m_Time;

	public AnimationCurve ScaleCurve
	{
		get
		{
			return m_ScaleCurve;
		}
	}

	private void Start()
	{
		m_Time = 0f;
	}

	private void Update()
	{
		m_Time += GameTime.DeltaTime;
	}

	public static Camera GetCamera()
	{
		Camera main = Camera.main;
		if (main != null && main.transform.position != Vector3.zero)
		{
			return main;
		}

		return MapCamera.GetCamera();
	}

	public MapUI()
	{
	}
}
