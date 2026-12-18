using UnityEngine;

public class FadeRender : MonoBehaviour
{
	public GameObject[] m_Layers;
	private void Start()
	{
		m_Layers = new GameObject[4];
		for (int i = 0; i < 4; i++)
		{
			m_Layers[i] = new GameObject("FadeLayer", typeof(UnityEngine.UI.Image));
			m_Layers[i].transform.SetParent(base.gameObject.transform, false);
			Vector2 size;
			size.x = 1920f;
			size.y = 1080f;
			m_Layers[i].GetComponent<UnityEngine.UI.Image>().rectTransform.sizeDelta = size;
			m_Layers[i].GetComponent<UnityEngine.UI.Image>().color = new Color(0f, 0f, 0f, 0f);
			m_Layers[i].GetComponent<UnityEngine.UI.Image>().enabled = false;
			m_Layers[i].GetComponent<UnityEngine.UI.Image>().maskable = false;
			m_Layers[i].GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
		}
	}

	private void LateUpdate()
	{
		Color color = App.Fade.GetImageColor((App.Fade.Layer)0);
		m_Layers[0].GetComponent<UnityEngine.UI.Image>().color = color;
		m_Layers[0].GetComponent<UnityEngine.UI.Image>().enabled = color.a != 0f;
		color = App.Fade.GetImageColor((App.Fade.Layer)1);
		m_Layers[1].GetComponent<UnityEngine.UI.Image>().color = color;
		m_Layers[1].GetComponent<UnityEngine.UI.Image>().enabled = color.a != 0f;
		color = App.Fade.GetImageColor((App.Fade.Layer)2);
		m_Layers[2].GetComponent<UnityEngine.UI.Image>().color = color;
		m_Layers[2].GetComponent<UnityEngine.UI.Image>().enabled = color.a != 0f;
		color = App.Fade.GetImageColor((App.Fade.Layer)3);
		m_Layers[3].GetComponent<UnityEngine.UI.Image>().color = color;
		m_Layers[3].GetComponent<UnityEngine.UI.Image>().enabled = color.a != 0f;
	}

	public FadeRender()
	{
	}
}
