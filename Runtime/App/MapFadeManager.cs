using System.Collections.Generic;
using UnityEngine;

namespace App
{
	public abstract class MapFadeManager : SingletonMonoBehaviour<MapFadeManager>
	{
		private const int Max = 256;
		private List<CharacterCollision> m_Transparents;
		private List<CharacterCollision> m_Destructions;
		private List<MapCollision> m_Transparented;
		private List<MapCollision> m_TempCollisions;
		private Dictionary<MapCollision, float> m_AlphaCollisions;
		private List<MapObject> m_FadeObjects;
		private Collider[] m_Colliders;
		private int m_LayerDestructionMask;
		private int m_LayerTransparentMask;
		private Vector3 m_CameraPosition;
		private Quaternion m_CameraRotation;
		private float m_FadeSpeed;
		private void OnEnable()
		{
			SetupFadeObject();
			m_LayerDestructionMask = LayerMask.GetMask("Combat_Contact");
			m_LayerTransparentMask = LayerMask.GetMask("Camera_Transparent");
		}

		private void OnDisable()
		{
			ClearTransparent();
			m_FadeObjects.Clear();
		}

		private void SetupFadeObject()
		{
			m_FadeObjects.Clear();
			MapObject[] componentsInChildren = GetComponentsInChildren<MapObject>();
			foreach (MapObject mapObject in componentsInChildren)
			{
				if (mapObject.m_ViewDistance > 0f)
				{
					m_FadeObjects.Add(mapObject);
				}
			}
		}

		private float GetRadiusScale()
		{
			if (SingletonMonoBehaviour<Combat.CameraManager>.Instance != null)
			{
				return SingletonMonoBehaviour<Combat.CameraManager>.Instance.TransitionProgress;
			}

			return ViewMode.GetTransition();
		}

		private void ClearTransparent()
		{
			for (int i = 0; i < m_Transparented.Count; i++)
			{
				MapCollision collision = m_Transparented[i];
				collision.SetAlpha(1f);
				if (collision.GetMapObject())
				{
					collision.GetMapObject().SetRendersAlpha(collision.GetRenderers(), collision.GetAlpha());
				}
			}

			m_Transparented.Clear();
		}

		private void UpdateTransparentBetween(Vector3 pos1, Vector3 pos2, float radius, bool isCharacter, float alpha)
		{
			float num = GetRadiusScale() * radius;
			if (0f < num)
			{
				Vector3 vector = pos2 - pos1;
				float magnitude = vector.magnitude;
				Quaternion orientation = Quaternion.LookRotation(vector, Vector3.up);
				Vector3 center = (pos1 + pos2) * 0.5f;
				Vector3 halfExtents = new Vector3(0.1f, 0.1f, magnitude * 0.5f);
				int count = Physics.OverlapBoxNonAlloc(center, halfExtents, m_Colliders, orientation, m_LayerTransparentMask);
				UpdateTransparentImpl(isCharacter, alpha, count);
			}
		}

		private void UpdateTransparentImpl(bool isCharacter, float alpha, int count)
		{
			if (isCharacter)
			{
				for (int i = 0; i < count; i++)
				{
					MapCollision component = m_Colliders[i].GetComponent<MapCollision>();
					if ((bool)component)
					{
						MapObject mapObject = component.GetMapObject();
						if (mapObject != null && !mapObject.CanBreakable() && !component.m_DisableCloseTransparent)
						{
							if (!m_AlphaCollisions.ContainsKey(component))
							{
								m_AlphaCollisions.Add(component, alpha);
								m_TempCollisions.Add(component);
							}
							else
							{
								m_AlphaCollisions[component] = alpha;
							}
						}
					}
				}
			}
			else
			{
				for (int j = 0; j < count; j++)
				{
					MapCollision component2 = m_Colliders[j].GetComponent<MapCollision>();
					if ((bool)component2)
					{
						MapObject mapObject2 = component2.GetMapObject();
						if (mapObject2 != null)
						{
							if (!m_AlphaCollisions.ContainsKey(component2))
							{
								m_AlphaCollisions.Add(component2, alpha);
								m_TempCollisions.Add(component2);
							}
							else
							{
								m_AlphaCollisions[component2] = alpha;
							}
						}
					}
				}
			}
		}

		private static bool IsCutChange(Camera camera, Vector3 position, Quaternion rotation)
		{
			Vector3 cameraPosition = camera.transform.position;
			Vector3 vector = new Vector3(position.x - cameraPosition.x, position.y - cameraPosition.y, position.z - cameraPosition.z);
			if (vector.sqrMagnitude > 100f)
			{
				return true;
			}

			Quaternion quaternion = Quaternion.Inverse(rotation) * camera.transform.rotation;
			quaternion.ToAngleAxis(out float angle, out Vector3 axis);
			return angle < 330f && 30f < angle;
		}

		private void UpdateFadeSpeed()
		{
			Camera main = Camera.main;
			if (!Fade.IsFadeOut() && !(main == null))
			{
				m_FadeSpeed = (IsCutChange(main, m_CameraPosition, m_CameraRotation) ? 1f : 0.1f);
				m_CameraPosition = main.transform.position;
				m_CameraRotation = main.transform.rotation;
			}
			else
			{
				m_FadeSpeed = 1f;
				m_CameraPosition = Vector3.zero;
				m_CameraRotation = Quaternion.identity;
			}
		}

