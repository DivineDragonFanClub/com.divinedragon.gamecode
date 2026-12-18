using System.Collections.Generic;
using App;
using Combat;
using RootMotion;
using UTJ;
using UniRx;
using UnityEngine;

public class Iron19CharacterFader : MonoBehaviour
{
	private bool m_isInitialized;
	private float m_FadeAlpha = 1f;
	private float m_CameraAlpha = 1f;
	private float m_MergeAlpha = 1f;
	private float m_CameraOutline = 1f;
	private float m_MergeOutline = 1f;
	private int m_TargetLayer;
	private SkinQuality m_SkinQuality;
	private SkinQuality m_PreSkinQuality;
	public float m_Radius = 1f;
	public float m_Distance = 20f;
	public float m_Outline = 10f;
	public float m_EditAlpha = 1f;
	public float m_EditOutline = 1f;
	public bool m_SpringControl;
	public bool m_SolverControl;
	public bool m_ProportionControl;
	public bool m_MouthControl;
	private bool m_AnimatorControl = true;
	private List<Renderer> m_Renderers = new List<Renderer>();
	private List<Material> m_Materials = new List<Material>();
	private List<Material> m_Particles = new List<Material>();
	private List<Animator> m_Animators = new List<Animator>();
	private List<SkinnedMeshRenderer> m_SkinnedMeshRenderers = new List<SkinnedMeshRenderer>();
	private List<ISpringManager> m_SpringManagers = new List<ISpringManager>();
	private List<SolverManager> m_SolverManagers = new List<SolverManager>();
	private List<CharacterProportion> m_Proportions = new List<CharacterProportion>();
	private List<EventCharacterMouthController> m_MouthControllers = new List<EventCharacterMouthController>();
	private List<SkinQualityLodAdjuster> m_SkinQualityLodAdjusters = new List<SkinQualityLodAdjuster>();
	private Character m_Character;
	private int m_OutlineMaterialDisableProp;
	private void Start()
	{
		m_Character = GetComponent<Combat.Character>();
		if (m_Character == null)
		{
			TryInitialize();
			UniRx.DisposableExtensions.AddTo(UniRx.ObservableExtensions.Subscribe(UniRx.Triggers.ObservableTriggerExtensions.LateUpdateAsObservable(this), _ => UpdateAlpha()), gameObject);
		}
		else
		{
			m_Character.CallOnSetupDone(this, () => TryInitialize(), null, UpdateAlpha);
		}

		m_TargetLayer = UnityEngine.LayerMask.NameToLayer("Combat_Character");
		m_OutlineMaterialDisableProp = UnityEngine.Shader.PropertyToID("_DisableOutline");
	}

	private void TryInitialize()
	{
		if (!m_isInitialized)
		{
			foreach (Renderer renderer in transform.GetComponentsInChildren<Renderer>(true))
			{
				if (renderer.enabled)
				{
					m_Renderers.Add(renderer);
					if (!(renderer is ParticleSystemRenderer))
					{
						if (CustomRP.MaterialUtils.Instance.HasDitherProperty(renderer.sharedMaterials))
						{
							foreach (Material material in renderer.materials)
							{
								if (material != null)
								{
									m_Materials.Add(material);
								}
							}
						}
					}
					else
					{
						foreach (Material material in renderer.materials)
						{
							if (material != null)
							{
								m_Particles.Add(material);
							}
						}
					}
				}
			}

			foreach (Animator animator in transform.GetComponentsInChildren<Animator>(true))
			{
				if (animator.enabled)
				{
					m_Animators.Add(animator);
				}
			}

			foreach (ISpringManager springManager in transform.GetComponentsInChildren<ISpringManager>(true))
			{
				if (springManager.enabled)
				{
					m_SpringManagers.Add(springManager);
				}
			}

			foreach (SolverManager solverManager in transform.GetComponentsInChildren<SolverManager>(true))
			{
				if (solverManager.enabled)
				{
					m_SolverManagers.Add(solverManager);
				}
			}

			foreach (CharacterProportion proportion in transform.GetComponentsInChildren<CharacterProportion>(true))
			{
				if (proportion.enabled)
				{
					m_Proportions.Add(proportion);
				}
			}

			foreach (EventCharacterMouthController mouthController in transform.GetComponentsInChildren<EventCharacterMouthController>(true))
			{
				if (mouthController.enabled)
				{
					m_MouthControllers.Add(mouthController);
				}
			}

			foreach (SkinnedMeshRenderer skinnedMeshRenderer in transform.GetComponentsInChildren<SkinnedMeshRenderer>(true))
			{
				if (skinnedMeshRenderer.enabled)
				{
					m_SkinnedMeshRenderers.Add(skinnedMeshRenderer);
					m_SkinQualityLodAdjusters.Add(skinnedMeshRenderer.gameObject.GetComponentInParent<SkinQualityLodAdjuster>());
				}
			}

			m_isInitialized = true;
		}
	}

