using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using App;
using UnityEngine;

namespace Combat
{
	public class EngageSequence : ProcInst
	{

		public enum Mode
		{
			NotWork,
			Engage,
			EngagePlus
		}
		private (PreloadAnims, int) m_EngageType;
		public static Mode GetMode()
		{
			EngageSequence sequence = Proc.FindByClass<EngageSequence>();
			if (sequence == null)
			{
				return Mode.NotWork;
			}

			if (sequence.m_EngageType.Item1 == PreloadAnims.Engage2)
			{
				return Mode.EngagePlus;
			}

			return Mode.Engage;
		}

		public static bool IsExist()
		{
			return Proc.FindByClass<EngageSequence>() != null;
		}
	}
}
