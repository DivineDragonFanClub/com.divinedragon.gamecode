using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class TerrainData : StructData<TerrainData>
	{
		public enum Commands
		{
			None,
			TorchOn,
			TorchOff
		}

		public enum Layers
		{
			Lower,
			Upper
		}

		public enum Prohibitions
		{
			None,
			All,
			Ground,
			Near
		}

		public enum Destroyers
		{
			None,
			Player,
			Enemy
		}

		[Flags]
		public enum Flags
		{
			Door = 1,
			Treasure = 2,
			Visit = 4,
			BowCannon = 8,
			MagicCannon = 0x10,
			FireCannon = 0x20,
			NoShadow = 0x80,
			FootSmoke = 0x100,
			FootPrint = 0x200,
			Roof = 0x400,
			SightMasking = 0x800,
			NotStun = 0x1000,
			NotEngageAdd = 0x2000,
			FlyEnable = 0x4000,
			EngageHeal = 0x8000,
			NotTarget = 0x10000,
			NotWarp = 0x20000,
			DamageHalfDisplay = 0x40000,
			HideBreakIcon = 0x80000,
			ShowPhaseIcon = 0x100000,
			Immobile = 0x20000000,
			Minimap = 0x40000000,
			HelpSpot = int.MinValue
		}

		public string Tid { get; private set; }
		public string Name { get; private set; }
		public string CostName { get; private set; }
		public int CostType { get; private set; }
		public Layers Layer { get; private set; }
		public Prohibitions Prohibition { get; private set; }
		public Commands Command { get; private set; }
		public byte Sight { get; private set; }
		public Destroyers Destroyer { get; private set; }
		public int Hp_N { get; private set; }
		public int Hp_H { get; private set; }
		public int Hp_L { get; private set; }
		public sbyte Defense { get; private set; }
		public sbyte Avoid { get; private set; }
		public sbyte PlayerDefense { get; private set; }
		public sbyte EnemyDefense { get; private set; }
		public sbyte PlayerAvoid { get; private set; }
		public sbyte EnemyAvoid { get; private set; }
		public sbyte Heal { get; private set; }
		public byte Life { get; private set; }
		public byte MoveCost { get; private set; }
		public byte FlyCost { get; private set; }
		public sbyte MoveFirst { get; private set; }
		public float Offset { get; private set; }
		public byte ColorR { get; private set; }
		public byte ColorG { get; private set; }
		public byte ColorB { get; private set; }
		public Color Color { get; private set; }
		public string ChangeTid { get; private set; }
		public string ChangeEncount { get; private set; }
		public float Height { get; private set; }
		public string PutEffect { get; private set; }
		public string Minimap { get; private set; }
		public string CannonSkill { get; private set; }
		public byte CannonShellsN { get; private set; }
		public byte CannonShellsH { get; private set; }
		public byte CannonShellsL { get; private set; }
		public Flags Flag { get; private set; }
		public byte PutAllow { get; private set; }
		public string AsciiName { get; private set; }

		public static void Load()
		{
			StructData<TerrainData>.Load("Terrain", "地形", null);
		}

		public bool IsRoof()
		{
			return (Flag & Flags.Roof) != 0;
		}

		public bool IsFlyEnable()
		{
			return (Flag & Flags.FlyEnable) != 0;
		}

		public bool IsNotTarget()
		{
			return (Flag & (Flags.NotTarget | Flags.Immobile)) != 0;
		}

		public bool IsImmobile()
		{
			return (Flag & Flags.Immobile) != 0;
		}

		public override void OnBuild()
		{
			Color = new Color32(ColorR, ColorG, ColorB, byte.MaxValue);
			AsciiName = Name.Substring(5);
		}

		public override void OnCompleted()
		{
			if (StructTemplate<TerrainCostData>.IsExist())
			{
				CostType = StructData<TerrainCostData>.GetIndex(CostName);
			}
			else
			{
				CostType = 0;
			}

			if (Tid == "TID_加勢マス")
			{
				Flag |= Flags.HelpSpot;
				if (!String.IsNullOrEmpty(Minimap))
				{
					Flag |= Flags.Minimap;
				}
			}
			else if (!String.IsNullOrEmpty(Minimap))
			{
				Flag |= Flags.Minimap;
			}

			if (CostType != 0)
			{
				return;
			}

			Flag |= Flags.Immobile;
		}

		public TerrainData()
		{
			;
		}
	}
}
