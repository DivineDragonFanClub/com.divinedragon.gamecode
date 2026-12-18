using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using App;
using UnityEngine;

namespace Combat
{
	public sealed class CombatSequence : SingletonProcInst<CombatSequence>
	{
		public BattleCalculator Calculator { get; private set; }

		protected override void OnCreate()
		{
			RenderManager.PushRenderScale("コンバット解像度");
		}

		protected override void OnDispose()
		{
			RenderManager.PopRenderScale();
		}

		protected override void OnPersistent()
		{
		}

		public void ToMainBgm()
		{
			GameSound.FieldBgm_ToMainBattleBgm(Calculator, false);
		}
	}
}
