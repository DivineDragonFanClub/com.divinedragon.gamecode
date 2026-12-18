using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace App
{
	public class LaterTalkSetter : MonoBehaviour
	{

		public class UnitData
		{
			public Unit Marriage { get; set; }
			public int MapDegree { get; set; }
		}

		public UnitData CurrentUnit
		{
			get
{return default;}		}
	}
}
