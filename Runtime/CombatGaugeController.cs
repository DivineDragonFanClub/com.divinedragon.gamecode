using System;
using System.Collections.Generic;
using App;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatGaugeController : MonoBehaviour
{
	[Serializable]
	public class Value
	{
		public GameObject root;
		public TextMeshProUGUI text;
		public Value()
		{
		}
	}

	private static readonly string AnimeNamehIn = "CombatGaugeIn";
	private static readonly string AnimeNameOut = "CombatGaugeOut";
	private static readonly int ParamClamp = 100;
	public bool m_IsLeft;
	public TextMeshProUGUI m_CharaName;
	public GameObject m_ItemRoot;
	public TextMeshProUGUI m_ItemName;
	public GameObject m_Item;
	public GameObject m_HpRoot;
	public TextMeshProUGUI m_Hp;
	public GameObject m_GaueRoot;
	public GameObject m_GaugeHpBase;
	public GameObject m_GaugeHpMove;
	public GameObject m_GaugeHpNow;
	public Color m_DamageColor;
	public Color m_HealColor;
	public int m_MaxHpGaugeWidth;
	public int m_MinHpGaugeWidth;
	public int m_HpGaugeMax;
	public float m_HpMoveWait;
	public float m_HpMoveSpeed;
	public GameObject m_HpStockRoot;
	public Image[] m_HpStock;
	public Sprite[] m_HpStockSprites;
	private float m_NowHpWidth;
	private float m_MovingHpWidth;
	private float m_HpMoveWaitTimer;
	private bool m_IsHpMove;
	private float m_HpMoveScale;
	public GameObject m_ParamRoot;
	public TextMeshProUGUI m_BtlHPTitle;
	public TextMeshProUGUI m_BtlAtkTitle;
	public TextMeshProUGUI m_BtlHitTitle;
	public TextMeshProUGUI m_BtlCritTitle;
	public List<Value> m_BtlAtk;
	public TextMeshProUGUI m_BtlHit;
	public TextMeshProUGUI m_BtlCrit;
	public GameObject m_ChainRoot;
	public TextMeshProUGUI m_ChainBtlAtk;
	public TextMeshProUGUI m_ChainBtlHit;
	public TextMeshProUGUI m_ChainBtlCrit;
	public GameObject m_GodInfoRoot;
	public TextMeshProUGUI m_GodName;
	public GameObject[] m_EngageCount;
	public TriggeredSkillListSetter m_TriggeredSkillListSetter;
	public List<Image> m_BattleStartSkillList;
	private int m_BattleStartSkillIndex;
	public List<ForceTextureSetter> m_forceTexture;
	public Animator m_Animator;
	private void Start()
	{
		m_TriggeredSkillListSetter?.HideSkillDisplay();
	}

	private void Update()
	{
		if (m_IsHpMove)
		{
			m_HpMoveWaitTimer = UnityEngine.Mathf.Max(m_HpMoveWaitTimer - UnityEngine.Time.deltaTime, 0f);
			if (m_HpMoveWaitTimer <= 0f)
			{
				float step = m_HpMoveSpeed * m_HpMoveScale * UnityEngine.Time.deltaTime;
				if (m_NowHpWidth <= m_MovingHpWidth)
				{
					m_MovingHpWidth -= step;
					if (m_MovingHpWidth <= m_NowHpWidth)
					{
						m_MovingHpWidth = m_NowHpWidth;
						m_IsHpMove = false;
					}
				}
				else
				{
					m_MovingHpWidth += step;
					if (m_NowHpWidth <= m_MovingHpWidth)
					{
						m_MovingHpWidth = m_NowHpWidth;
						m_IsHpMove = false;
					}
				}
			}
		}

		if (Combat.CombatWorld.Instance?.Skip.IsBlackout ?? false)
		{
			m_MovingHpWidth = m_NowHpWidth;
		}

		float lowerWidth;
		float upperWidth;
		UnityEngine.Color color;
		if (m_NowHpWidth <= m_MovingHpWidth)
		{
			lowerWidth = m_NowHpWidth;
			upperWidth = m_MovingHpWidth;
			color = m_DamageColor;
		}
		else
		{
			lowerWidth = m_MovingHpWidth;
			upperWidth = m_NowHpWidth;
			color = m_HealColor;
		}

		TrySetGaugeColor(m_GaugeHpMove, color);
		TrySetGaugeWidth(m_GaugeHpNow, lowerWidth);
		TrySetGaugeWidth(m_GaugeHpMove, upperWidth);
		InfoUtil.TrySetActive(m_GaugeHpMove, 0f < upperWidth);
	}

	private void SetupCommon(Force.Type forceType)
	{
		CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
		if (canvasGroup)
		{
			canvasGroup.alpha = 0f;
		}

		for (int i = 0; i < m_forceTexture.Count; i++)
		{
			m_forceTexture[i].SetTexture(forceType);
		}

		TextMeshProUGUI title;
		if (!m_IsLeft)
		{
			m_BtlAtkTitle?.transform?.parent?.gameObject?.SetActive(false);
			m_BtlHitTitle?.transform?.parent?.gameObject?.SetActive(false);
			title = m_BtlCritTitle;
		}
		else
		{
			title = m_BtlHPTitle;
		}

		title?.transform?.parent?.gameObject?.SetActive(false);
	}

	private void SetupItem(UnitItem item)
	{
		if (item == null || item.Index == 0)
		{
			InfoUtil.TrySetActive(m_ItemRoot, false);
			return;
		}

		InfoUtil.TrySetActive(m_ItemRoot, true);
		TMPro.TextMeshProUGUI itemName = m_ItemName;
		string name = item.GetData().GetName();
		if (item.IsEngraved())
		{
			using (Mess.ArgScope scope = Mess.NewArgScope)
			{
				if (item.IsRefined())
				{
					Mess.SetArgument(0, name);
					Mess.SetArgument(1, item.RefineLevel);
					Mess.SetArgument(2, Mess.CreateGodSymbleEngraveSpriteTag(item.GetEngrave().AsciiName));
					name = Mess.Get("MID_WEAPON_NAME_ENGRAVE_REFINE");
				}
				else
				{
					Mess.SetArgument(0, name);
					Mess.SetArgument(1, Mess.CreateGodSymbleEngraveSpriteTag(item.GetEngrave().AsciiName));
					name = Mess.Get("MID_WEAPON_NAME_ENGRAVE");
				}
			}
		}
		else if (item.IsRefined())
		{
			using (Mess.ArgScope scope = Mess.NewArgScope)
			{
				Mess.SetArgument(0, name);
				Mess.SetArgument(1, item.RefineLevel);
				name = Mess.Get("MID_WEAPON_NAME_REFINE");
			}
		}

		InfoUtil.TrySetText(itemName, name);
		InfoUtil.TrySetColor(m_ItemName, item.GetFontColor(true));
		GameObject itemObject = m_Item;
		ItemData itemData = item.GetData();
		bool isDrop = item.IsDrop;
		bool isEnchant = item.IsEnchant;
		InfoUtil.TrySetItemIconBase(itemObject, itemData, true, true, isDrop, isEnchant);
		InfoUtil.TrySetActive(m_Item, true);
	}

	private void SetupParam(List<string> atkList, int hit, int crit)
	{
		string empty = Mess.Get("MID_SYS_ValueEmpty");
		if (atkList == null || atkList.Count == 0)
		{
			for (int i = 0; i < m_BtlAtk.Count; i++)
			{
				if (i == m_BtlAtk.Count - 1)
				{
					InfoUtil.TrySetActive(m_BtlAtk[i].root, true);
					InfoUtil.TrySetText(m_BtlAtk[i].text, empty);
				}
				else
				{
					InfoUtil.TrySetActive(m_BtlAtk[i].root, false);
				}
			}
		}
		else
		{
			int index = 0;
			for (int i = 0; i < m_BtlAtk.Count; i++)
			{
				if (i < m_BtlAtk.Count - atkList.Count)
				{
					InfoUtil.TrySetActive(m_BtlAtk[i].root, false);
				}
				else
				{
					InfoUtil.TrySetActive(m_BtlAtk[i].root, true);
					InfoUtil.TrySetText(m_BtlAtk[i].text, atkList[index]);
					index++;
				}
			}
		}

		if (hit < 0)
		{
			InfoUtil.TrySetText(m_BtlHit, empty);
		}
		else
		{
			InfoUtil.TrySetText(m_BtlHit, hit);
		}

		if (crit >= 0)
		{
			InfoUtil.TrySetText(m_BtlCrit, crit);
		}
		else
		{
			InfoUtil.TrySetText(m_BtlCrit, empty);
		}
	}

	private void SetupBattleAtk(BattleSide.Type sideType, BattleInfo info, BattleSceneList sceneList, BattleInfoSide side)
	{
		InfoUtil.TrySetActive(m_ParamRoot, true);
		MapBattleInfoSequence.GetSequenceAttack(info, sceneList, out List<MapBattleInfoSequence.AttackInfo> attacks, info.GetFlag().Test(BattleInfo.Flags.Training));
		List<string> atkList = new List<string>();
		bool isHeal = false;
		foreach (MapBattleInfoSequence.AttackInfo attack in attacks)
		{
			if (attack.sideType == sideType && !attack.isChainAtk)
			{
				string item = attack.atkString;
				isHeal |= attack.isHeal;
				if (string.IsNullOrEmpty(item))
				{
					item = string.Format("{0}", 0);
				}

				atkList.Add(item);
			}
		}

		int hit = -1;
		int crit = -1;
		if (side != null)
		{
			hit = UnityEngine.Mathf.Clamp((int)side.Detail.SimpleHit.GetResult(side), 0, ParamClamp);
			crit = UnityEngine.Mathf.Clamp((int)side.Detail.SimpleCritical.GetResult(side), 0, ParamClamp);
		}

		SetupParam(atkList, hit, crit);
		InfoUtil.SetBattleAtkTitle(isHeal, m_BtlAtkTitle);
		if (InfoUtil.GetChainAtkParam(sideType, info, out string chainAtk, out int chainHit, out int chainCrit))
		{
			if (side == null)
			{
				chainHit = -1;
				chainCrit = -1;
			}

			SetupChainParam(chainAtk, chainHit, chainCrit);
		}
		else
		{
			InfoUtil.TrySetActive(m_ChainRoot, false);
		}
	}

	private void SetupInterference(BattleInfoSide side)
	{
		InfoUtil.TrySetActive(m_ParamRoot, true);
		int hit = UnityEngine.Mathf.Clamp((int)side.Detail.SimpleHit.GetResult(side), 0, ParamClamp);
		SetupParam(null, hit, -1);
		InfoUtil.TrySetActive(m_ChainRoot, false);
	}

	private void SetupHealAtk(BattleSide.Type sideType, BattleInfo info, BattleSceneList sceneList)
	{
		List<string> atkList = null;
		int param = 0;
		InfoUtil.TrySetActive(m_ParamRoot, true);
		if (sideType == BattleSide.Type.Offense)
		{
			InfoUtil.GetBattleAtkParam(BattleSide.Type.Offense, sceneList, out param, out atkList);
			SetupParam(atkList, ParamClamp, -1);
			BattleInfoSide offense = info.GetSide(BattleSide.Type.Offense);
			BattleInfoSide defense = info.GetSide(BattleSide.Type.Defense);
			if (offense.Unit != null && offense.Unit == defense.Unit)
			{
				m_BtlHPTitle?.transform?.parent?.gameObject?.SetActive(true);
				m_BtlAtkTitle?.transform?.parent?.gameObject?.SetActive(true);
				m_BtlHitTitle?.transform?.parent?.gameObject?.SetActive(true);
				m_BtlCritTitle?.transform?.parent?.gameObject?.SetActive(true);
			}
		}
		else
		{
			SetupParam(null, -1, -1);
		}

		InfoUtil.SetBattleAtkTitle(true, m_BtlAtkTitle, null);
		InfoUtil.TrySetActive(m_ChainRoot, false);
	}

	private void SetupParamBorder()
	{
		InfoUtil.TrySetActive(m_ParamRoot, true);
		SetupParam(null, -1, -1);
		InfoUtil.TrySetActive(m_ChainRoot, false);
	}

	private void SetupChainParam(string atk, int hit, int crit)
	{
		InfoUtil.TrySetActive(m_ChainRoot, true);
		InfoUtil.TrySetText(m_ChainBtlAtk, atk);
		InfoUtil.TrySetText(m_ChainBtlHit, hit);
		InfoUtil.TrySetText(m_ChainBtlCrit, crit);
	}

	private void SetupHpGauge(int now, int max)
	{
		InfoUtil.TrySetText(m_Hp, now);
		int maxGauge = m_HpGaugeMax;
		int clampedMax = maxGauge;
		if (max <= maxGauge)
		{
			clampedMax = max;
		}

		int unitWidth = 0;
		if (maxGauge != 0)
		{
			unitWidth = m_MaxHpGaugeWidth / maxGauge;
		}

		m_HpMoveWaitTimer = 0f;
		m_IsHpMove = false;
		float width = Mathf.Max(m_MinHpGaugeWidth, unitWidth * clampedMax);
		float nowWidth = width / max * now;
		m_NowHpWidth = nowWidth;
		m_MovingHpWidth = nowWidth;
		if (!(m_GaueRoot == null))
		{
			m_GaueRoot.GetComponent<UnityEngine.UI.LayoutElement>().preferredWidth = width;
		}

		TrySetGaugeWidth(m_GaugeHpBase, width);
		TrySetGaugeWidth(m_GaugeHpNow, m_NowHpWidth);
		TrySetGaugeWidth(m_GaugeHpMove, m_MovingHpWidth);
	}

	private void TrySetGaugeColor(GameObject gauge, Color color)
	{
		if (gauge == null)
		{
			return;
		}

		Image component = gauge.GetComponent<Image>();
		if (component == null)
		{
			return;
		}

		component.color = color;
	}

	private void TrySetGaugeWidth(GameObject gauge, float width)
	{
		if (gauge == null)
		{
			return;
		}

		RectTransform component = gauge.GetComponent<RectTransform>();
		if (component == null)
		{
			return;
		}

		Vector2 sizeDelta = component.sizeDelta;
		sizeDelta.x = width;
		component.sizeDelta = sizeDelta;
	}

	public void Setup(BattleSide.Type sideType, BattleCalculator calculator)
	{
		BattleInfo info = calculator.Info;
		BattleInfoSide side = info.GetSide(sideType);
		BattleSceneList sceneList = calculator.SceneList;
		Unit unit = side.Unit;
		Unit reverseUnit = info.GetReverseSide(sideType).Unit;
		UnitItem item = side.UnitItem;
		UnitItem item0 = info.GetSide(BattleSide.Type.Offense).UnitItem;
		bool isDestroy = MapBattleInfoRoot.IsDestroy(info);
		if ((sideType == BattleSide.Type.Defense || (uint)(sideType - 26) < 4u) && !isDestroy && (unit == null || unit == reverseUnit))
		{
			InfoUtil.TrySetActive(gameObject, false);
			return;
		}

		InfoUtil.TrySetActive(gameObject, true);
		Force.Type forceType = side.ForceType;
		if (forceType == Force.Type.Empty)
		{
			forceType = Force.Type.Enemy;
		}

		SetupCommon(forceType);
		if (isDestroy)
		{
			if (sideType != BattleSide.Type.Offense && (uint)(sideType - 2) > 23u)
			{
				App.TerrainData terrain = StructData<App.TerrainData>.Get(SingletonClass<MapImage>.Instance.Terrain.Get(side.X, side.Z));
				App.TerrainData overlap = MapOverlap.GetTerrain(side.X, side.Z);
				string terrainName;
				if (overlap == null || overlap.Index == 0 || terrain.IsRoof())
				{
					terrainName = terrain.Name;
				}
				else
				{
					terrainName = overlap.Name;
				}

				InfoUtil.TrySetText(m_CharaName, Mess.Get(terrainName));
				SetupItem(null);
				int nowHp = side.NowHp;
				int sideMaxHp = side.MaxHp;
				InfoUtil.TrySetActive(m_HpRoot, true);
				SetupHpGauge(nowHp, sideMaxHp);
				InfoUtil.SetHpStock(null, m_HpStockRoot, m_HpStock, m_HpStockSprites, forceType);
				SetupParamBorder();
				InfoUtil.SetGodName(null, null, m_GodInfoRoot, m_GodName);
				return;
			}
		}

		InfoUtil.SetUnitName(unit, m_CharaName);
		SetupItem(side.UnitItem);
		int hp = unit.Hp;
		int maxHp = unit.GetMaxHp();
		InfoUtil.TrySetActive(m_HpRoot, true);
		SetupHpGauge(hp, maxHp);
		InfoUtil.SetHpStock(unit, m_HpStockRoot, m_HpStock, m_HpStockSprites, forceType);
		if (!info.GetFlag().Test(BattleInfo.Flags.HideCombatGauge | BattleInfo.Flags.Dance))
		{
			if (isDestroy)
			{
				SetupBattleAtk(sideType, info, sceneList, null);
				InfoUtil.TrySetText(m_BtlHit, ParamClamp);
			}
			else if (MapBattleInfoRoot.IsRodInterference(side, item))
			{
				SetupInterference(side);
			}
			else if (MapBattleInfoRoot.IsRecoveryHP(sideType, sceneList) || MapBattleInfoRoot.IsRecoveryHP(BattleSide.Reverse(sideType), sceneList) || MapBattleInfoRoot.IsEngageRodBless(info, item0) || MapBattleInfoRoot.IsRodRest(item0))
			{
				SetupHealAtk(sideType, info, sceneList);
			}
			else if (MapBattleInfoRoot.IsShowParam(side, sceneList))
			{
				SetupBattleAtk(sideType, info, sceneList, side);
			}
			else if (!MapBattleInfoRoot.IsNoShowParamRod(item0))
			{
				SetupParamBorder();
			}
			else
			{
				InfoUtil.TrySetActive(m_ParamRoot, false);
				InfoUtil.TrySetActive(m_HpRoot, false);
			}
		}
		else
		{
			InfoUtil.TrySetActive(m_ParamRoot, false);
			InfoUtil.TrySetActive(m_HpRoot, false);
		}

		InfoUtil.SetGodName(unit, unit.GodUnit, m_GodInfoRoot, m_GodName);
		UpdateEngageCount(unit.EngageCount);
	}

	public void UpdateValues(int hp, int maxhp, int engageCount)
	{
		UpdateHp(hp, maxhp);
		UpdateEngageCount(engageCount);
	}

	private void UpdateHp(int hp, int maxhp)
	{
		if (maxhp <= 0)
		{
			return;
		}

		InfoUtil.TrySetText(m_Hp, hp);
		int hpGaugeMax = m_HpGaugeMax;
		m_HpMoveWaitTimer = m_HpMoveWait;
		int num = (maxhp <= hpGaugeMax) ? maxhp : hpGaugeMax;
		int num2 = (hpGaugeMax != 0) ? (m_MaxHpGaugeWidth / hpGaugeMax) : 0;
		m_IsHpMove = true;
		int num3 = Mathf.Max(m_MinHpGaugeWidth, num2 * num);
		float num4 = num3;
		if (!(m_GaueRoot == null))
		{
			LayoutElement component = m_GaueRoot.GetComponent<LayoutElement>();
			component.preferredWidth = num4;
		}

		TrySetGaugeWidth(m_GaugeHpBase, num4);
		float num5 = (num4 / (float)maxhp) * (float)hp;
		float num6 = (float)m_MaxHpGaugeWidth * 0.5f;
		m_NowHpWidth = num5;
		num5 = Mathf.Abs(num5 - m_MovingHpWidth);
		if (num6 <= num5)
		{
			num6 = Mathf.Min((num5 - num6) / num6 + 1f, 2f);
		}
		else
		{
			num6 = 1f;
		}

		m_HpMoveScale = num6;
	}

	private void UpdateEngageCount(int engageCount)
	{
		for (int i = 0; i < m_EngageCount.Length; i++)
		{
			InfoUtil.TrySetActive(m_EngageCount[i], i < engageCount);
		}
	}

	public void PushShowSkill(SkillData skillData)
	{
		if (skillData == null)
		{
			return;
		}

		if (skillData.Timing == SkillData.Timings.BattleStart && (skillData.Flag & (SkillData.Flags)0x80002) == 0)
		{
			int index = m_BattleStartSkillIndex + 1;
			if (index < m_BattleStartSkillList.Count)
			{
				m_BattleStartSkillIndex = index;
				UnityEngine.UI.Image image = m_BattleStartSkillList[m_BattleStartSkillIndex];
				InfoUtil.TrySetActive(image, true);
				image = m_BattleStartSkillList[m_BattleStartSkillIndex];
				UnityEngine.Sprite skill = GameIcon.TryGetSkill(skillData.IconLabel);
				InfoUtil.TrySetSprite(image, skill);
			}
		}

		if ((object)m_TriggeredSkillListSetter != null)
		{
			m_TriggeredSkillListSetter.PushShowSkill(skillData);
		}
	}

	public void In()
	{
		m_BattleStartSkillIndex = 0;
		foreach (UnityEngine.UI.Image image in m_BattleStartSkillList)
		{
			InfoUtil.TrySetActive(image, false);
		}

		if (!(m_Animator == null))
		{
			if (gameObject.activeInHierarchy)
			{
				UnityEngine.AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
				if (!currentAnimatorStateInfo.IsName(AnimeNamehIn))
				{
					m_Animator.Play(AnimeNamehIn);
					m_Animator.Update(0f);
				}
			}
		}
	}

	public void Out(float ntime = 0f)
	{
		if (m_Animator == null)
		{
			return;
		}

		if (!gameObject.activeInHierarchy)
		{
			return;
		}

		AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
		if (!currentAnimatorStateInfo.IsName(AnimeNameOut) && m_Animator.isActiveAndEnabled)
		{
			m_Animator.Play(AnimeNameOut, 0, ntime);
			m_Animator.Update(0f);
		}
	}

	public CombatGaugeController()
	{
		m_MaxHpGaugeWidth = 600;
		m_MinHpGaugeWidth = 30;
		m_HpGaugeMax = 60;
		m_HpMoveSpeed = 1f;
		m_HpMoveScale = 1f;
	}

	static CombatGaugeController()
	{
		AnimeNamehIn = "CombatGaugeIn";
		AnimeNameOut = "CombatGaugeOut";
		ParamClamp = 100;
	}
}
