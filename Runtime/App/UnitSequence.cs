using System;
using UnityEngine;

namespace App
{
	public class UnitSequence : SingletonScriptableObject<UnitSequence>
	{
		[Serializable]
		public struct Action
		{
			public UnitAnim.Types 起動モーション;
			public UnitAnim.Types 常駐モーション;
			public bool 正面回転;
		}

		[SerializeField]
		public Action 待機中;
	}
}
