using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace App
{
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public abstract class MapObject : MonoBehaviour
	{
		public enum Kinds
		{
			無し,
			屋根,
			扉,
			宝箱,
			村,
			遠景,
			可動,
			吊橋,
			砲台,
			松明,
			破壊,
			地面,
			復帰
		}

		public enum Actions
		{
			None,
			Idle,
			Done
		}

		public enum Lods
		{
			切替早,
			切替中,
			切替遅,
			切替早_Cull
		}

		public enum LightmapScales
		{
			通常,
			なし,
			遠景x0125,
			縮小x05,
			拡大x2,
			極大x4
		}

		public enum BakeTypes
		{
			通常,
			変化前をベイク,
			変化後をベイク,
			変化前を強制ベイク,
			変化後を強制ベイク
		}

		[Serializable]
		public class Pair
		{
			public GameObject src;
			public GameObject dst;
			public Pair()
			{
			}
		}

		[Serializable]
		public class State
		{
			public GameObject[] 対象オブジェクト;
			public GameObject エフェクト;
			public void SetActive(bool enable)
			{
				for (int i = 0; i < 対象オブジェクト?.Length; i++)
				{
					対象オブジェクト[i]?.SetActive(enable);
				}
			}

			public State()
			{
			}
		}

		private class RigidInfo
		{
			public Transform transform;
			public Vector3 position;
			public Vector3 scale;
			public Quaternion rotation;
			public Rigidbody rigidbody;
			public RigidInfo()
			{
			}
		}

		private class RigidList : List<RigidInfo>
		{
			public void Add(GameObject[] objects)
			{
				if (objects != null)
				{
					for (int i = 0; i < objects?.Length; i++)
					{
						Add(objects[i]);
					}
				}
			}

			public void Add(GameObject go)
			{
				if (go != null)
				{
					RigidInfo info = new RigidInfo();
					info.transform = go.transform;
					info.position = go.transform.localPosition;
					info.scale = go.transform.localScale;
					info.rotation = go.transform.localRotation;
					info.rigidbody = go.GetComponent<Rigidbody>();
					Add(info);
					for (int i = 0; i < go.transform.childCount; i++)
					{
						Add(go.transform.GetChild(i).gameObject);
					}
				}
			}

			public void SetBreak(bool enabled)
			{
				for (int i = 0; i < Count; i++)
				{
					var item = this[i];
					Transform transform = item.transform;
					Rigidbody rigidbody = item.rigidbody;
					if (transform != null)
					{
						transform.localPosition = item.position;
						transform.localRotation = item.rotation;
						transform.localScale = item.scale;
					}

					if (item.rigidbody != null)
					{
						rigidbody.position = transform.position;
						rigidbody.rotation = transform.rotation;
						rigidbody.isKinematic = !enabled;
						rigidbody.maxAngularVelocity = 7f;
						rigidbody.maxDepenetrationVelocity = 10f;
						if (enabled)
						{
							rigidbody.WakeUp();
						}
						else
						{
							rigidbody.Sleep();
						}
					}
				}
			}

			public void Explosion(Vector3 hit, float pow)
			{
				if (pow > 0f)
				{
					for (int i = 0; i < Count; i++)
					{
						if (this[i].rigidbody != null)
						{
							this[i].rigidbody.AddExplosionForce(pow, hit, 0f, 0f, ForceMode.VelocityChange);
						}
					}
				}
			}

			public RigidList()
			{
				;
			}
		}

		private class DitherPair
		{
			private Renderer m_Render;
			private Material[] m_Shareds;
			private Material[] m_Dithers;
			private DitherManager m_Manager;
			private float m_Alpha;
			public DitherPair(DitherManager maanger, Renderer render)
			{
				m_Alpha = 1f;
				m_Manager = maanger;
				m_Render = render;
				m_Shareds = render.sharedMaterials;
				m_Dithers = render.materials;
				if (m_Shareds.Length != 0)
				{
					if (!(m_Shareds[0] == null))
					{
						if (m_Shareds[0].name.Contains("(Instance)"))
						{
							Material[] materials = new Material[m_Shareds.Length];
							for (int i = 0; i < materials.Length; i++)
							{
								materials[i] = new Material(m_Shareds[i]);
							}

							m_Dithers = materials;
						}
					}
				}

				render.materials = m_Shareds;
				CustomRP.MaterialUtils.Instance.EnableDitherAlphaWithAutoQueue(m_Dithers);
			}

			public void CommitAlpha()
			{
				float alpha = m_Alpha * m_Manager.GetAlpha();
				if (1f <= alpha)
				{
					m_Render.enabled = true;
				}
				else
				{
					m_Render.enabled = 0f < alpha;
				}

				m_Render.materials = m_Dithers;
				if (m_Render is ParticleSystemRenderer)
				{
					CustomRP.MaterialUtils.Instance.SetParticleAlpha(m_Dithers, alpha);
					return;
				}

				CustomRP.MaterialUtils.Instance.SetDitherAlphaValue(m_Dithers, alpha);
			}

			public void SetAlpha(float alpha)
			{
				m_Alpha = alpha;
				CommitAlpha();
			}
		}

		private class DitherManager
		{
			private List<DitherPair> m_Pairs;
			private Dictionary<Renderer, DitherPair> m_Renderers;
			private float m_Alpha;
			public void Setup(GameObject root)
			{
				m_Pairs.Clear();
				m_Renderers.Clear();
				if (CustomRP.MaterialUtils.Instance != null)
				{
					UnityEngine.Renderer[] componentsInChildren = root.GetComponentsInChildren<UnityEngine.Renderer>(true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						UnityEngine.Renderer renderer = componentsInChildren[i];
						if (renderer.enabled && renderer.sharedMaterials != null)
						{
							DitherPair ditherPair = new DitherPair(this, renderer);
							m_Pairs.Add(ditherPair);
							m_Renderers.Add(renderer, ditherPair);
						}
					}
				}
			}

			public void SetAlpha(float alpha)
			{
				m_Alpha = alpha;
				for (int i = 0; i < m_Pairs.Count; i++)
				{
					m_Pairs[i].CommitAlpha();
				}
			}

			public float GetAlpha()
			{
				return m_Alpha;
			}

			public void SetRendersAlpha(Renderer[] renders, float alpha)
			{
				if (renders != null)
				{
					for (int i = 0; i < renders?.Length; i++)
					{
						DitherPair pair;
						if (m_Renderers.TryGetValue(renders[i], out pair))
						{
							pair.SetAlpha(alpha);
						}
					}
				}
			}

			public DitherManager()
			{
				m_Pairs = new List<DitherPair>();
				m_Renderers = new Dictionary<Renderer, DitherPair>();
				m_Alpha = 1f;
			}
		}

		public const int InvalidState = -1;
		public Kinds m_Kind;
		[HideInInspector]
		public Lods m_Lods;
		[HideInInspector]
		public bool m_LodManual;
		[HideInInspector]
		public bool m_LodAssign;
		[HideInInspector]
		public bool m_DisableBake;
		[HideInInspector]
		public bool m_DisableOccluder;
		[HideInInspector]
		public BakeTypes m_BakeTypes;
		public GameObject エフェクト発生位置;
		public GameObject 停止エフェクト;
		public GameObject 起動エフェクト;
		public GameObject 破壊エフェクト;
		public bool 動作透過無効化;
		public float 動作透過遅延;
		public float 動作透過時間;
		public State[] 状態変化;
		public GameObject[] 破壊前オブジェクト;
		public GameObject[] 破壊後オブジェクト;
		public MapSoundLabel m_MapSoundLabel;
		public List<Pair> m_LightmapPairs;
		[HideInInspector]
		public LightmapScales m_LightmapScale;
		public float m_ViewDistance;
		public float m_EditAlpha;
		[HideInInspector]
		public string m_Terrain;
		private float m_FadeAlpha;
		private float m_ActionAlpha;
		private float m_TransparentAlpha;
		private float m_DestructoniAlpha;
		private Actions m_Action;
		private Actions m_PreviwAction;
		private int m_State;
		private int m_PreviwState;
		private Animator m_Animator;
		private MapMaterial m_MapMaterial;
		private bool m_IsBroken;
		private RigidList m_BrokenList;
		private DitherManager m_DitherManager;
		public string SerializeKey { get; private set; }

		private const int Version = 0;

		private void Awake()
		{
			ApplyLightmap();
		}

		private Actions GetStartAction()
		{
			if (GameUserData.Instance != null)
			{
				if (GameUserData.Instance.Sequence == GameUserData.Sequences.Kizuna)
				{
					switch (m_Kind)
					{
						case Kinds.扉:
							return Actions.Done;
						case Kinds.宝箱:
							return Actions.Idle;
						case Kinds.村:
							return Actions.Done;
						case Kinds.遠景:
							return Actions.Idle;
						case Kinds.可動:
							return Actions.Idle;
						case Kinds.吊橋:
							return Actions.Done;
						case Kinds.砲台:
							return Actions.Idle;
						case Kinds.松明:
							return Actions.Done;
					}
				}
				else if (GameUserData.Instance.Status.Test(GameUserData.Statuses.EncountMap) && (uint)(m_Kind - 1) < 4)
				{
					return Actions.Done;
				}
			}

			return Actions.Idle;
		}

		private int GetStartState()
		{
			if (GameUserData.Instance == null)
			{
				return 0;
			}

			if (状態変化 == null || 状態変化.Length < 1)
			{
				return 0;
			}

			if ((int)GameUserData.Instance.Sequence == 5)
			{
				if ((int)m_Kind > 10)
				{
					return 0;
				}

				if (((1 << (int)m_Kind) & 0x680) == 0)
				{
					return 0;
				}

				if (状態変化 == null)
				{
					return -1;
				}
			}
			else
			{
				if (!GameUserData.Instance.Status.Test((GameUserData.Statuses)0x20))
				{
					return 0;
				}

				if ((int)m_Kind != 10)
				{
					return 0;
				}

				if (状態変化 == null)
				{
					return -1;
				}
			}

			return 状態変化.Length - 1;
		}

		private bool CanDitherAlpha()
		{
			if (0f < m_ViewDistance)
			{
				return true;
			}

			switch ((int)m_Kind)
			{
				case 1:
				case 2:
				case 6:
				case 10:
				case 12:
					return true;
			}

			foreach (UnityEngine.Collider collider in GetComponentsInChildren<UnityEngine.Collider>())
			{
				if (collider.gameObject.layer == Map.Layer_CameraTransparent)
				{
					return true;
				}
			}

			return false;
		}

		private void Start()
		{
			if (CanDitherAlpha()
#if UNITY_EDITOR || !UNITY_SWITCH
				&& Application.isPlaying
#endif
			)
			{
				m_DitherManager.Setup(gameObject);
			}

			if (TryGetComponent<Animator>(out m_Animator))
			{
				if (m_Animator.runtimeAnimatorController == null)
				{
					m_Animator = null;
				}
				else
				{
					m_Animator.SetInteger("Reverse", GetReverseValue(m_Kind));
					m_Animator.keepAnimatorControllerStateOnDisable = true;
				}
			}

			SetAction(GetStartAction(), false);
			ChangeState(GetStartState());
			m_BrokenList.Clear();
			m_BrokenList.Add(破壊後オブジェクト);
			var userData = SingletonClass<GameUserData>.Instance;
			SetGameObjectsActive(破壊前オブジェクト, true);
			SetGameObjectsActive(破壊後オブジェクト, false);
			m_BrokenList.SetBreak(false);
			m_IsBroken = false;
		}

		private void PlaySound(string label)
		{
			if (string.IsNullOrEmpty(label))
			{
				return;
			}

			if (GameSkip.IsBlackOrFadeOut())
			{
				return;
			}

			if (MapHistory.RewindIsPreviewing())
			{
				return;
			}

			GameSound.PostEvent(label, gameObject, null);
		}

		private void PlayEffect(GameObject original)
		{
			if (!original)
			{
				return;
			}

			if (GameSkip.IsBlackOrFadeOut())
			{
				return;
			}

			if (MapHistory.RewindIsPreviewing())
			{
				return;
			}

			UnityEngine.Transform parent = エフェクト発生位置 != null ? エフェクト発生位置.transform : transform;
			UnityEngine.GameObject go = UnityEngine.Object.Instantiate<UnityEngine.GameObject>(original, parent);
			Ut.SetOneShotParticle(go);
		}

		private static int GetReverseValue(Kinds kind)
		{
			return kind == (Kinds)8 ? 0 : 1;
		}

		private void SetAction(Actions action, bool update = false)
		{
			if (m_Animator != null && m_Animator.parameterCount > 0)
			{
				m_Animator.SetInteger("Done", action == Actions.Done ? 1 : 0);
				if (action == Actions.Idle)
				{
					m_Animator.Play("Idle");
				}

				if (action == Actions.Done)
				{
					m_Animator.Play("Done Idle");
				}

				if (update)
				{
					m_Animator.Update(0f);
				}
			}

			if (action == Actions.Done && !動作透過無効化 && (uint)((int)m_Kind - 1) < 2u)
			{
				SetActionAlpha(0f);
			}
			else
			{
				SetActionAlpha(1f);
			}

			m_Action = action;
			UpdateAction();
		}

		private void PlayActionAlpha(float alpha)
		{
			if (m_ActionAlpha != alpha)
			{
				StartCoroutine(ActionAlphaCoroutine(alpha));
			}
		}

		private void SetActionAlpha(float alpha)
		{
			if (m_ActionAlpha != alpha)
			{
				m_ActionAlpha = alpha;
				m_DitherManager.SetAlpha(m_FadeAlpha * alpha * m_TransparentAlpha * m_DestructoniAlpha);
			}
		}

		private bool AddElapsed(ref float elapsed, float time)
		{
			if (Fade.IsFadeOut())
			{
				elapsed = time;
			}
			else
			{
				elapsed = UnityEngine.Mathf.Min(elapsed + GameTime.VsyncFixedTime, time);
			}

			return elapsed < time;
		}

		private IEnumerator ActionAlphaCoroutine(float alpha)
		{
			float delay = 動作透過遅延;
			float time = 動作透過時間;
			float start = m_ActionAlpha;
			float end = alpha;
			float elapsed = 0f;
			while (AddElapsed(ref elapsed, delay))
			{
				yield return null;
			}

			elapsed = 0f;
			while (AddElapsed(ref elapsed, time))
			{
				SetActionAlpha(UnityEngine.Mathf.Lerp(start, end, elapsed / time));
				yield return null;
			}

			SetActionAlpha(alpha);
			yield return null;
		}

		public void PlayAction(Actions action)
		{
			if (MapHistory.RewindIsPreviewing())
			{
				m_PreviwAction = action;
				return;
			}

			if (m_Action == action)
			{
				return;
			}

			if (GameSkip.IsBlackOrFadeOut())
			{
				SetAction(action, false);
				return;
			}

			if (MapHistory.RewindIsPreviewing() || m_IsBroken)
			{
				SetAction(action, false);
				return;
			}

			if (m_Kind == (Kinds)2 && m_State == GetStateCount() - 1)
			{
				SetAction(action, false);
				return;
			}

			if (m_Animator != null)
			{
				m_Animator.SetInteger("Done", action == (Actions)2 ? 1 : 0);
			}

			if (action == (Actions)2 && !動作透過無効化 && (m_Kind == (Kinds)1 || m_Kind == (Kinds)2))
			{
				PlayActionAlpha(0f);
			}
			else
			{
				PlayActionAlpha(1f);
			}

			if (action == (Actions)2)
			{
				PlayEffect(起動エフェクト);
				PlaySound(m_MapSoundLabel != null ? m_MapSoundLabel.起動音 : null);
			}
			else if (action == (Actions)1)
			{
				PlayEffect(停止エフェクト);
				PlaySound(m_MapSoundLabel != null ? m_MapSoundLabel.停止音 : null);
			}

			m_Action = action;
			UpdateAction();
		}

		private int GetStateCount()
		{
			if (状態変化 != null)
			{
				return 状態変化.Length;
			}

			return 0;
		}

		public void ChangeState(int index)
		{
			if (MapHistory.RewindIsPreviewing())
			{
				m_PreviwState = index;
				return;
			}

			if (m_State != index)
			{
				if (状態変化 != null && 状態変化.Length > 0)
				{
					for (int i = 0; i < 状態変化.Length; i++)
					{
						if (状態変化[i] != null)
						{
							状態変化[i].SetActive(index == i);
						}
					}
				}

				m_State = index;
				return;
			}
		}

		public void SetRendersAlpha(Renderer[] renders, float alpha)
		{
			m_DitherManager.SetRendersAlpha(renders, alpha);
		}

		private void UpdateAction()
		{
			switch (m_Kind)
			{
				case (Kinds)6:
				case (Kinds)7:
				case (Kinds)9:
					if (m_Action == (Actions)2)
					{
						ChangeState(1);
					}
					else
					{
						ChangeState(0);
					}

					break;
				case (Kinds)1:
				case (Kinds)2:
					if (m_Action == (Actions)2)
					{
						Map.SetColliderEnable(base.transform, false);
					}
					else
					{
						Map.SetColliderEnable(base.transform, true);
					}

					break;
			}
		}

		public void ApplyLightmap()
		{
			if (m_LightmapPairs != null)
			{
				for (int i = 0; i < m_LightmapPairs.Count; i++)
				{
					Pair pair = m_LightmapPairs[i];
					if (pair.src != null && pair.dst != null)
					{
						UnityEngine.Renderer renderer = pair.src.GetComponent<UnityEngine.Renderer>();
						UnityEngine.Renderer renderer2 = pair.dst.GetComponent<UnityEngine.Renderer>();
						if (renderer != null && renderer2 != null)
						{
							renderer2.lightmapIndex = renderer.lightmapIndex;
							renderer2.lightmapScaleOffset = renderer.lightmapScaleOffset;
						}
					}
				}
			}
		}

		public bool CanBreakable()
		{
			int? before = 破壊前オブジェクト?.Length;
			int? after = 破壊後オブジェクト?.Length;
			int? total = before + after;
			return 0 < total;
		}

		private void SetGameObjectsActive(GameObject[] objects, bool enabled)
		{
			if (objects != null)
			{
				for (int i = 0; i < objects?.Length; i++)
				{
					objects[i].SetActive(enabled);
				}
			}
		}

		public void PlayBreak(Vector3 hit, float pow)
		{
			if (m_IsBroken)
			{
				return;
			}

			SetGameObjectsActive(破壊前オブジェクト, false);
			SetGameObjectsActive(破壊後オブジェクト, true);
			m_BrokenList.SetBreak(true);
			var label = m_MapSoundLabel?.破壊音;
			m_IsBroken = true;
			PlaySound(label);
			PlayEffect(破壊エフェクト);
			m_BrokenList.Explosion(hit, pow);
			StartCoroutine(BreakCoroutine());
		}

		private void SetDestructoniAlpha(float alpha)
		{
			m_DestructoniAlpha = alpha;
			m_DitherManager.SetAlpha(m_FadeAlpha * m_ActionAlpha * m_TransparentAlpha * alpha);
		}

		private IEnumerator BreakCoroutine()
		{
			yield return new UnityEngine.WaitForSeconds(5f);
			while (0f < m_DestructoniAlpha)
			{
				SetDestructoniAlpha(UnityEngine.Mathf.Max(m_DestructoniAlpha - GameTime.DeltaTime * 2f, 0f));
				yield return null;
			}

			SetGameObjectsActive(破壊前オブジェクト, false);
			SetDestructoniAlpha(1f);
		}

		public void UpdateView(Camera camera, float speed)
		{
			if (0f < m_ViewDistance)
			{
				Vector3 cameraPosition = camera.transform.position;
				Vector3 forward = camera.transform.forward;
				Vector3 position = base.transform.position;
				Vector3 delta = position - cameraPosition;
				float sqrDistance = delta.sqrMagnitude;
				float range = m_ViewDistance;
				if (Vector3.Dot(forward, delta) < 0f)
				{
					range = m_ViewDistance * 0.25f;
				}

				float alpha;
				if (sqrDistance <= range * range)
				{
					alpha = Mathf.Min(m_FadeAlpha + speed, 1f);
				}
				else
				{
					alpha = Mathf.Max(m_FadeAlpha - speed, 0f);
				}

				if (m_Animator)
				{
					m_Animator.enabled = alpha != 0f;
				}

				if (alpha != m_FadeAlpha)
				{
					m_FadeAlpha = alpha;
					m_DitherManager.SetAlpha(alpha * m_ActionAlpha * m_TransparentAlpha * m_DestructoniAlpha);
				}
			}
		}

		private bool TryGetTransform(string name, out Transform result)
		{
			result = Ut.FindChildTransform(transform, name);
			return result != null;
		}

		public Quaternion Rotation()
		{
			Transform roll;
			if (!TryGetTransform("Roll", out roll))
			{
				roll = null;
			}

			if (roll != null)
			{
				return roll.rotation;
			}

			return Quaternion.identity;
		}

		public void Rotation(Quaternion rotation)
		{
			Transform transform;
			if (TryGetTransform("Roll", out transform) && transform != null)
			{
				transform.rotation = rotation;
			}
		}

		public Vector3 GetLaunchPoint()
		{
			Transform transform = null;
			if (!TryGetTransform("LaunchPoint", out transform))
			{
				transform = null;
			}

			return transform.position;
		}

		private static bool IsBmapView()
		{
			return ViewMode.GetTransition() == 0f;
		}

		public Transform GetShootTransform()
		{
			Transform combat = null;
			Transform bmap = null;
			if (IsBmapView())
			{
				if (TryGetTransform("ShootPoint_Bmap", out bmap))
				{
					return bmap;
				}
			}
			else
			{
				if (TryGetTransform("ShootPoint_Combat", out combat))
				{
					return combat;
				}
			}

			Transform shoot = null;
			if (!TryGetTransform("ShootPoint", out shoot))
			{
				shoot = null;
			}

			return shoot;
		}

		private void PlayShootImpl(EffectSequence effect)
		{
			PlayAction((Actions)2);
			if (effect != null)
			{
				UnityEngine.Transform shootTransform = GetShootTransform();
				if (shootTransform != null)
				{
					effect.PlayShoot((App.EffectData.Modes)(uint)(IsBmapView() ? 1 : 0), shootTransform.gameObject);
				}
			}
		}

		public void PlayShoot(UnitItem item)
		{
			EffectSequence effect = null;
			if ((object)item != null)
			{
				ItemData data = item.GetData();
				if (data == null)
				{
					PlayShootImpl(null);
					return;
				}

				effect = data.GetCannonEffect();
			}

			PlayShootImpl(effect);
		}

		public void StopShoot()
		{
			PlayAction(Actions.Idle);
		}

		private bool HasCollider(int layer)
		{
			foreach (UnityEngine.Collider collider in GetComponentsInChildren<UnityEngine.Collider>())
			{
				if (collider.gameObject.layer == layer)
				{
					return true;
				}
			}

			return false;
		}

		public string CalcSerializeKey()
		{
			if ((int)m_Kind == 0)
			{
				int layer = LayerMask.NameToLayer("Event_Trigger");
				if (!HasCollider(layer))
				{
					SerializeKey = null;
					return SerializeKey;
				}
			}

			SerializeKey = string.Format("{0}_{1}_{2}", name, (int)((transform.position.z + 1280f) * 0.2f) - 256, (int)((transform.position.x + 1280f) * 0.2f) - 256);
			return SerializeKey;
		}

		protected MapObject()
		{
			動作透過遅延 = 0.5f;
			動作透過時間 = 0.5f;
			m_EditAlpha = 1f;
			m_FadeAlpha = 1f;
			m_ActionAlpha = 1f;
			m_TransparentAlpha = 1f;
			m_DestructoniAlpha = 1f;
			m_State = -1;
			m_PreviwState = -1;
			m_BrokenList = new RigidList();
			m_DitherManager = new DitherManager();
		}
	}
}
