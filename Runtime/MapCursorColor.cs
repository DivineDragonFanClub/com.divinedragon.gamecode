using UnityEngine;

public class MapCursorColor : MonoBehaviour
{
	private Material m_Material;
	private int m_AlphaPropertyID;
	private int m_ColorPropertyID;
	private void Start()
	{
		m_Material = GetComponent<Renderer>().material;
		m_AlphaPropertyID = Shader.PropertyToID("_BmapAlpha");
		m_ColorPropertyID = Shader.PropertyToID("_EmissionColor");
	}

	private void Update()
	{
		m_Material.SetFloat(m_AlphaPropertyID, CustomRP.Settings.GetCustomAlpha(CustomRP.Settings.CustomAlphaType.MapUI));
	}

	public MapCursorColor()
	{
	}
}
