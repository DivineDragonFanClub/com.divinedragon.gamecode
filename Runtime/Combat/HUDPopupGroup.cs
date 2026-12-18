using App;
using TMPro;
using UnityEngine;

namespace Combat
{
	public class HUDPopupGroup : MonoBehaviour
	{
		private RectTransform m_RectTransform;
		private Vector3 m_WorldPos;
		private Vector3 spos;
		private bool IsAlive
		{
			get
			{
				if (m_RectTransform == null)
				{
					return false;
				}

				return m_RectTransform;
			}
		}

		public static void DamagePopup(Phase phase)
		{
			if (phase.detail.Any(Phase.Detail.DamageDisplayed))
			{
				return;
			}

			phase.detail |= Phase.Detail.DamageDisplayed;
			Character damager = phase.Damager;
			if (damager)
			{
				GameObject gameObject = new GameObject();
				gameObject.tag = "CombatS";
				HUDPopupGroup hUDPopupGroup = gameObject.AddComponent<HUDPopupGroup>();
				hUDPopupGroup.SetupAsDamager(phase, damager.Joint.lookAt_loc_position);
				SetAsUnscaled(gameObject.transform);
				hUDPopupGroup.m_RectTransform.position = new Vector3(10000f, 10000f, 0f);
			}

			if (phase.Damage[phase.AttackSide] != 0)
			{
				Character attacker = phase.Attacker;
				GameObject gameObject2 = new GameObject();
				gameObject2.tag = "CombatS";
				HUDPopupGroup hUDPopupGroup2 = gameObject2.AddComponent<HUDPopupGroup>();
				hUDPopupGroup2.SetupAsAttacker(phase, attacker.Joint.lookAt_loc_position);
				SetAsUnscaled(gameObject2.transform);
				hUDPopupGroup2.m_RectTransform.position = new Vector3(10000f, 10000f, 0f);
			}
		}

		private static void SetAsUnscaled(Transform root)
		{
			TextMeshAnimation.SetAsUnscaledInChildren(root, true);
			Animator[] componentsInChildren = root.GetComponentsInChildren<Animator>();
			foreach (Animator animator in componentsInChildren)
			{
				animator.updateMode = AnimatorUpdateMode.UnscaledTime;
			}
		}

		private void InitialUpdate()
		{
			m_RectTransform.position = new Vector3(10000f, 10000f, 0f);
		}

		private void Update()
		{
			Bounds bounds = default(Bounds);
			if (!m_RectTransform)
			{
				return;
			}

			if (transform.childCount == 0)
			{
				gameObject.Destroy();
			}
			else if (spos.IsZero())
			{
				float num = (float)Screen.width * 0.5f;
				float num2 = (float)Screen.height * 0.5f;
				bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(transform);
				if (bounds.size.x > 500f)
				{
					Vector3 min = bounds.min;
					min.x += 120f;
					bounds.min = min;
					Vector3 max = bounds.max;
					max.x += -120f;
					bounds.max = max;
				}

				Vector3 vector = Camera.main.WorldToScreenPoint(m_WorldPos);
				spos.x = vector.x - num;
				spos.y = vector.y - num2;
				spos.z = vector.z;
				if (vector.z < 0f)
				{
					spos.x = 0f - spos.x;
					spos.y = 0f - spos.y;
				}

				spos.x += bounds.center.x;
				spos.y += bounds.center.y;
				spos.z += bounds.center.z;
				float num3 = Mathf.Max(Mathf.Abs(spos.x / (num - bounds.extents.x)), Mathf.Abs(spos.y / (num2 - bounds.extents.y)));
				if (1f < num3 || spos.z < 0f)
				{
					spos.x /= num3;
					spos.y /= num3;
				}

				Vector3 center = bounds.center;
				spos.x -= center.x;
				spos.y -= center.y;
				spos.z -= center.z;
				m_RectTransform.position = new Vector3(num + spos.x, num2 + spos.y, spos.z + 0f);
			}
		}

		public static bool DoesNeedForAttacker(Phase phase)
		{
			return phase.Damage[phase.AttackSide] != 0;
		}

		public void SetupAsAttacker(Phase phase, Vector3 worldPos)
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance == null)
			{
				return;
			}

			init(worldPos);
			Character character = instance.Characters[phase.AttackSide];
			if (character == null)
			{
				return;
			}