		private void UpdateTransparent()
		{
			float fadeSpeed = m_FadeSpeed;
			float cameraAlpha = GameParam.GetFloat("マップカメラ透過カメラ");
			float characterAlpha = GameParam.GetFloat("マップカメラ透過キャラ");
			float betweenAlpha = GameParam.GetFloat("マップカメラ透過あいだ");
			for (int i = 0; i < m_Transparented.Count; i++)
			{
				m_AlphaCollisions.Add(m_Transparented[i], 1f);
				m_TempCollisions.Add(m_Transparented[i]);
			}

			for (int j = 0; j < m_Transparents.Count; j++)
			{
				Vector3 position = m_Transparents[j].transform.position;
				float num = m_Transparents[j].GetRadius() * GetRadiusScale();
				if (0f < num)
				{
					int count = Physics.OverlapSphereNonAlloc(position, num, m_Colliders, m_LayerTransparentMask);
					UpdateTransparentImpl(true, characterAlpha, count);
				}

				if (Combat.CombatWorld.Instance != null && Camera.main != null)
				{
					UpdateTransparentBetween(m_Transparents[j].transform.position, Camera.main.transform.position, 1f, false, betweenAlpha);
				}
			}

			if (Camera.main != null)
			{
				Vector3 position2 = Camera.main.transform.position;
				float range = GameParam.GetFloat("カメラ透過範囲");
				float num2 = range * GetRadiusScale();
				if (0f < num2)
				{
					int count2 = Physics.OverlapSphereNonAlloc(position2, num2, m_Colliders, m_LayerTransparentMask);
					UpdateTransparentImpl(false, cameraAlpha, count2);
				}
			}

			m_Transparented.Clear();
			for (int k = 0; k < m_TempCollisions.Count; k++)
			{
				MapCollision mapCollision = m_TempCollisions[k];
				if (m_AlphaCollisions.TryGetValue(mapCollision, out float value))
				{
					float alpha = mapCollision.GetAlpha();
					if (value != alpha)
					{
						if (alpha > value)
						{
							mapCollision.SetAlpha(Mathf.Max(alpha - fadeSpeed, value));
						}
						else
						{
							mapCollision.SetAlpha(Mathf.Min(alpha + fadeSpeed, value));
						}

						alpha = mapCollision.GetAlpha();
					}

					if (alpha != 1f)
					{
						m_Transparented.Add(mapCollision);
					}
				}
			}

			m_AlphaCollisions.Clear();
			m_TempCollisions.Clear();
		}

		private void UpdateDestruction(Vector3 pos, float radius)
		{
			float num = GetRadiusScale() * radius;
			if (!(0f < num))
			{
				return;
			}

			int num2 = Physics.OverlapSphereNonAlloc(pos, num, m_Colliders, m_LayerDestructionMask);
			for (int i = 0; i < num2; i++)
			{
				MapObject componentInParent = m_Colliders[i].GetComponentInParent<MapObject>();
				if ((bool)componentInParent && componentInParent.CanBreakable())
				{
					componentInParent.PlayBreak(pos, GameParam.GetFloat("パーツ破壊力"));
				}
			}
		}

		private void UpdateDestruction()
		{
			for (int i = 0; i < m_Destructions.Count; i++)
			{
				UpdateDestruction(m_Destructions[i].transform.position, m_Destructions[i].GetRadius());
			}
		}

		private void UpdateFaderObject()
		{
			Camera main = Camera.main;
			if (main != null)
			{
				float fadeSpeed = m_FadeSpeed;
				for (int i = 0; i < m_FadeObjects.Count; i++)
				{
					m_FadeObjects[i].UpdateView(main, fadeSpeed);
				}
			}
		}

		private void LateUpdate()
		{
			UpdateFadeSpeed();
			UpdateTransparent();
			UpdateDestruction();
			UpdateFaderObject();
		}

		public static void Entry(CharacterCollision collision)
		{
			if (!(SingletonMonoBehaviour<MapFadeManager>.Instance != null))
			{
				return;
			}

			List<CharacterCollision> list;
			switch (collision.m_Kinds)
			{
				case CharacterCollision.Kinds.破壊:
					list = SingletonMonoBehaviour<MapFadeManager>.Instance.m_Destructions;
					break;
				case CharacterCollision.Kinds.透過:
					list = SingletonMonoBehaviour<MapFadeManager>.Instance.m_Transparents;
					break;
				default:
					return;
			}

			if (list != null)
			{
				list.Add(collision);
			}
		}

		public static void Remove(CharacterCollision collision)
		{
			if (!(SingletonMonoBehaviour<MapFadeManager>.Instance != null))
			{
				return;
			}

			List<CharacterCollision> list;
			switch (collision.m_Kinds)
			{
				case CharacterCollision.Kinds.破壊:
					list = SingletonMonoBehaviour<MapFadeManager>.Instance.m_Destructions;
					break;
				case CharacterCollision.Kinds.透過:
					list = SingletonMonoBehaviour<MapFadeManager>.Instance.m_Transparents;
					break;
				default:
					return;
			}

			if (list != null)
			{
				list.Remove(collision);
			}
		}

		protected MapFadeManager()
		{
			m_Transparents = new List<CharacterCollision>(256);
			m_Destructions = new List<CharacterCollision>(256);
			m_Transparented = new List<MapCollision>(256);
			m_TempCollisions = new List<MapCollision>(256);
			m_AlphaCollisions = new Dictionary<MapCollision, float>(256);
			m_FadeObjects = new List<MapObject>(256);
			m_Colliders = new UnityEngine.Collider[256];
			m_CameraPosition = UnityEngine.Vector3.zero;
			m_CameraRotation = UnityEngine.Quaternion.identity;
			m_FadeSpeed = 1f;
		}
	}
}
