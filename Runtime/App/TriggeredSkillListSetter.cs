using UnityEngine;

namespace App
{
	public class TriggeredSkillListSetter : MonoBehaviour
	{
		public class ShowSkill
		{
			private GameObject m_Object;
			private SkillData m_Data;
			private float m_Time;
			private Animator m_Ani;
			public ShowSkill(GameObject obj)
			{
				m_Object = obj;
			}

			public void Show(SkillData data, float time = 0f)
			{
				m_Data = data;
				m_Time = time;
				if (!string.IsNullOrEmpty(m_Data.Name))
				{
					string text = Mess.Get(m_Data.Name);
					TMPro.TextMeshProUGUI[] componentsInChildren = m_Object.GetComponentsInChildren<TMPro.TextMeshProUGUI>();
					foreach (TMPro.TextMeshProUGUI tmp in componentsInChildren)
					{
						InfoUtil.TrySetText(tmp, text);
					}

					UnityEngine.UI.Image image = Ut.FindChildComponent<UnityEngine.UI.Image>(m_Object, "Icon");
					UnityEngine.Sprite spr = GameIcon.TryGetSkill(m_Data.IconLabel);
					InfoUtil.TrySetSprite(image, spr);
				}

				m_Object.SetActive(true);
				m_Ani = m_Object.GetComponent<UnityEngine.Animator>();
			}

			public void Hide()
			{
				m_Time = 0f;
				m_Object.SetActive(false);
				m_Data = null;
			}

			public void Update()
			{
				if (m_Time > 0f)
				{
					m_Time -= Time.deltaTime;
					if (m_Time <= 0f)
					{
						m_Time = 0f;
						m_Object.SetActive(false);
						m_Data = null;
					}
				}

				if (m_Ani)
				{
					AnimatorStateInfo currentAnimatorStateInfo = m_Ani.GetCurrentAnimatorStateInfo(0);
					if (currentAnimatorStateInfo.normalizedTime >= 1f)
					{
						m_Time = 0f;
						m_Object.SetActive(false);
						m_Data = null;
					}
				}
			}

			public bool IsEmpty()
			{
				return m_Data == null;
			}
		}

		private ShowSkill[] m_ShowSkillList;
		private void Start()
		{
			TryCreateList();
		}

		private void Update()
		{
			if (m_ShowSkillList != null)
			{
				foreach (ShowSkill showSkill in m_ShowSkillList)
				{
					showSkill.Update();
				}
			}
		}

		public void AddShowSkill(SkillData skillData, float time)
		{
			TryCreateList();
			for (int i = 0; i < m_ShowSkillList.Length; i++)
			{
				if (m_ShowSkillList[i].IsEmpty())
				{
					m_ShowSkillList[i].Show(skillData, time);
					return;
				}
			}
		}

		public void PushShowSkill(SkillData skillData)
		{
			AddShowSkill(skillData, 0f);
		}

		public void HideSkillDisplay()
		{
			TryCreateList();
			if (m_ShowSkillList != null)
			{
				foreach (ShowSkill showSkill in m_ShowSkillList)
				{
					showSkill.Hide();
				}
			}
		}

		private void TryCreateList()
		{
			if (m_ShowSkillList == null)
			{
				m_ShowSkillList = new ShowSkill[gameObject.transform.childCount];
				for (int i = 0; i < gameObject.transform.childCount; i++)
				{
					Transform child = gameObject.transform.GetChild(i);
					m_ShowSkillList[i] = new ShowSkill(child.gameObject);
				}
			}
		}

		public TriggeredSkillListSetter()
		{
		}
	}
}