	private void TryRelease()
	{
		if (m_isInitialized)
		{
			foreach (UnityEngine.Material material in m_Materials)
			{
				if (material != null)
				{
					UnityEngine.Object.Destroy(material);
				}
			}

			foreach (UnityEngine.Material material in m_Particles)
			{
				if (material != null)
				{
					UnityEngine.Object.Destroy(material);
				}
			}

			m_Renderers.Clear();
			m_Materials.Clear();
			m_Particles.Clear();
			m_Animators.Clear();
			m_SkinnedMeshRenderers.Clear();
			m_SpringManagers.Clear();
			m_Proportions.Clear();
			m_MouthControllers.Clear();
			m_SkinQualityLodAdjusters.Clear();
			m_isInitialized = false;
		}
	}

	public void SetFadeAlpha(float alpha)
	{
		m_FadeAlpha = alpha;
	}

	public float GetAlpha()
	{
		return m_MergeAlpha;
	}

	public void DisableAnimatorControl()
	{
		m_AnimatorControl = false;
	}

	private Vector3 GetPivot()
	{
		return transform.position + new UnityEngine.Vector3(0f, m_Radius, 0f);
	}

	private bool IsReject(Camera camera)
	{
		if (camera != null)
		{
			UnityEngine.Vector3 vector = GetPivot() - camera.transform.position;
			UnityEngine.Vector3 forward = camera.transform.forward;
			float sqrMagnitude = vector.sqrMagnitude;
			if (0f < m_Radius && sqrMagnitude < m_Radius * m_Radius)
			{
				return true;
			}

			if (0f < m_Distance)
			{
				float distance = m_Distance;
				if (UnityEngine.Vector3.Dot(forward, vector) < 0f)
				{
					distance = m_Distance * 0.25f;
				}

				if (distance * distance < sqrMagnitude)
				{
					return true;
				}
			}
		}

		return false;
	}

	private bool IsOutline(Camera camera)
	{
		if (camera != null)
		{
			UnityEngine.Vector3 vector = GetPivot() - camera.transform.position;
			UnityEngine.Vector3 forward = camera.transform.forward;
			float sqrMagnitude = vector.sqrMagnitude;
			if (0f < m_Outline)
			{
				float distance = m_Outline;
				if (UnityEngine.Vector3.Dot(forward, vector) < 0f)
				{
					distance = m_Outline * 0.25f;
				}

				if (distance * distance < sqrMagnitude)
				{
					return true;
				}
			}
		}

		return false;
	}

	private bool IsSkinWeights1(Camera camera)
	{
		if (!(camera != null))
		{
			return false;
		}

		UnityEngine.Vector3 vector = GetPivot() - camera.transform.position;
		UnityEngine.Vector3 forward = camera.transform.forward;
		float sqrMagnitude = vector.sqrMagnitude;
		if (0f < CustomRP.Settings.GetSkinQualityLOD1())
		{
			float distance = CustomRP.Settings.GetSkinQualityLOD1();
			if (UnityEngine.Vector3.Dot(forward, vector) < 0f)
			{
				distance = distance * 0.25f;
			}

			if (distance * distance < sqrMagnitude)
			{
				return true;
			}
		}

		return false;
	}

	private bool IsSkinWeights2(Camera camera)
	{
		if (!(camera != null))
		{
			return false;
		}

		UnityEngine.Vector3 vector = GetPivot() - camera.transform.position;
		UnityEngine.Vector3 forward = camera.transform.forward;
		float sqrMagnitude = vector.sqrMagnitude;
		if (0f < CustomRP.Settings.GetSkinQualityLOD2())
		{
			float distance = CustomRP.Settings.GetSkinQualityLOD2();
			if (UnityEngine.Vector3.Dot(forward, vector) < 0f)
			{
				distance = distance * 0.25f;
			}

			if (distance * distance < sqrMagnitude)
			{
				return true;
			}
		}

		return false;
	}

