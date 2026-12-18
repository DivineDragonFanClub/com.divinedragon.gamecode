using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace App
{
	public class ItemData : StructData<ItemData>
	{
		public enum Kinds
		{
			None = 0,
			Sword = 1,
			Lance = 2,
			Axe = 3,
			Bow = 4,
			Dagger = 5,
			Magic = 6,
			Rod = 7,
			Fist = 8,
			Special = 9,
			Tool = 10,
			Shield = 11,
			Accessory = 12,
			Precious = 13,
			RefineIron = 14,
			RefineSteel = 15,
			RefineSilver = 16,
			PieceOfBond = 17,
			Gold = 18,
			Num = 19,
			WeaponNum = 10
		}

		public enum Attrs
		{
			None,
			Physical,
			Magic
		}

		public enum WeaponAttrs
		{
			None,
			Fire,
			Thunder,
			Wind,
			Ice,
			Light,
			Dark
		}

		[Flags]
		public enum Flags
		{
			Rarity = 1,
			NotTrade = 2,
			CanUse = 4,
			OnlyChapter = 8,
			OnlyEnemy = 0x10,
			OnlyMale = 0x20,
			OnlyFemale = 0x40,
			Engage = 0x80,
			IgnoreWeaponLevel = 0x100,
			Unpublic = 0x200,
			NotEntrust = 0x400,
			InvertInteract = 0x800,
			Download = 0x1000,
			KeyDoor = 0x2000,
			KeyTreasureBox = 0x4000,
			AIUnequipable = 0x8000,
			ReverseAttribute = 0x10000,
			LunchBox = 0x20000,
			SimpleHelp = 0x40000,
			RangeTarget = 0x80000,
			IgnoreCombat = 0x100000,
			ForcedCombat = 0x200000,
			Bless = 0x1000000,
			Breath = 0x2000000,
			Dragon = 0x4000000,
			Bullet = 0x8000000
		}

		public sealed class FlagField : BitFieldTemplate32<Flags>
		{
			public FlagField(int f)
			{
				m_Value = f;
			}

			public FlagField(Flags f)
			{
				m_Value = (int)f;
			}

			protected override int ToInt(Flags value)
			{
				return (int)value;
			}
		}

		public enum UseTypes
		{
			None,
			Attack,
			Heal,
			RestHeal,
			Revive,
			Warp,
			Rescue,
			EngageAdd,
			Rewarp,
			Freeze,
			Sleep,
			Silence,
			Charm,
			Berserk,
			Weakness,
			Again,
			Torch,
			Food,
			Rest,
			SightUp,
			WeaponLevelUp,
			GrowUp,
			Enhance,
			CCMaster,
			CCChange,
			CCExtra,
			Creation,
			Draw,
			GainExp,
			Stun,
			Detox,
			GiveSkill,
			Foodstuff,
			Gift,
			Material,
			FishingRod,
			Bless,
			BlessRest,
			BlessPlus,
			BlessRestPlus,
			CCEnchant,
			CCGunner,
			GainSkillPoint
		}

		public enum RodTypes
		{
			None,
			Basic,
			Heal,
			Interference
		}

		public enum AddTargets
		{
			None,
			Self,
			Around,
			Whole
		}

		public const int MAX_NAME_LENGTH = 8;
		public const int RANGE_INF = 255;
		public const int ENDURANCE_INF = 255;
		public const int HIT_INF = 255;
		public string Iid { get; private set; }
		public string Name { get; private set; }
		public string Help { get; private set; }
		public string Tutorial { get; private set; }
		public string Aid { get; private set; }
		public Kinds Kind { get; private set; }
		public Attrs Attr { get; private set; }
		public UseTypes UseType { get; private set; }
		public WeaponAttrs WeaponAttr { get; private set; }
		public string Icon { get; private set; }
		public byte Endurance { get; private set; }
		public byte Power { get; private set; }
		public byte Weight { get; private set; }
		public byte RangeI { get; private set; }
		public byte RangeO { get; private set; }
		public byte Distance { get; private set; }
		public short Hit { get; private set; }
		public short Critical { get; private set; }
		public short Avoid { get; private set; }
		public short Secure { get; private set; }
		public int Price { get; private set; }
		public string WeaponLevel { get; private set; }
		public RodTypes RodType { get; private set; }
		public byte RodExp { get; private set; }
		public byte RateArena { get; private set; }
		public string ShootEffect { get; private set; }
		public string HitEffect { get; private set; }
		public string CannonEffect { get; private set; }
		public string OverlapTerrain { get; private set; }
		public FlagField Flag { get; private set; }
		public CapabilitySbyte Enhance { get; private set; }
		public CapabilitySbyte GrowRatio { get; private set; }
		public string EquipCondition { get; private set; }
		public string[] EquipSids { get; private set; }
		public string[] PassiveSids { get; private set; }
		public string[] GiveSids { get; private set; }
		public AddTargets AddTarget { get; private set; }
		public UseTypes AddType { get; private set; }
		public byte AddPower { get; private set; }
		public byte AddRange { get; private set; }
		public string[] AddSids { get; private set; }
		public string AddEffect { get; private set; }
		public string AddHelp { get; private set; }
		public string HighRankItem { get; private set; }

		private bool m_IsWeapon;
		private string FlagName;
		private string m_PrefixlessIid;
		private int m_EnchantHash;
		private WeaponLevel.Kind m_WeaponLevel;
		private UnitItem m_UnitItem;
		public SkillArray EquipSkills { get; } = new SkillArray();
		public SkillArray PassiveSkills { get; } = new SkillArray();
		public SkillArray GiveSkills { get; } = new SkillArray();
		public SkillArray EnchantSkills1 { get; } = new SkillArray();
		public SkillArray EnchantSkills2 { get; } = new SkillArray();
		public SkillArray EnchantSkills3 { get; } = new SkillArray();
		public SkillArray EnchantSkills4 { get; } = new SkillArray();
		public UnitAnim.Types AttackMotion { get; private set; }

		public const int EmptyEnchantHash = 0;
		public const int MaxInventory = 999;
		public const int MaxRefine = 9999;

		public static string GetKindName(Kinds kind)
		{
			switch ((int)kind)
			{
				case 1:
					return "剣";
				case 2:
					return "槍";
				case 3:
					return "斧";
				case 4:
					return "弓";
				case 5:
					return "魔道書";
				case 6:
					return "短剣";
				case 7:
					return "杖";
				case 8:
					return "拳";
				case 9:
					return "特殊";
				case 10:
					return "道具";
				case 11:
					return "盾";
				case 12:
					return "装飾";
				case 13:
					return "貴重";
				case 14:
					return "絆のかけら";
				case 15:
					return "錬成素材（鉄）";
				case 16:
					return "錬成素材（銀）";
				case 17:
					return "錬成素材（鋼）";
				default:
					return "無し";
			}
		}

		public static void Load()
		{
			StructData<ItemData>.Load("Item", "アイテム", null);
		}

		public ItemData()
		{
			Enhance = new CapabilitySbyte();
			GrowRatio = new CapabilitySbyte();
		}

		public string GetName()
		{
			if (Flag.Test((Flags)0x1000) && !Mess.IsExist(Name))
			{
				return Mess.Get("MIID_不明");
			}

			if (string.IsNullOrEmpty(Name))
			{
				return Mess.Get("MIID_None");
			}

			if (Kind != (Kinds)0x12)
			{
				return Mess.Get(Name);
			}

			Mess.SetArgument(7, Price);
			return Mess.Get("MIID_DROPITEM_MONEY");
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetEnchantHash()
		{
			return m_EnchantHash;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsWeapon()
		{
			return m_IsWeapon;
		}

		[MethodImpl((MethodImplOptions)256)]
		public WeaponLevel.Kind GetWeaponLevel()
		{
			return m_WeaponLevel;
		}

		public override void OnBuild()
		{
			m_IsWeapon = Kind == Kinds.Sword || Kind == Kinds.Lance || Kind == Kinds.Axe || Kind == Kinds.Bow || Kind == Kinds.Dagger || Kind == Kinds.Magic || Kind == Kinds.Fist || Kind == Kinds.Special;
			if (HasFlagName())
			{
				FlagName = string.Format("G_所持_{0}", Iid);
			}
			else
			{
				FlagName = null;
			}

			if (!string.IsNullOrEmpty(EquipCondition) && EquipCondition != null)
			{
				if (EquipCondition == "SID_弾丸装備")
				{
					Flag.Set(Flags.Bullet);
				}
				else if (EquipCondition == "SID_竜石装備")
				{
					Flag.Set(Flags.Dragon);
				}
			}

			if (CannonEffect.IsNullOrEmpty())
			{
				if (Kind == Kinds.Magic)
				{
					CannonEffect = "魔砲台無";
				}
				else if (Kind == Kinds.Bow)
				{
					CannonEffect = "弓砲台";
				}
			}

			m_PrefixlessIid = Iid.Substring(4);
			m_UnitItem = new UnitItem(this);
			m_EnchantHash = CalcEnchantHash();
		}

		private int CalcEnchantHash()
		{
			if (AddTarget == AddTargets.None || !m_IsWeapon)
			{
				return 0;
			}

			return Ut.Hash_FNV_1(Name);
		}

		private bool HasFlagName()
		{
			uint useType = (uint)UseType;
			if ((uint)((int)Kind - 0xd) > 3 && useType - 0x17 > 2 && (useType & 0xfffffffc) != 0x20)
			{
				return (useType & 0xfffffffe) == 0x28;
			}

			return true;
		}

		public SkillArray GetEnchantSkills(int level = 0)
		{
			if (level < 16)
			{
				if (level < 11)
				{
					if (level < 6)
					{
						return EnchantSkills1;
					}

					return EnchantSkills2;
				}

				return EnchantSkills3;
			}

			return EnchantSkills4;
		}

		public override void OnCompleted()
		{
			EquipSkills.Clear();
			if (EquipSids != null && EquipSids.Length > 0)
			{
				bool changed = false;
				foreach (string sid in EquipSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						SkillData skill = StructData<SkillData>.Get(sid);
						if (skill != null)
						{
							changed |= EquipSkills.AddWithoutUpdate(skill, SkillData.Categorys.Equip);
						}
					}
				}

				if (changed)
				{
					EquipSkills.Update();
				}
			}

			PassiveSkills.Clear();
			if (PassiveSids != null && PassiveSids.Length > 0)
			{
				bool changed = false;
				foreach (string sid in PassiveSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						SkillData skill = StructData<SkillData>.Get(sid);
						if (skill != null)
						{
							changed |= PassiveSkills.AddWithoutUpdate(skill, SkillData.Categorys.Item);
						}
					}
				}

				if (changed)
				{
					PassiveSkills.Update();
				}
			}

			GiveSkills.Clear();
			if (GiveSids != null && GiveSids.Length > 0)
			{
				bool changed = false;
				foreach (string sid in GiveSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						SkillData skill = StructData<SkillData>.Get(sid);
						if (skill != null)
						{
							changed |= GiveSkills.AddWithoutUpdate(skill, SkillData.Categorys.Item);
						}
					}
				}

				if (changed)
				{
					GiveSkills.Update();
				}
			}

			EnchantSkills1.Clear();
			if (EquipSids != null && EquipSids.Length > 0)
			{
				bool changed = false;
				foreach (string sid in EquipSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						SkillData skill = StructData<SkillData>.Get(sid);
						if (skill != null)
						{
							changed |= EnchantSkills1.AddWithoutUpdate(skill, SkillData.Categorys.Equip);
						}
					}
				}

				if (changed)
				{
					EnchantSkills1.Update();
				}
			}

			EnchantSkills2.Clear();
			if (EquipSids != null && EquipSids.Length > 0)
			{
				bool changed = false;
				foreach (string sid in EquipSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						SkillData skill = StructData<SkillData>.Get(sid);
						if (skill != null)
						{
							changed |= EnchantSkills2.AddWithoutUpdate(skill, SkillData.Categorys.Equip);
						}
					}
				}

				if (changed)
				{
					EnchantSkills2.Update();
				}
			}

			EnchantSkills3.Clear();
			if (EquipSids != null && EquipSids.Length > 0)
			{
				bool changed = false;
				foreach (string sid in EquipSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						SkillData skill = StructData<SkillData>.Get(sid);
						if (skill != null)
						{
							changed |= EnchantSkills3.AddWithoutUpdate(skill, SkillData.Categorys.Equip);
						}
					}
				}

				if (changed)
				{
					EnchantSkills3.Update();
				}
			}

			EnchantSkills4.Clear();
			if (EquipSids != null && EquipSids.Length > 0)
			{
				bool changed = false;
				foreach (string sid in EquipSids)
				{
					if (!string.IsNullOrEmpty(sid))
					{
						SkillData skill = StructData<SkillData>.Get(sid);
						if (skill != null)
						{
							changed |= EnchantSkills4.AddWithoutUpdate(skill, SkillData.Categorys.Equip);
						}
					}
				}

				if (changed)
				{
					EnchantSkills4.Update();
				}
			}

			string addSid = AddSids != null && AddSids.Length != 0 ? AddSids[0] : null;
			EnchantSkills1.Add(addSid, m_IsWeapon ? SkillData.Categorys.Equip : SkillData.Categorys.Item);
			addSid = AddSids != null && AddSids.Length != 0 ? (AddSids.Length < 2 ? AddSids[AddSids.Length - 1] : AddSids[1]) : null;
			EnchantSkills2.Add(addSid, m_IsWeapon ? SkillData.Categorys.Equip : SkillData.Categorys.Item);
			addSid = AddSids != null && AddSids.Length != 0 ? (AddSids.Length < 3 ? AddSids[AddSids.Length - 1] : AddSids[2]) : null;
			EnchantSkills3.Add(addSid, m_IsWeapon ? SkillData.Categorys.Equip : SkillData.Categorys.Item);
			addSid = AddSids != null && AddSids.Length != 0 ? (AddSids.Length < 4 ? AddSids[AddSids.Length - 1] : AddSids[3]) : null;
			EnchantSkills4.Add(addSid, m_IsWeapon ? SkillData.Categorys.Equip : SkillData.Categorys.Item);
			m_WeaponLevel = string.IsNullOrEmpty(WeaponLevel) ? App.WeaponLevel.Kind.None : App.WeaponLevel.GetKind(WeaponLevel);
			SkillData breath = StructData<SkillData>.TryGet("SID_ブレス");
			if (breath != null && EquipSkills.Test(breath))
			{
				Flag.Set(Flags.Breath);
			}

			if (((uint)UseType & 0xfffffffc) == 0x24)
			{
				Flag.Set(Flags.Bless);
			}

			if (m_IsWeapon)
			{
				bool isMagic = ((int)Kind & -2) == 6;
				if (Flag.Test(Flags.ReverseAttribute))
				{
					Attr = isMagic ? Attrs.Physical : Attrs.Magic;
				}
				else
				{
					Attr = isMagic ? Attrs.Magic : Attrs.Physical;
				}
			}
			else
			{
				Attr = Attrs.None;
			}
		}

		public EffectSequence GetCannonEffect()
		{
			return StructData<EffectSequence>.TryGet(CannonEffect);
		}

		public bool IsDragon()
		{
			return Flag.Test((Flags)0x4000000);
		}

		public bool IsBullet()
		{
			return Flag.Test((Flags)0x8000000);
		}
	}
}
