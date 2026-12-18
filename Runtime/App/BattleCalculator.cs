using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App
{
	public class BattleCalculator : IDisposable
	{

		public enum Mode
		{
			Battle,
			JobIntro,
			ClassChange
		}

		public enum Attributes
		{
			None,
			Physical,
			Magic
		}
		private Mode m_Mode;
		private BattleInfo m_Info;
		private BattleSceneList m_SceneList;
		private static readonly string[] CannonConditions = new string[1]
		{
			"砲台"
		};
		private static readonly string[] DanceConditions = new string[1]
		{
			"踊り"
		};
		private static readonly string[] EngageSummon3 = new string[1]
		{
			"☆3"
		};
		private static readonly string[] EngageSummon5 = new string[1]
		{
			"☆5"
		};
		public BattleInfo Info
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Info;
			}
		}

		public BattleSceneList SceneList
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_SceneList;
			}
		}

		public void Dispose()
		{
		}

		public Mode GetMode()
		{
			return m_Mode;
		}

		public Unit GetUnit(int index)
		{
			return m_Info.GetSide((BattleSide.Type)index).Unit;
		}

		public Unit GetUnit(BattleSide.Type side)
		{
			return m_Info.GetSide(side).Unit;
		}

		public BattleSide.Type GetDeadSide()
		{
			foreach (BattleScene scene in m_SceneList)
			{
				if (scene.GetKind() == BattleScene.Kind.Dead)
				{
					return scene.Side;
				}
			}

			foreach (BattleInfoSide side in m_Info.GetMainUnitEnum())
			{
				if (side.Unit.Hp == 0)
				{
					return side;
				}
			}

			return BattleSide.Type.None;
		}

		public bool IsMultiBattle()
		{
			return m_Info.IsFlag((BattleInfo.Flags)0x100);
		}

		public bool IsCombatGrow()
		{
			if (!m_Info.GetFlag().Test((BattleInfo.Flags)0x100))
			{
				if (!m_Info.GetFlag().Test((BattleInfo.Flags)0xe00))
				{
					return !m_Info.GetFlag().Test((BattleInfo.Flags)0x2000000);
				}
			}

			return false;
		}

		public string[] GetAssetConditions(BattleSide.Type sideType)
		{
			if (sideType == BattleSide.Type.Offense && m_Info.IsFlag((BattleInfo.Flags)0xe00))
			{
				return CannonConditions;
			}

			if (sideType == BattleSide.Type.Offense && m_Info.IsFlag((BattleInfo.Flags)0x10))
			{
				return DanceConditions;
			}

			if (sideType != BattleSide.Type.Offense)
			{
				return null;
			}

			if (!m_Info.IsFlag((BattleInfo.Flags)0x1000))
			{
				return null;
			}

			string pid = string.Empty;
			Unit unit = m_Info.GetSide(BattleSide.Type.Offense).Unit;
			if (unit != null)
			{
				pid = unit.Pid;
			}

			if (!pid.Contains("ヴェロニカ"))
			{
				return null;
			}

			if (m_Info.SummonRank != (PersonData.Ranks)1)
			{
				return EngageSummon5;
			}

			return EngageSummon3;
		}

		static BattleCalculator()
		{
			CannonConditions = new string[1]
			{
				"砲台"
			};
			DanceConditions = new string[1]
			{
				"踊り"
			};
			EngageSummon3 = new string[1]
			{
				"☆3"
			};
			EngageSummon5 = new string[1]
			{
				"☆5"
			};
		}
	}
}