	private void UpdateCameraAlpha(float speed)
	{
		if (gameObject.layer == m_TargetLayer)
		{
			UnityEngine.Camera camera = UnityEngine.Camera.main;
			if (IsReject(camera))
			{
				m_CameraAlpha = UnityEngine.Mathf.Max(m_CameraAlpha - speed, 0f);
				return;
			}
		}

		m_CameraAlpha = UnityEngine.Mathf.Min(m_CameraAlpha + speed, 1f);
	}

	private void UpdateCameraOutline(float speed)
	{
		if (gameObject.layer == m_TargetLayer)
		{
			if (IsOutline(UnityEngine.Camera.main))
			{
				m_CameraOutline = UnityEngine.Mathf.Max(m_CameraOutline - speed, 0f);
				return;
			}
		}

		m_CameraOutline = UnityEngine.Mathf.Min(m_CameraOutline + speed, 1f);
	}

	private void UpdateCameraSkinWeights()
	{
		if (gameObject.layer == m_TargetLayer)
		{
			bool skinWeights1 = IsSkinWeights1(UnityEngine.Camera.main);
			bool skinWeights2 = IsSkinWeights2(UnityEngine.Camera.main);
			if (skinWeights1 && skinWeights2)
			{
				m_SkinQuality = UnityEngine.SkinQuality.Bone2;
				return;
			}

			if (!skinWeights2 && skinWeights1)
			{
				m_SkinQuality = UnityEngine.SkinQuality.Bone4;
				return;
			}

			if (skinWeights1 || skinWeights2)
			{
				return;
			}
		}

		m_SkinQuality = UnityEngine.SkinQuality.Auto;
	}

	private void UpdateEnabled(bool enabled)
	{
		if (m_AnimatorControl)
		{
			for (int i = 0; i < m_Animators.Count; i++)
			{
				if (m_Animators[i])
				{
					m_Animators[i].enabled = enabled;
				}
			}
		}

		for (int i = 0; i < m_Renderers.Count; i++)
		{
			if (m_Renderers[i])
			{
				m_Renderers[i].enabled = enabled;
			}
		}

		if (m_SolverControl)
		{
			for (int i = 0; i < m_SolverManagers.Count; i++)
			{
				m_SolverManagers[i].enabled = enabled;
			}
		}

		if (m_SpringControl)
		{
			for (int i = 0; i < m_SpringManagers.Count; i++)
			{
				if (m_SpringManagers[i])
				{
					m_SpringManagers[i].enabled = enabled;
				}
			}
		}

		if (m_ProportionControl)
		{
			for (int i = 0; i < m_Proportions.Count; i++)
			{
				m_Proportions[i].enabled = enabled;
			}
		}

		if (m_MouthControl)
		{
			for (int i = 0; i < m_MouthControllers.Count; i++)
			{
				m_MouthControllers[i].enabled = enabled;
			}
		}

		if (m_Character != null)
		{
			m_Character.IsVisible = enabled;
		}
	}

	private void SetOutlineEnabled(bool enabled)
	{
		for (int i = 0; i < m_Materials.Count; i++)
		{
			if (m_Materials[i])
			{
				if (m_Materials[i].HasProperty(m_OutlineMaterialDisableProp) && 0f < m_Materials[i].GetFloat(m_OutlineMaterialDisableProp))
				{
					continue;
				}

				if (-1 < m_Materials[i].FindPass("Outline"))
				{
					m_Materials[i].SetShaderPassEnabled("Outline", enabled);
				}
			}
		}
	}

	private void SetOutlineScale(float scale)
	{
		for (int i = 0; i < m_Materials.Count; i++)
		{
			if (m_Materials[i])
			{
				if (m_Materials[i].HasProperty("_OutlineGameScale"))
				{
					m_Materials[i].SetFloat("_OutlineGameScale", scale);
				}
			}
		}
	}

