namespace App
{
	public class CapabilityDefinition
	{

		public const int Num = 11;
		public const int CcNum = 8;
		public const int GrowNum = 9;
		private static readonly string[] Names = new string[11]
		{
			"MID_SYS_HP",
			"MID_SYS_Str",
			"MID_SYS_Tec",
			"MID_SYS_Spd",
			"MID_SYS_Lck",
			"MID_SYS_Def",
			"MID_SYS_Mag",
			"MID_SYS_Res",
			"MID_SYS_Phy",
			"MID_SYS_Vis",
			"MID_SYS_Mov"
		};
		private static readonly string[] Helps = new string[11]
		{
			"MID_H_INFO_HP",
			"MID_H_INFO_Str",
			"MID_H_INFO_Tec",
			"MID_H_INFO_Spd",
			"MID_H_INFO_Lck",
			"MID_H_INFO_Def",
			"MID_H_INFO_Mag",
			"MID_H_INFO_Res",
			"MID_H_INFO_Phy",
			"MID_H_INFO_Vis",
			"MID_H_INFO_Mov"
		};

		public CapabilityDefinition()
		{
		}
	}
}
