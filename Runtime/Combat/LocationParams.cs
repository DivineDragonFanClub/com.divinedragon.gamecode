using App;
using UnityEngine;

namespace Combat
{
	public class LocationParams : MonoBehaviour
	{
		public enum LocateStyle
		{
			Combat = 0,
			CombatWin = 1,
			Cannon = 2,
			EngageAtk = 3,
			Detail = 4,
			LaterTalk = 5,
			Num = 6,
			None = -1,
			Engage = -2
		}

		public enum UnitType
		{
			Walk,
			Horce,
			Pegasus,
			Dragon,
			Num
		}

		public enum EmblemType
		{
			Normal,
			Sigurd,
			Flying,
			Num
		}

		public enum DataType
		{
			Distance,
			Degree1,
			Degree2,
			Height,
			Num
		}

		public static LocationParams Instance;
		public float[] EmblemPos;
		public float FlyWinThreshold;
		public bool LookCenter;
		private static GameParam.Holder s_RefletDegree = new GameParam.Holder("ユニット詳細_ルフレ角度");
		private void Awake()
		{
			Instance = this;
		}

		public static int GetIndex(LocateStyle l, UnitType u, EmblemType e, DataType d)
		{
			int styleOffset = 0;
			if (((int)l & -2) != 4)
			{
				styleOffset = (int)l * 48;
			}

			return (int)u * 12 + (int)e * 4 + (int)d + styleOffset;
		}

		public static float GetEmblemGroundLevel(Character master, Character emblem)
		{
			if (Instance == null)
			{
				return master.GroundLevel;
			}

			(float, float, float, UnitType, EmblemType) values = GetValues(master, emblem, LocateStyle.Combat);
			return values.Item3 + master.GroundLevel;
		}

		public static void LocateEmblem(Character master, Character emblem, Vector3 masterPos, Vector3 masterDir, LocateStyle style)
		{
			if ((int)style < 0 || Instance == null)
			{
				if (style != LocateStyle.Engage)
				{
					return;
				}

				emblem.transform.position = masterPos;
				emblem.transform.forward = masterDir;
				return;
			}

			(float, float, float, UnitType, EmblemType) values = GetValues(master, emblem, style);
			Vector3 forward = master.transform.forward;
			float angle;
			if (style == LocateStyle.CombatWin && ((int)values.Item4 & -2) == 2)
			{
				Transform rideTrans = master.Joint.c_trans_ride;
				if (rideTrans != null)
				{
					rideTrans = rideTrans.Find("c_hip_ride_jnt");
					if (rideTrans != null)
					{
						Vector3 rideForward = rideTrans.forward;
						FXZ fxz = rideForward;
						forward = fxz;
						if ((int)master.Builder.Appearance.Race == 5)
						{
							forward = Quaternion.Euler(0f, -90f, 0f) * forward;
						}
					}
				}

				forward = Vector3.Normalize(forward);
				angle = Side.IsPlayerSide(master.Side) ? -values.Item1 : values.Item1;
			}
			else
			{
				forward = Vector3.Normalize(forward);
				angle = values.Item1;
				if (style != LocateStyle.EngageAtk)
				{
					angle = Side.IsPlayerSide(master.Side) ? -values.Item1 : values.Item1;
				}
			}

			Vector3 rotated = Quaternion.Euler(0f, angle, 0f) * forward;
			Vector3 up = Vector3.up;
			float offsetX = values.Item2 * rotated.x + values.Item3 * up.x;
			float offsetY = values.Item2 * rotated.y + values.Item3 * up.y;
			float offsetZ = values.Item2 * rotated.z + values.Item3 * up.z;
			up = Vector3.up;
			float radius = 0.5f;
			if (values.Item5 != EmblemType.Normal)
			{
				radius = 1f;
			}

			int mask = Layer.Mask.Objects | Layer.Mask.Border;
			Vector3 checkPos = new Vector3(up.x * 1.5f + masterPos.x + offsetX, up.y * 1.5f + masterPos.y + offsetY, up.z * 1.5f + masterPos.z + offsetZ);
			if (Physics.CheckSphere(checkPos, radius, mask))
			{
				Vector3 flipped = Quaternion.Euler(0f, -angle, 0f) * forward;
				up = Vector3.up;
				float flippedX = values.Item2 * flipped.x + values.Item3 * up.x;
				float flippedY = values.Item2 * flipped.y + values.Item3 * up.y;
				float flippedZ = values.Item2 * flipped.z + values.Item3 * up.z;
				up = Vector3.up;
				Vector3 flippedPos = new Vector3(up.x * 1.5f + masterPos.x + flippedX, up.y * 1.5f + masterPos.y + flippedY, up.z * 1.5f + masterPos.z + flippedZ);
				if (!Physics.CheckSphere(flippedPos, radius, mask))
				{
					offsetX = flippedX;
					offsetY = flippedY;
					offsetZ = flippedZ;
				}
			}

			if (Instance.LookCenter)
			{
				offsetX *= 0.5f;
				offsetY *= 0.5f;
				offsetZ *= 0.5f;
				master.transform.position = new Vector3(masterPos.x - offsetX, masterPos.y - offsetY, masterPos.z - offsetZ);
			}

			emblem.transform.position = new Vector3(masterPos.x + offsetX, masterPos.y + offsetY, masterPos.z + offsetZ);
			emblem.transform.forward = masterDir;
		}

		private static (float, float, float, UnitType, EmblemType) GetValues(Character master, Character emblem, LocateStyle style)
		{
			UnitType unitType = UnitType.Walk;
			EmblemType emblemType = EmblemType.Normal;
			if (style == LocateStyle.EngageAtk)
			{
				string identifier = master.GameStatus.EmblemIdentifier;
				if (identifier != null)
				{
					if (identifier == "Ede")
					{
						uint sideIndex = (uint)(emblem.Side - 8);
						unitType = sideIndex switch
						{
							0 => UnitType.Walk,
							1 => UnitType.Horce,
							2 => UnitType.Pegasus,
							3 => UnitType.Dragon,
							4 => UnitType.Walk,
							5 => UnitType.Horce,
							_ => UnitType.Walk,
						};
						emblemType = EmblemType.Flying;
					}
					else
					{
						emblemType = identifier == "Chr" ? EmblemType.Sigurd : EmblemType.Normal;
					}
				}
			}
			else
			{
				uint raceIndex = (uint)((int)master.Builder.Appearance.Race - 2);
				unitType = raceIndex switch
				{
					0 => UnitType.Horce,
					1 => UnitType.Horce,
					2 => UnitType.Dragon,
					3 => UnitType.Pegasus,
					4 => UnitType.Pegasus,
					_ => UnitType.Walk,
				};
				if (emblem != null && emblem.Builder.Appearance.IsRide)
				{
					emblemType = emblem.Builder.IsFlying ? EmblemType.Flying : EmblemType.Sigurd;
				}
			}

			float degree = Instance.EmblemPos[GetIndex(style, unitType, emblemType, DataType.Degree1)];
			float distance = Instance.EmblemPos[GetIndex(style, unitType, emblemType, DataType.Distance)];
			float height = Instance.EmblemPos[GetIndex(style, unitType, emblemType, DataType.Height)];
			if (style == LocateStyle.Detail)
			{
				if (emblem != null)
				{
					CharacterAsset head = emblem.Builder.Appearance[2];
					string headName = null;
					if (head != null)
					{
						headName = head.Name;
					}

					if (headName == "uHead_c513")
					{
						degree = s_RefletDegree.GetFloat();
					}
				}
			}

			return (degree, distance, height, unitType, emblemType);
		}

		public LocationParams()
		{
		}
	}
}