	private void SetSkinQuality(SkinQuality skinQuality)
	{
		if (skinQuality == SkinQuality.Auto)
		{
			for (int i = 0; i < m_SkinnedMeshRenderers.Count; i++)
			{
				SkinnedMeshRenderer renderer = m_SkinnedMeshRenderers[i];
				if (!(renderer == null))
				{
					SkinQualityLodAdjuster adjuster = m_SkinQualityLodAdjusters[i];
					if (!(adjuster != null) || adjuster.quality == SkinQuality.Auto || (int)adjuster.quality > -1)
					{
						renderer.quality = SkinQuality.Auto;
					}
				}
			}
		}
		else
		{
			for (int i = 0; i < m_SkinnedMeshRenderers.Count; i++)
			{
				SkinnedMeshRenderer renderer = m_SkinnedMeshRenderers[i];
				if (!(renderer == null))
				{
					SkinQualityLodAdjuster adjuster = m_SkinQualityLodAdjusters[i];
					SkinQuality quality = skinQuality;
					if (adjuster != null)
					{
						quality = adjuster.quality;
						if (quality != SkinQuality.Auto && quality < skinQuality)
						{
							continue;
						}
					}

					renderer.quality = quality;
				}
			}
		}
	}

	private void OnDestroy()
	{
		TryRelease();
	}

	private void UpdateAlpha()
	{
		TryInitialize();
		float speed = 1f;
		if (!App.Fade.IsFadeOut())
		{
			speed = 0.1f;
		}

		UpdateCameraAlpha(speed);
		UpdateCameraOutline(speed);
		if (CustomRP.Settings.IsSkinQualityLODEnabled())
		{
			UpdateCameraSkinWeights();
		}
		else
		{
			m_SkinQuality = UnityEngine.SkinQuality.Auto;
		}

		float alpha = m_FadeAlpha * m_CameraAlpha * m_EditAlpha;
		if (alpha != m_MergeAlpha)
		{
			if (1f <= alpha)
			{
				CustomRP.MaterialUtils.Instance.DisableDitherAlpha(m_Materials);
			}
			else
			{
				CustomRP.MaterialUtils.Instance.EnableDitherAlpha(m_Materials);
			}

			CustomRP.MaterialUtils.Instance.SetDitherAlphaValue(m_Materials, alpha);
			CustomRP.MaterialUtils.Instance.SetParticleAlpha(m_Particles, alpha);
			UpdateEnabled(0f < alpha);
			m_MergeAlpha = alpha;
		}

		float outline = m_CameraOutline * m_EditOutline;
		if (outline != m_MergeOutline)
		{
			SetOutlineScale(outline);
			SetOutlineEnabled(0f < outline);
			m_MergeOutline = outline;
		}

		if (m_PreSkinQuality != m_SkinQuality)
		{
			SetSkinQuality(m_SkinQuality);
			m_PreSkinQuality = m_SkinQuality;
		}
	}

	public Iron19CharacterFader()
	{
		m_Radius = 1f;
		m_Distance = 20f;
		m_FadeAlpha = 1f;
		m_CameraAlpha = 1f;
		m_MergeAlpha = 1f;
		m_CameraOutline = 1f;
		m_Outline = 10f;
		m_EditAlpha = 1f;
		m_MergeOutline = 1f;
		m_EditOutline = 1f;
		m_AnimatorControl = true;
		m_Renderers = new System.Collections.Generic.List<UnityEngine.Renderer>();
		m_Materials = new System.Collections.Generic.List<UnityEngine.Material>();
		m_Particles = new System.Collections.Generic.List<UnityEngine.Material>();
		m_Animators = new System.Collections.Generic.List<UnityEngine.Animator>();
		m_SkinnedMeshRenderers = new System.Collections.Generic.List<UnityEngine.SkinnedMeshRenderer>();
		m_SpringManagers = new System.Collections.Generic.List<UTJ.ISpringManager>();
		m_SolverManagers = new System.Collections.Generic.List<RootMotion.SolverManager>();
		m_Proportions = new System.Collections.Generic.List<Combat.CharacterProportion>();
		m_MouthControllers = new System.Collections.Generic.List<App.EventCharacterMouthController>();
		m_SkinQualityLodAdjusters = new System.Collections.Generic.List<App.SkinQualityLodAdjuster>();
	}
}
