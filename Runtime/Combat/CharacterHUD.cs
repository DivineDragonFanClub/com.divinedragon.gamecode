using App;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterHUD : MonoBehaviour
	{
		private Character _cp;
		private CombatGaugeController CombatGaugeController;
		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		public void In()
		{
			BattleCalculator calculator = CP.Record.SimCalculator;
			if (calculator == null)
			{
				return;
			}

			if (JobIntroSequence.IsExist())
			{
				return;
			}

			if (Chara.UnitInfoSequence.IsExist())
			{
				return;
			}

			if (CombatGaugeController == null)
			{
				UnityEngine.Object prefab;
				int characterSide = CP.Side;
				if (characterSide == 1)
				{
					prefab = PublicObject.GetAsset<GameObject>("CombatGaugeRight");
				}
				else if (characterSide == 0)
				{
					prefab = PublicObject.GetAsset<GameObject>("CombatGaugeLeft");
				}
				else
				{
					prefab = null;
				}

				if (prefab == null)
				{
					return;
				}

				GameObject instance = UnityEngine.Object.Instantiate(prefab, transform) as GameObject;
				CombatGaugeController = instance.GetComponent<CombatGaugeController>();
			}

			if (!CombatGaugeController)
			{
				return;
			}

			BattleInfoSide infoSide = calculator.Info.GetSide(0);
			Unit unit = infoSide.Unit;
			bool isEnemy = unit != null && unit.ForceType == Force.Type.Enemy;
			GameUserData userData = SingletonClass<GameUserData>.Instance;
			if (userData != null && userData.Chapter != null && userData.Chapter.IsFlag(ChapterData.Flags.Opposition))
			{
				if (!calculator.Info.GetFlag().Test(BattleInfo.Flags.Training))
				{
					BattleInfoSide infoSide2 = calculator.Info.GetSide(0);
					Unit unit2 = infoSide2.Unit;
					isEnemy = unit2 == null || unit2.ForceType != Force.Type.Player;
				}
			}

			BattleSide.Type sideType = (BattleSide.Type)((isEnemy ? 1 : 0) ^ (CP.Side != 0 ? 1 : 0));
			CombatGaugeController.Setup(sideType, calculator);
			TextMeshAnimation.SetAsUnscaledInChildren(CombatGaugeController.transform, true);
			CombatGaugeController.In();
		}

		private void OnDestroy()
		{
			CombatGaugeController gauge = CombatGaugeController;
			if (gauge)
			{
				Kaneko.Destroy(gauge.gameObject);
			}

			CombatGaugeController = null;
		}

		public void TryUpdateValues(int hp, int maxhp, int engageCount)
		{
			if ((object)CombatGaugeController == null)
			{
				return;
			}

			CombatGaugeController.UpdateValues(hp, maxhp, engageCount);
		}

		public void PushShowSkill(SkillData skillData)
		{
			CombatGaugeController gaugeController = CombatGaugeController;
			if ((object)gaugeController == null)
			{
				return;
			}

			gaugeController.PushShowSkill(skillData);
		}

		public void Out(float ntime = 0f)
		{
			if ((object)CombatGaugeController != null)
			{
				CombatGaugeController.Out(ntime);
			}
		}

		public CharacterHUD()
		{
		}
	}
}
