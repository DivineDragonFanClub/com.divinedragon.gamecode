using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class UnitUtil
	{
		public enum DieType
		{
			None,
			Casual,
			Exist,
			Die
		}

		public static int GetRoundGrow(int percent)
		{
			return UnityEngine.Mathf.Max((percent + 50) / 100, 0);
		}

		public static Unit GetVisionOwner(Unit visionUnit)
		{
			if (visionUnit != null)
			{
				return visionUnit.GetVisionOwner();
			}

			return null;
		}

		public static DieType GetDieType(Unit unit)
		{
			string message = null;
			if (SingletonClass<MapSituation>.Instance)
			{
				if (unit != null && unit.Force != null && unit.Force.ForceType == Force.Type.Player)
				{
					string footer = unit.GetAsciiName();
					if (TryGetExistMessage(out message, "MID_DIE_NULL_", footer))
					{
						return DieType.None;
					}

					SkillData forceDeath = StructData<SkillData>.TryGet("SID_強制死亡");
					if (forceDeath == null || !unit.MaskSkill.Test(forceDeath))
					{
						if (unit.Person.IsHero())
						{
							GameUserData userData = SingletonClass<GameUserData>.Instance;
							if (userData.Status.Test((GameUserData.Statuses)0x20) && userData.Chapter.GmapSpotEncount != (GmapSpot.EncountType)1)
							{
								return DieType.Casual;
							}

							if (SingletonClass<GameUserData>.Instance.Chapter.Cid == "CID_M002")
							{
								return DieType.None;
							}

							return DieType.Die;
						}

						if (SingletonClass<MapSituation>.Instance.IsResurrect())
						{
							return DieType.Casual;
						}

						if (unit.IsExistDie())
						{
							return DieType.Exist;
						}
					}
				}

				return DieType.Die;
			}

			return DieType.None;
		}

		private static bool TryGetExistMessage(out string mid, string label, string footer)
		{
			mid = string.Concat(label, "_", footer);
			if (Mess.IsExist(mid))
			{
				return true;
			}

			return Mess.IsExist(mid + "_#001");
		}

		public UnitUtil()
		{
		}
	}
}
