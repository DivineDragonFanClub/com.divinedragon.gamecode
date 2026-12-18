using System;
using System.Collections.Generic;

namespace App
{
	public class UnitRecord
	{

		public enum Kinds
		{
			None = 0,
			SortieCount = 1,
			NoSortieCount = 2,
			ContinuousSortieCount = 3,
			ContinuousNoSortieCount = 4,
			ChallengeSortieCount = 5,
			MvpCount = 6,
			BattleCount = 7,
			KillCount = 8,
			DeadChapter = 9,
			DeadFlag = 10,
			MapKillCount = 11,
			MapCriticalCount = 12,
			MapHealCount = 13,
			MapBreakCount = 14,
			MapDamage = 15,
			MapReciveHealCount = 16,
			MapReciveDamage = 17,
			MapLevelUpCount = 18,
			MapEngageCount = 19,
			MapDeadCount = 20,
			MapBattleExpGiveCount = 21,
			MapDestroyExpCount = 22,
			MapRodExpCount = 23,
			MapInterferenceExpCount = 24,
			MapDanceExpCount = 25,
			MapReciveAttackCount = 26,
			MapLastTarget = 27,
			MapCompletedHP = 28,
			MapGuardCount = 29,
			MapEfficacyAttackCount = 30,
			MapPoisionAttackCount = 31,
			MapSmashAttackCount = 32,
			MapSkillCount = 33,
			MapReciveSkillCount = 34,
			MapDirectAttackCount = 35,
			MapIndirectAttackCount = 36,
			MapEngageAttackCount = 37,
			MapChainAttackCount = 38,
			MapChainGuardCount = 39,
			MapUseItemCount = 40,
			MapMoveDistance = 41,
			MapFixedCont = 42,
			Num = 43,
			MapBegin = 11,
			MapEnd = 42
		}

		private const int Version = 4;
		private static readonly string[] s_Names = new string[]
		{
			"無し",
			"出撃回数",
			"非出撃回数",
			"連続出撃回数",
			"連続非出撃回数",
			"やり込み出撃回数",
			"MVP取得回数",
			"総戦闘回数",
			"総撃破回数",
			"死亡章",
			"死亡フラグ",
			"与撃破回数",
			"与必殺回数",
			"与回復回数",
			"与ブレイク回数",
			"与ダメージ数",
			"被回復回数",
			"被ダメージ数",
			"レベルアップ回数",
			"エンゲージ回数",
			"死亡回数",
			"与戦闘経験累積数",
			"撃破経験累積数",
			"杖経験取累積数",
			"妨害杖経験累積数",
			"踊り経験累積数",
			"被攻撃累積数",
			"最終戦闘相手",
			"クリア時HP",
			"ガード回数",
			"与特効回数",
			"与毒付与回数",
			"与スマッシュ攻撃回数",
			"スキル発動回数",
			"被スキル発動回数",
			"直接攻撃回数",
			"間接攻撃回数",
			"エンゲージ技回数",
			"チェインアタック回数",
			"チェインガード回数",
			"アイテム使用回数",
			"移動距離",
			"待機回数"
		};
		private static Dictionary<Kinds, int> s_Keys = new Dictionary<Kinds, int>();
		private static Dictionary<int, Kinds> s_Kinds = new Dictionary<int, Kinds>();
		private int[] m_Values;
		public static void Initialize()
		{
			s_Keys.Clear();
			s_Kinds.Clear();
			for (int i = 0; i < (int)Kinds.Num; i++)
			{
				int hash = Ut.Hash_FNV_1(s_Names[i]);
				s_Keys.Add((Kinds)i, hash);
				s_Kinds.Add(hash, (Kinds)i);
			}
		}

		public UnitRecord()
		{
			m_Values = new int[(int)Kinds.Num];
		}

		public void Clear()
		{
			for (int i = 0; i < (int)Kinds.Num; i++)
			{
				m_Values[i] = 0;
			}
		}
	}
}
