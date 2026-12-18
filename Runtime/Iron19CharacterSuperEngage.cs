using System.Collections.Generic;
using UnityEngine;

public class Iron19CharacterSuperEngage : MonoBehaviour
{
	public const string EditorPrefsDisable = "Iron19CharacterSuperEngage.DisableSuperEngage";
	private bool m_bInitialized;
	private bool m_Dirty;
	private List<Material> m_ModifiableMaterials;
	private List<Material> m_InstancedMaterials;
	private bool m_isSuperEngage;
	private const string SUPER_ENGAGE_KEYWORD = "_KEY_ENGAGE";
	private const string SUPER_ENGAGE_PROPERTY_NAME = "_Key_Engage";
	private static readonly int m_superEngagePropertyID = Shader.PropertyToID("_Key_Engage");

	private void Start()
	{
		Combat.Character component = GetComponent<Combat.Character>();
		component.CallOnSetupDone(this, delegate
		{
			UpdateMaterials();
		}, delegate
		{
			UpdateShader();
		});
	}

	public void UpdateMaterials(bool isForce = false)
	{
		if (isForce)
		{
			m_bInitialized = false;
		}
		else if (m_bInitialized)
		{
			return;
		}

		m_bInitialized = true;
		OnDestroy();
		m_ModifiableMaterials = new List<Material>();
		m_InstancedMaterials = new List<Material>();
		Renderer[] componentsInChildren = transform.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			Material[] sharedMaterials = renderer.sharedMaterials;
			foreach (Material sharedMaterial in sharedMaterials)
			{
				if (sharedMaterial && sharedMaterial.HasProperty(m_superEngagePropertyID))
				{
					Material[] materials = renderer.materials;
					foreach (Material material in materials)
					{
						m_InstancedMaterials.Add(material);
						if (material && material.HasProperty(m_superEngagePropertyID))
						{
							m_ModifiableMaterials.Add(material);
						}
					}

					break;
				}
			}
		}
	}

	private void OnDestroy()
	{
		if (m_ModifiableMaterials != null)
		{
			m_ModifiableMaterials.Clear();
			m_ModifiableMaterials = null;
		}

		if (m_InstancedMaterials != null)
		{
			for (int num = m_InstancedMaterials.Count - 1; num >= 0; num--)
			{
				if (m_InstancedMaterials[num])
				{
					Object.Destroy(m_InstancedMaterials[num]);
					m_InstancedMaterials[num] = null;
				}
			}

			m_InstancedMaterials.Clear();
			m_InstancedMaterials = null;
		}
	}

	public void SetSuperEngage(bool isSuperEngage)
	{
		m_isSuperEngage = isSuperEngage;
		m_Dirty = true;
	}

	public void UpdateShader()
	{
		if (!m_Dirty)
		{
			return;
		}

		m_Dirty = false;
		foreach (Material modifiableMaterial in m_ModifiableMaterials)
		{
			if (!(modifiableMaterial == null))
			{
				modifiableMaterial.SetInt(m_superEngagePropertyID, m_isSuperEngage ? 1 : 0);
				if (m_isSuperEngage)
				{
					modifiableMaterial.EnableKeyword("_KEY_ENGAGE");
				}
				else
				{
					modifiableMaterial.DisableKeyword("_KEY_ENGAGE");
				}
			}
		}
	}

	public Iron19CharacterSuperEngage()
	{
	}
}
