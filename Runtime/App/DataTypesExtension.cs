using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public static class DataTypesExtension
	{
		private static readonly string[] DifficultyMidTable = new string[3]
		{
			"MID_SYS_Difficulty_Normal",
			"MID_SYS_Difficulty_Hard",
			"MID_SYS_Difficulty_Lunatic"
		};
		private static readonly string[] GameModeMidTable = new string[3]
		{
			"MID_SYS_Mode_Casual",
			"MID_SYS_Mode_Classic",
			"MID_SYS_Mode_Phoenix"
		};
		private static readonly string[] GrowModeMidTable = new string[2]
		{
			"MID_SYS_Grow_Random",
			"MID_SYS_Grow_Fixed"
		};
		private static readonly string[] DifficultyLabelTable = new string[3]
		{
			"N",
			"H",
			"L"
		};
		private static readonly string[] GameModeLabelTable = new string[3]
		{
			"CA",
			"CL",
			"PX"
		};

		[MethodImpl((MethodImplOptions)256)]
		public static bool IsNullOrEmpty(this string str)
		{
			return string.IsNullOrEmpty(str);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T TryGetComponent<T>(this GameObject go)
			where T : Component
		{
			T component = null;
			if (go != null && go.TryGetComponent(out component))
			{
				return component;
			}
			return null;
		}
	}
}