			int value = phase.Damage[phase.AttackSide];
			if (value != 0)
			{
				string name;
				if (value < 0)
				{
					value = -value;
					name = "PopupNum_Heal";
				}
				else
				{
					name = (phase.hitType.Any(Phase.HitType.Critical) ? "PopupNum_Critical" : "PopupNum_Damage");
				}

				CreateHUD(name, 0f).SetText(value);
			}
		}

		public void SetupAsDamager(Phase phase, Vector3 worldPos)
		{
			Vector3 worldPos2 = worldPos;
			CombatWorld instance = CombatWorld.Instance;
			if (instance == null)
			{
				return;
			}

			CombatConfig config = instance.Config;
			if (config == null)
			{
				return;
			}

			Character character = instance.Characters[phase.DamageSide];
			if (character == null)
			{
				return;
			}

			float num = ((phase.detail.Any(Phase.Detail.Rush) && phase.IsComboToNext) ? (-0.2f) : 0.2f);
			worldPos2.y = worldPos.y + num;
			init(worldPos2);
			int value = GetDamage(phase);
			float num2;
			if (value == 0)
			{
				num2 = 0f;
			}
			else
			{
				string name;
				if (value < 0)
				{
					value = -value;
					name = "PopupNum_Heal";
				}
				else
				{
					name = (phase.hitType.Any(Phase.HitType.Critical) ? "PopupNum_Critical" : "PopupNum_Damage");
				}

				CreateHUD(name, 0f).SetText(value);
				num2 = config.DamagePopupNumberStride + 0f;
			}

			if (phase.detail.Any(Phase.Detail.ChainAtk) && phase.hitType.Any(Phase.HitType.Hit))
			{
				HUDPopup hUDPopup = CreateHUD("Popup_ChainAttack", num2);
				string text = StrOpe.i + hUDPopup.GetText() + " x" + phase.ChainAttackCount.ToString();
				TextMeshProUGUI[] componentsInChildren = hUDPopup.GetComponentsInChildren<TextMeshProUGUI>();
				foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren)
				{
					textMeshProUGUI.text = text;
				}

				return;
			}

			CombatRecord record = instance.Record;
			if (record && record.CombatStyle.NoneOf(CombatStyle.JobIntro))
			{
				string popupPrefabName = GetPopupPrefabName(phase, record.CombatStyle);
				if (popupPrefabName.IsNotNull())
				{
					CreateHUD(popupPrefabName, num2);
					num2 += config.DamagePopupWordsStride;
				}
			}

			if (phase.detail.Any(Phase.Detail.Break))
			{
				CreateHUD("Popup_Break", num2);
				num2 += config.DamagePopupWordsStride;
			}

			if (phase.detail.Any(Phase.Detail.Smash))
			{
				CreateHUD("Popup_Smash", num2);
			}
		}

		private static int GetDamage(Phase phase)
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance != null)
			{
				CombatRecord record = instance.Record;
				if (record != null && phase.hitType.Any(Phase.HitType.ChainGuard))
				{
					int num;
					if (phase.detail.Any(Phase.Detail.ChainGrd1))
					{
						num = 6;
					}
					else if (phase.detail.Any(Phase.Detail.ChainGrd2))
					{
						num = 8;
					}
					else if (phase.detail.Any(Phase.Detail.ChainGrd3))
					{
						num = 10;
					}
					else
					{
						if (!phase.detail.Any(Phase.Detail.ChainGrd4))
						{
							return phase.Damage[phase.DamageSide];
						}

						num = 12;
					}

					if (!record.IsEnemyAttack)
					{
						num++;
					}

					return phase.Damage[num];
				}
			}

			return phase.Damage[phase.DamageSide];
		}

		private void init(Vector3 worldPos)
		{
			CombatWorld instance = CombatWorld.Instance;
			if (instance == null)
			{
				return;
			}

			GameObject canvas = GameUI.GetCanvas("Popup");
			if (!(canvas == null))
			{
				transform.SetParent(canvas.transform);
				transform.localScale = Vector3.one;
				m_RectTransform = this.GetOrAddComponent<RectTransform>();
				m_WorldPos = worldPos;
			}
		}

		private static string GetNumberPrefabName(Phase phase, ref int value)
		{
			if (-1 < value)
			{
				return phase.hitType.Any(Phase.HitType.Critical) ? "PopupNum_Critical" : "PopupNum_Damage";
			}

			value = -value;
			return "PopupNum_Heal";
		}

		private static string GetPopupPrefabName(Phase phase, CombatStyle style)
		{
			if (phase.hitType.Any(Phase.HitType.DualGuard))
			{
				return "Popup_DualGuard";
			}

			if (phase.hitType.Any(Phase.HitType.ChainGuard))
			{
				return "Popup_ChainGuard";
			}

			if (phase.hitType.Any(Phase.HitType.Critical))
			{
				return "Popup_Critical";
			}

			if (phase.hitType.Any(Phase.HitType.Miss系))
			{
				return "Popup_Miss";
			}

			if (style.NoneOf(CombatStyle.Rod) && phase.hitType.Any(Phase.HitType.Guard系))
			{
				return "Popup_NoDamage";
			}

			return "";
		}

		private HUDPopup CreateHUD(string name, float y)
		{
			HUDPopup hUDPopup = null;
			if (!name.IsNull())
			{
				GameObject gameObject = PublicObject.Instantiate(name, transform);
				hUDPopup = gameObject.GetComponent<HUDPopup>();
				if (hUDPopup)
				{
					hUDPopup.transform.localPosition = new Vector3(0f, y, 0f);
					hUDPopup.enabled = false;
				}
			}

			return hUDPopup;
		}

		public HUDPopupGroup()
		{
		}
	}
}
