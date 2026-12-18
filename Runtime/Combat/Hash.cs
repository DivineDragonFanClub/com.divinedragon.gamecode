namespace Combat
{
	public static class Hash
	{
		public const int Attack1 = 318495910;
		public const int Attack2 = -1947038436;
		public const int Attack3 = -51004022;
		public const int Attack4 = 1653680169;
		public const int Attack5 = 362158271;
		public const int AttackC = -1393505098;
		public const int AttackT = 790841713;
		public const int DamageHigh = 1519995115;
		public const int DamageMidB = -1647238452;
		public const int DamageMidDU = 219591369;
		public const int DamageMidUD = 880783659;
		public const int DieB = -619510315;
		public const int DieL = 1017850066;
		public const int DieR = -962325071;
		public const int Dive = 536277292;
		public const int Engage1 = -97275576;
		public const int Engage2 = 1664803058;
		public const int Engage3 = 339595364;
		public const int EvasionB = 2047767306;
		public const int EvasionL = -1648992755;
		public const int EvasionR = 1740202862;
		public const int Guard = -341871798;
		public const int HoveringLoop = 1202785756;
		public const int Idle = 1432961145;
		public const int ParryL = 234439367;
		public const int ParryR = -134840412;
		public const int Ready = 1813570857;
		public const int RelaxLoop = -1189401402;
		public const int Repelled = 2030922794;
		public const int RunLoop = -1691075338;
		public const int RunStart = -1943034120;
		public const int Special1 = -1444953082;
		public const int Start = -604752631;
		public const int Win = 773109743;
		public const int WinLoop = -1122446927;
		public const int AttackAll = 1;
		public const int DamageMidAll = 2;
		public const int DieAll = 3;
		public const int EvasionAll = 4;
		public const int ParryAll = 5;
		public static readonly int PlaybackRate = UnityEngine.Animator.StringToHash("PlaybackRate");
		public static readonly int IsRunning = UnityEngine.Animator.StringToHash("IsRunning");
		public static readonly int Dying = UnityEngine.Animator.StringToHash("Dying");
		public static readonly int FacialNormal = UnityEngine.Animator.StringToHash("Normal");
		public static readonly int FacialPain = UnityEngine.Animator.StringToHash("Pain");
		public static readonly int FacialDie = UnityEngine.Animator.StringToHash("Die");

		public static int ToHash(string name)
		{
			return UnityEngine.Animator.StringToHash("Base Layer." + name);
		}

		public static string ToName(int hash)
		{
			switch (hash)
			{
				case Attack1:
					return "Attack1";
				case Attack2:
					return "Attack2";
				case Attack3:
					return "Attack3";
				case Attack4:
					return "Attack4";
				case Attack5:
					return "Attack5";
				case AttackC:
					return "AttackC";
				case AttackT:
					return "AttackT";
				case DamageHigh:
					return "DamageHigh";
				case DamageMidB:
					return "DamageMidB";
				case DamageMidDU:
					return "DamageMidDU";
				case DamageMidUD:
					return "DamageMidUD";
				case DieB:
					return "DieB";
				case DieL:
					return "DieL";
				case DieR:
					return "DieR";
				case Dive:
					return "Dive";
				case Engage1:
					return "Engage1";
				case Engage2:
					return "Engage2";
				case Engage3:
					return "Engage3";
				case EvasionB:
					return "EvasionB";
				case EvasionL:
					return "EvasionL";
				case EvasionR:
					return "EvasionR";
				case Guard:
					return "Guard";
				case HoveringLoop:
					return "HoveringLoop ";
				case Idle:
					return "Idle";
				case ParryL:
					return "ParryL";
				case ParryR:
					return "ParryR";
				case Ready:
					return "Ready";
				case RelaxLoop:
					return "RelaxLoop";
				case Repelled:
					return "Repelled";
				case RunLoop:
					return "RunLoop";
				case RunStart:
					return "RunStart";
				case Special1:
					return "Special1";
				case Start:
					return "Start";
				case Win:
					return "Win";
				case WinLoop:
					return "WinLoop";
				case AttackAll:
					return "AttackAll";
				case DamageMidAll:
					return "DamageMidAll";
				case DieAll:
					return "DieAll";
				case EvasionAll:
					return "EvasionAll";
				case ParryAll:
					return "ParryAll";
				default:
					return hash.ToString();
			}
		}
	}
}
