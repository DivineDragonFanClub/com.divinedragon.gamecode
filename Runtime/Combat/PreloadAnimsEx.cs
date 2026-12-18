using System.Collections.Generic;

namespace Combat
{
	internal static class PreloadAnimsEx
	{
		public static bool not(this PreloadAnims lhs, PreloadAnims rhs)
		{
			return (rhs & lhs) == 0;
		}

		public static bool has(this PreloadAnims lhs, PreloadAnims rhs)
		{
			return (rhs & lhs) != 0;
		}

		public static bool IsFullLoadable(this PreloadAnims f)
		{
			return ((byte)((ulong)f >> 62) & 1) != 0;
		}

		public static PreloadAnims HashToBit(int hash)
		{
			switch (hash)
			{
				case -0x64cbc30a:
					return PreloadAnims.RunLoop;
				case -0x6249a1f3:
					return PreloadAnims.EvasionL;
				case -0x740d72e4:
					return PreloadAnims.Attack2;
				case -0x73d05908:
					return PreloadAnims.RunStart;
				case -0x622edd34:
					return PreloadAnims.DamageMidB;
				case -0x56203bfa:
					return PreloadAnims.Special1;
				case -0x530f334a:
					return PreloadAnims.AttackC;
				case -0x46e4d33a:
					return PreloadAnims.RelaxLoop;
				case -0x42e72e4f:
					return PreloadAnims.WinLoop;
				case -0x240bcaf7:
					return PreloadAnims.Start;
				case -0x14608cb6:
					return PreloadAnims.Guard;
				case -0x395bea4f:
					return PreloadAnims.DieR;
				case -0x24ecfa2b:
					return PreloadAnims.DieB;
				case -0x809805c:
					return PreloadAnims.ParryR;
				case -0x5cc4eb8:
					return PreloadAnims.Engage1;
				case 1:
					return PreloadAnims.Attack12345;
				case 2:
					return PreloadAnims.DamageMidBUD;
				case 3:
					return PreloadAnims.DieBLR;
				case 4:
					return PreloadAnims.EvasionBLR;
				case 5:
					return PreloadAnims.ParryLR;
				case -0x30a4276:
					return PreloadAnims.Attack3;
				case 0xd16b2c9:
					return PreloadAnims.DamageMidDU;
				case 0x143dd064:
					return PreloadAnims.Engage3;
				case 0x159618bf:
					return PreloadAnims.Attack5;
				case 0xdf942c7:
					return PreloadAnims.ParryL;
				case 0x12fbdca6:
					return PreloadAnims.Attack1;
				case 0x1ff6f12c:
					return PreloadAnims.Dive;
				case 0x2e14b7ef:
					return PreloadAnims.Win;
				case 0x2f234971:
					return PreloadAnims.AttackT;
				case 0x347fb12b:
					return PreloadAnims.DamageMidUD;
				case 0x3cab28d2:
					return PreloadAnims.DieL;
				case 0x5a9948eb:
					return PreloadAnims.DamageHigh;
				case 0x62912829:
					return PreloadAnims.Attack4;
				case 0x55694079:
					return PreloadAnims.Idle;
				case 0x47b10ddc:
					return PreloadAnims.HoveringLoop;
				case 0x633ae0f2:
					return PreloadAnims.Engage2;
				case 0x67b9636e:
					return PreloadAnims.EvasionR;
				case 0x6c18e529:
					return PreloadAnims.Ready;
				case 0x790d6c2a:
					return PreloadAnims.Repelled;
				case 0x7a0e730a:
					return PreloadAnims.EvasionB;
				default:
					return 0;
			}
		}

		public static List<string> GetAllPreloadNames()
		{
			List<string> list = new List<string>();
			list.Add("Attack1");
			list.Add("Attack2");
			list.Add("Attack3");
			list.Add("Attack4");
			list.Add("Attack5");
			list.Add("AttackC");
			list.Add("AttackT");
			list.Add("DamageHigh");
			list.Add("DamageMidB");
			list.Add("DamageMidDU");
			list.Add("DamageMidUD");
			list.Add("DieB");
			list.Add("DieL");
			list.Add("DieR");
			list.Add("Dive");
			list.Add("Engage1");
			list.Add("Engage2");
			list.Add("Engage3");
			list.Add("EvasionB");
			list.Add("EvasionL");
			list.Add("EvasionR");
			list.Add("Guard");
			list.Add("HoveringLoop");
			list.Add("IdleDying");
			list.Add("IdleNormal");
			list.Add("ParryL");
			list.Add("ParryR");
			list.Add("Ready");
			list.Add("RelaxLoop");
			list.Add("Repelled");
			list.Add("RunLoop");
			list.Add("RunStart");
			list.Add("Special1");
			list.Add("Start");
			list.Add("Win");
			list.Add("WinLoop");
			return list;
		}
	}
}
