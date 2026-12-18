using UnityEngine;

[ExecuteInEditMode]
public class Wireframe : MonoBehaviour
{
	public Color m_Color;
	public int m_Width;
	public int m_Height;
	public float m_Size;
	public Wireframe()
	{
		m_Width = 16;
		m_Height = 16;
		m_Size = 5f;
	}
}
