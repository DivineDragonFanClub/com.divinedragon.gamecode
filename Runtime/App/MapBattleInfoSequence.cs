using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace App
{
	internal class MapBattleInfoSequence : MonoBehaviour
	{
		public class AttackInfo
		{

			public BattleSide.Type sideType { get; private set; }
			public string atkString { get; private set; }
			public bool isHeal { get; private set; }
			public bool isChainAtk { get; private set; }
		}

		public static void GetSequenceAttack(BattleInfo info, BattleSceneList sceneList, out List<AttackInfo> attacks, bool isSeparator = false)
{attacks = default;}	}
}
