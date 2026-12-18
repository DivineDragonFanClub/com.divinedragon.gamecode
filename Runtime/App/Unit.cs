using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class Unit
	{
		[Flags]
		public enum Status : long
		{
			Fixed = 1L,
			MoveNotAllow = 2L,
			MustSortie = 4L,
			NeverSortie = 8L,
			DontPosChange = 0x10L,
			DangerShowing = 0x20L,
			ChainGuard = 0x40L,
			DualGuard = 0x80L,
			Sortie = 0x100L,
			Dead = 0x200L,
			EscapeHere = 0x400L,
			DiedHere = 0x800L,
			JoinHere = 0x1000L,
			PureHide = 0x2000L,
			DisposHide = 0x4000L,
			ViewOut = 0x8000L,
			UnderRoof = 0x10000L,
			LockedUpdate = 0x20000L,
			Removing = 0x40000L,
			Remagicing = 0x80000L,
			Rerewarping = 0x100000L,
			Guest = 0x200000L,
			DisposGuset = 0x400000L,
			Engaging = 0x800000L,
			EngageAttack = 0x1000000L,
			EngageLinked = 0x2000000L,
			EngageAttacked = 0x4000000L,
			Vision = 0x8000000L,
			ExistDead = 0x10000000L,
			Continued = 0x20000000L,
			Defect = 0x40000000L,
			BowCannon = 0x100000000L,
			MagicCannon = 0x200000000L,
			FireCannon = 0x400000000L,
			IgnoreWholeSkill = 0x1000000000L,
			IgnoreEquipSkill = 0x2000000000L,
			IgnoreEquipEnhance = 0x4000000000L,
			RelayLeave = 0x8000000000L,
			IgnoreImmortal = 0x10000000000L,
			IgnoreGodUnit = 0x20000000000L,
			IgonreMapEnhance = 0x40000000000L,
			BeforeSortied = 0x80000000000L,
			IgnoreSupportedSkill = 0x100000000000L,
			Summon = 0x200000000000L,
			Lockon = 0x400000000000L,
			Reacted = 0x800000000000L,
			HoldHp = 0x1000000000000L,
			IgnoreMapHistory = 0x2000000000000L,
			ChangeEngaged = 0x4000000000000L,
			LockedSupport = 0x8000000000000L,
			HideImage = 0x2000L,
			HideRender = 0x1E000L,
			NotTarget = 0x10000L,
			InitMapBegin = 0x404002000011CL,
			InitPhaseBegin = 0x40000000000C0L,
			InitPhaseEnd = 0x58000031C0001L,
			InitMapEnd = 0xDC400479FE1FDL,
			DeadMask = 0x10000A00L,
			GuardMask = 0xC0L,
			EngageMask = 0x7800080L,
			FixedMask = 0x4000000000C1L,
			CannonMask = 0x700000000L,
			ReactionMask = 0x1C0000L,
			SaveMask = -1L
		}

		public sealed class StatusField : BitFieldTemplate64<Status>
		{
			protected override long ToLong(Status value)
			{
				return (long)value;
			}

			public StatusField()
			{
				return;
			}
		}

		private struct ChangeValue
		{
			private byte m_Value;
			private byte m_Display;
			public byte Value
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return m_Value;
				}

				set
				{
					m_Value = value;
					m_Display = value;
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Tick()
			{
				if (m_Display == m_Value)
				{
					return;
				}

				if (!Fade.IsFadeOut())
				{
					byte display = m_Display;
					if (display < m_Value)
					{
						m_Display = (byte)Mathf.Min(GameTime.VsyncFixedCount + display, m_Value);
						return;
					}

					m_Display = (byte)Mathf.Max(display - GameTime.VsyncFixedCount, m_Value);
					return;
				}

				m_Display = m_Value;
			}
		}
		private class CalcInfo
		{
			public int Count;
			public int Attack;
			public int Hit;
			public int Avoid;
			public int Critical;
			public int Secure;
			public int Continuous;
			public int PhysicalAttack;
			public int MagicAttack;
			public int PhysicalDefense;
			public int MagicDefense;

			public CalcInfo()
			{
			}
		}

		public const int ItemMax = 8;
		public const int ExpMax = 100;
		public const int EnhanceMoveMax = 2;
		public const int StunMax = 100;
		public const int EquipSkillMax = 2;
		public const int InternalLevelMin = -100;
		public const int InternalLevelMax = 100;
		public const int SkillPointMax = 9999;
		public const int CellCountMax = 25;
		private const int LevelUpRetryMax = 4;
		private static readonly GodState[] DefaultGodStates = new GodState[1];
		private const int Version = 40;
		private StatusField m_Status;
		private Unit m_Prev;
		private Unit m_Next;
		private UnitAI m_Ai;
		private UnitEdit m_Edit;
		private int m_Ident;
		private PersonData m_Person;
		private JobData m_Job;
		private Force m_Force;
		private UnitBaseCapability m_BaseCapability;
		private Capability m_GrowCapability;
		private UnitBaseCapability m_LevelCapability;
		private uint m_GrowSeed;
		private uint m_DropSeed;
		private UnitActor m_Actor;
		private MapInfoRoot m_Info;
		private byte m_Index;
		private byte m_Level;
		private byte m_Exp;
		private ChangeValue m_Hp;
		private byte m_HpStockCount;
		private byte m_HpStockCountMax;
		private byte m_ExtraHpStockCount;
		private byte m_ExtraHpStockCountMax;
		private byte m_EngageCount;
		private byte m_EngageTurn;
		private byte m_EngageCountView;
		private GodState[] m_GodStates;
		private sbyte m_X;
		private sbyte m_Z;
		private sbyte m_DisposX;
		private sbyte m_DisposZ;
		private float m_Angle;
		private PersonData m_DontAttackPerson;
		private uint m_DontAttackForceMask;
		private UnitItemList m_ItemList;
		private UnitItem m_ItemSelected;
		private UnitAccessoryList m_AccessoryList;
		private GodUnit m_GodUnit;
		private GodUnit m_GodLink;
		private UnitRing m_Ring;
		private int m_ExtraSight;
		private int m_MoveDistance;
		private SkillArray m_MaskSkill;
		private SkillArray m_EquipSkill;
		private SkillArray m_PrivateSkill;
		private SkillArray m_ReceiveSkill;
		private SkillArray m_SupportedSkill;
		private SkillArray m_EquipSkillPool;
		private SkillData m_LearnedJobSkill;
		private WeaponMask m_OriginalAptitude;
		private WeaponMask m_Aptitude;
		private WeaponMask m_WeaponMask;
		private WeaponMask m_SelectedWeaponMask;
		private UnitEnhanceFactors m_EnhanceFactors;
		private UnitEnhanceCalculator m_EnhanceCalculator;
		private sbyte m_InternalLevel;
		private sbyte m_LastPickVoice;
		private MapDeployAttackImage m_AttackImage;
		private MapDeployRodImage m_RodImage;
		private MapDeployHealImage m_HealImage;
		private MapDeploySupportImage m_SupportImage;
		private MapDeployInterferenceImage m_InterferenceImage;
		private MapDeployEngageImage m_EngageImage;
		private MapDeployMoveImage m_MoveImage;
		private UnitRecord m_Record;
		private byte m_MapHistoryIndex;
		private readonly object m_MaskSkillLock = new object();
		private PersonData m_FortuneTarget;
		private uint m_FortuneSeed;
		private byte m_RelayPlayerIndex;
		private short m_SkillPoint;
		private int m_OwnerUnit;
		private sbyte m_LockTargetX;
		private sbyte m_LockTargetZ;
		private static MapDeployAttackImage s_AttackImage = new MapDeployAttackImage();
		private static MapDeployRodImage s_RodImage = new MapDeployRodImage();
		private static MapDeployHealImage s_HealImage = new MapDeployHealImage();
		private static MapDeploySupportImage s_SupportImage = new MapDeploySupportImage();
		private static MapDeployInterferenceImage s_InterferenceImage = new MapDeployInterferenceImage();
		private static MapDeployEngageImage s_EngageImage = new MapDeployEngageImage();
		private static MapDeployMoveImage s_MoveImage = new MapDeployMoveImage();
		public static int LeaderAddLevel = 5;
		private static bool s_Engaging = false;
		private static MapMind.Type s_Mind = default;
		private static bool s_CanEngageStart = false;
		private static UnitItemList s_UnitList = new UnitItemList();
		private static UnitItemList s_TempList = new UnitItemList();
		private static MapTarget.DataSet s_TempTarget = new MapTarget.DataSet(1024);
		private const SkillData.States Disorder = SkillData.States.PoisonMask | SkillData.States.Sleep | SkillData.States.Silence | SkillData.States.Charm | SkillData.States.Confusion | SkillData.States.Freeze | SkillData.States.Weakness | SkillData.States.Stun | SkillData.States.NotEnhance;
		public const int GrowAbortCount = 2;
		private const byte InvalidEngageCount = byte.MaxValue;

		private const MapDeployTemplate<MapDnagerDeploy>.Flag EnemyEngageMask = MapDeployTemplate<MapDnagerDeploy>.Flag.Enemy | MapDeployTemplate<MapDnagerDeploy>.Flag.KeepAttackImage | MapDeployTemplate<MapDnagerDeploy>.Flag.KeepRodImage;

		private CalcInfo m_CalcInfo = new CalcInfo();

		public UnitAccessoryList AccessoryList
		{
			get
			{
				return m_AccessoryList;
			}
		}

		public UnitRing Ring
		{
			get
			{
				return m_Ring;
			}
		}

		public Unit Prev
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Prev;
			}

			set
			{
				m_Prev = value;
			}
		}

		public Unit Next
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Next;
			}

			set
			{
				m_Next = value;
			}
		}

		public UnitEdit Edit
		{
			get
			{
				return m_Edit;
			}
		}

		public PersonData Person
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Person;
			}

			set
			{
				m_Person = value;
			}
		}

		public string Pid
		{
			get
			{
				if (m_Person != null)
				{
					return m_Person.Pid;
				}

				return StructData<PersonData>.Get(0).Pid;
			}
		}

		public JobData Job
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Job;
			}

			set
			{
				m_Job = value;
			}
		}

		public Force Force
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Force;
			}

			set
			{
				m_Force = value;
			}
		}

		public Force.Type ForceType
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				if (m_Force != null)
				{
					return m_Force.ForceType;
				}

				return Force.Type.Empty;
			}
		}

		public UnitActor Actor
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Actor;
			}

			set
			{
				m_Actor = value;
			}
		}

		public MapInfoRoot Info
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Info;
			}

			set
			{
				m_Info = value;
			}
		}

		public Vector3 Position
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				if (m_Actor)
				{
					return m_Actor.Position;
				}

				return Map.CellToWorld(m_X, m_Z);
			}
		}

		public Vector3 CellCenterPosition
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				UnityEngine.Vector3 position;
				if (m_Actor)
				{
					position = m_Actor.Position;
					Unit actorUnit = m_Actor.Unit;
					if (actorUnit != null && actorUnit.Person != null && actorUnit.Person.BmapSize >= 2)
					{
						float offset = (actorUnit.Person.BmapSize - 1) * 2.5f;
						position.x += offset;
						position.z += offset;
						position.y = Map.GetHeight(position.x, position.z);
					}
				}
				else
				{
					position = new UnityEngine.Vector3((m_X + 256) * 5f + 2.5f - 1280f, 0f, (m_Z + 256) * 5f + 2.5f - 1280f);
					position.y = Map.GetHeight(position.x, position.z);
				}

				return position;
			}
		}

		public Vector3 Direction
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				if (!m_Actor)
				{
					return Vector3.forward;
				}

				return m_Actor.Direction;
			}
		}

		public int Index
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Index;
			}

			set
			{
				m_Index = (byte)value;
			}
		}

		public int BmapSize
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				if (m_Person != null)
				{
					return m_Person.BmapSize;
				}

				return 1;
			}
		}

		public int X
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_X;
			}

			set
			{
				m_X = (sbyte)value;
			}
		}

		public int Z
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Z;
			}

			set
			{
				m_Z = (sbyte)value;
			}
		}

		public int DisposX
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_DisposX;
			}

			set
			{
				m_DisposX = (sbyte)value;
			}
		}

		public int DisposZ
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_DisposZ;
			}

			set
			{
				m_DisposZ = (sbyte)value;
			}
		}

		public int CenterX
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				int half = 0;
				if (m_Person != null)
				{
					half = m_Person.BmapSize >> 1;
				}

				return half + m_X;
			}
		}

		public int CenterZ
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				int half = 0;
				if (m_Person != null)
				{
					half = m_Person.BmapSize >> 1;
				}

				return half + m_Z;
			}
		}

		public float Angle
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Angle;
			}

			set
			{
				m_Angle = value;
			}
		}

		public int Hp
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Hp.Value;
			}

			set
			{
				m_Hp.Value = (byte)value;
			}
		}

		public int HpStockCount
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_ExtraHpStockCount + m_HpStockCount;
			}
		}

		public int PlainHpStockCount
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_HpStockCount;
			}

			set
			{
				m_HpStockCount = (byte)value;
			}
		}

		public int PlainHpStockCountMax
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_HpStockCountMax;
			}
		}

		public int ExtraHpStockCount
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_ExtraHpStockCount;
			}
		}

		public int ExtraHpStockCountMax
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_ExtraHpStockCountMax;
			}
		}

		public UnitItemList ItemList
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_ItemList;
			}
		}

		public GodUnit GodUnit
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_GodLink ?? m_GodUnit;
			}
		}

		public GodUnit ActualGodUnit
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_GodUnit;
			}
		}

		public SkillArray MaskSkill
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_MaskSkill;
			}
		}

		public SkillArray PrivateSkill
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_PrivateSkill;
			}
		}

		public UnitEnhanceFactors EnhanceFactors
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_EnhanceFactors;
			}
		}

		public int EngageCount
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_EngageCount;
			}

			set
			{
				m_EngageCount = (byte)value;
				m_EngageCountView = 0xff;
			}
		}

		public int Ident
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Ident;
			}

			set
			{
				m_Ident = value;
			}
		}

		public Unit(bool useImage = true)
		{
			m_Status = new StatusField();
			m_Ai = new UnitAI(this);
			m_Edit = new UnitEdit();
			m_BaseCapability = new UnitBaseCapability();
			m_GrowCapability = new Capability(0);
			m_LevelCapability = new UnitBaseCapability();
			m_ItemList = new UnitItemList();
			m_AccessoryList = new UnitAccessoryList();
			m_GodUnit = null;
			m_GodLink = null;
			m_MaskSkill = new SkillArray();
			m_EquipSkill = new SkillArray();
			m_PrivateSkill = new SkillArray();
			m_ReceiveSkill = new SkillArray();
			m_SupportedSkill = new SkillArray();
			m_EquipSkillPool = new SkillArray();
			m_OriginalAptitude = new WeaponMask();
			m_Aptitude = new WeaponMask();
			m_WeaponMask = new WeaponMask();
			m_SelectedWeaponMask = new WeaponMask();
			m_EnhanceFactors = new UnitEnhanceFactors();
			m_EnhanceCalculator = new UnitEnhanceCalculator();
			m_Record = new UnitRecord();
			if (useImage)
			{
				m_AttackImage = new MapDeployAttackImage();
				m_RodImage = new MapDeployRodImage();
				m_HealImage = new MapDeployHealImage();
				m_SupportImage = new MapDeploySupportImage();
				m_InterferenceImage = new MapDeployInterferenceImage();
				m_EngageImage = new MapDeployEngageImage();
				m_MoveImage = new MapDeployMoveImage();
			}
			else
			{
				m_AttackImage = s_AttackImage;
				m_RodImage = s_RodImage;
				m_HealImage = s_HealImage;
				m_SupportImage = s_SupportImage;
				m_InterferenceImage = s_InterferenceImage;
				m_EngageImage = s_EngageImage;
				m_MoveImage = s_MoveImage;
			}
		}

		public void Initialize(int index)
		{
			m_Index = (byte)index;
			m_Prev = null;
			m_Next = null;
			m_Force = null;
			ClearImpl(true);
		}

		public void Create(PersonData person, [Optional] JobData job, int level, [Optional] Random random)
		{
			ClearImpl(true);
			CreateImpl1(person, job, level, random);
			CreateImpl2();
		}

		public void AutoGrowCapability(int level, int targetLevel = 0)
		{
			if (targetLevel < 1)
			{
				targetLevel = level;
			}

			if (m_Person.AssetForce == Force.Type.Enemy)
			{
				targetLevel = m_Person.GetAutoGrowOffset() + targetLevel;
			}

			using (CapabilityInt capability = new CapabilityInt(0))
			{
				if (0 < targetLevel - 1)
				{
					for (int i = 0; i < 11; i++)
					{
						int value;
						if (m_Person.Grow.IsZero())
						{
							value = m_Job.BaseGrow.Get(i);
							Difficulty? difficulty = GameUserData.Instance?.GetDifficulty();
							if (difficulty.HasValue)
							{
								switch (difficulty.Value)
								{
									case Difficulty.Lunatic:
										value += m_Job.DiffGrowLunatic.Get(i);
										break;
									case Difficulty.Hard:
										value += m_Job.DiffGrowHard.Get(i);
										break;
									case Difficulty.Normal:
										value += m_Job.DiffGrowNormal.Get(i);
										break;
								}
							}
						}
						else
						{
							value = m_Person.Grow.Get(i);
							if (GameUserData.Instance.Chapter.Cid.StartsWith("CID_G") && m_Person.AssetForce == Force.Type.Enemy)
							{
								Difficulty? difficulty = GameUserData.Instance?.GetDifficulty();
								if (difficulty.HasValue)
								{
									switch (difficulty.Value)
									{
										case Difficulty.Lunatic:
											value += m_Job.DiffGrowLunatic.Get(i);
											break;
										case Difficulty.Hard:
											value += m_Job.DiffGrowHard.Get(i);
											break;
										case Difficulty.Normal:
											value += m_Job.DiffGrowNormal.Get(i);
											break;
									}
								}
							}
						}

						capability.Set(i, UnityEngine.Mathf.Clamp(value, 0, 255) * (targetLevel - 1));
					}
				}

				AutoGrowCapability(level, capability);
			}

			m_SkillPoint = (short)m_Person.SkillPoint;
		}

		public void AutoGrowCapability(int level, CapabilityInt percents)
		{
			CalculateAutoGrowCapability(percents);
			m_Level = (byte)UnityEngine.Mathf.Clamp(level, 1, m_Job.MaxLevel);
			int baseHp = m_Job.Base[0];
			int limit = UnityEngine.Mathf.Clamp(m_Job.Limit.Get(0) + m_Person.Limit.Get(0), 0, 255);
			int hp = UnityEngine.Mathf.Clamp(m_BaseCapability[0] + baseHp, 0, limit);
			hp = UnityEngine.Mathf.Clamp(m_EnhanceCalculator.Calculate(0, hp), 0, 255);
			hp = UnityEngine.Mathf.Clamp(hp, 1, 255);
			m_Hp.Value = (byte)hp;
		}

		private void ClearImpl(bool isClearMapHistoryIndex = true)
		{
			UnitActors.DeleteActor(this);
			m_Status.Value = 0;
			m_Ai.Clear();
			m_Edit.Clear();
			m_Ident = 0;
			m_Person = null;
			m_Job = null;
			m_BaseCapability.Clear();
			m_GrowCapability.Clear();
			m_LevelCapability.Clear();
			m_GrowSeed = 0;
			m_Level = 1;
			m_Exp = 0;
			m_Hp.Value = 0;
			m_EngageCount = 0;
			m_EngageTurn = 0;
			m_HpStockCount = 0;
			m_HpStockCountMax = 0;
			m_ExtraHpStockCount = 0;
			m_ExtraHpStockCountMax = 0;
			m_EngageCountView = 255;
			m_GodStates = DefaultGodStates;
			m_X = -1;
			m_Z = -1;
			m_DisposX = -1;
			m_DisposZ = -1;
			m_Angle = 0f;
			m_DontAttackPerson = null;
			m_DontAttackForceMask = 0;
			m_ItemList.Clear();
			m_ItemSelected = null;
			m_AccessoryList.Clear();
			m_GodUnit = null;
			m_GodLink = null;
			m_Ring = null;
			m_ExtraSight = 0;
			m_MoveDistance = 0;
			m_MaskSkill.Clear();
			m_EquipSkill.Clear();
			m_PrivateSkill.Clear();
			m_ReceiveSkill.Clear();
			m_SupportedSkill.Clear();
			m_EquipSkillPool.Clear();
			m_LearnedJobSkill = null;
			m_OriginalAptitude.Value = 0;
			m_Aptitude.Value = 0;
			m_WeaponMask.Value = 0;
			m_SelectedWeaponMask.Value = 0;
			m_EnhanceFactors.Clear();
			m_EnhanceCalculator.Clear();
			m_InternalLevel = 0;
			if (m_GodUnit != null)
			{
				m_GodUnit.ClearParent();
				m_GodUnit = null;
				m_EngageCount = 0;
				m_EngageTurn = 0;
				m_Status.Clear((Status)0x7800080);
			}

			m_Record.Clear();
			m_FortuneTarget = null;
			m_LastPickVoice = -1;
			m_FortuneSeed = 0;
			if (isClearMapHistoryIndex)
			{
				m_MapHistoryIndex = 255;
			}

			m_RelayPlayerIndex = 0;
			m_SkillPoint = 0;
			m_OwnerUnit = 0;
			m_LockTargetX = 0;
			m_LockTargetZ = 0;
			ClearImage();
		}

		[MethodImpl((MethodImplOptions)256)]
		private void AddSkill(SkillArray array)
		{
			if (array != null)
			{
				bool isAdded = false;
				for (int i = 0; i < array.Count; i++)
				{
					isAdded |= AddSkillWithoutUpdate(array[i], array.GetCategory(i), array.GetAge(i));
				}

				if (isAdded)
				{
					m_MaskSkill.Update();
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private void AddSkill(SkillArray array, SkillData.Categorys category)
		{
			if (array != null)
			{
				bool isAdded = false;
				for (int i = 0; i < array.Count; i++)
				{
					isAdded |= AddSkillWithoutUpdate(array[i], category, array.GetAge(i));
				}

				if (isAdded)
				{
					m_MaskSkill.Update();
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private void AddSkill(SkillData skill, SkillData.Categorys category, int age = 0)
		{
			if (skill == null)
			{
				return;
			}

			SkillData styleSkill = skill.GetStyleSkill(m_Job.Style);
			if (m_Status.Test((Status)0x3000000000L) && ((long)styleSkill.Flag >> 45 & 1) == 0)
			{
				if (m_Status.Test((Status)0x1000000000L))
				{
					return;
				}

				if (category == (SkillData.Categorys)4 && m_Status.Test((Status)0x2000000000L))
				{
					return;
				}
			}

			m_MaskSkill.Add(styleSkill, category, age);
		}

		[MethodImpl((MethodImplOptions)256)]
		private bool AddSkillWithoutUpdate(SkillData skill, SkillData.Categorys category, int age = 0)
		{
			if (skill == null)
			{
				return false;
			}

			SkillData styleSkill = skill.GetStyleSkill(m_Job.Style);
			if (m_Status.Test((Status)0x3000000000L) && (styleSkill.Flag & (SkillData.Flags)0x200000000000L) == 0)
			{
				if (m_Status.Test((Status)0x1000000000L))
				{
					return false;
				}

				if (category == SkillData.Categorys.Item && m_Status.Test((Status)0x2000000000L))
				{
					return false;
				}
			}

			return m_MaskSkill.Add(styleSkill, category, age);
		}

		private void UpdateStateImpl(bool isAutoEquip, [Optional] UnitItem equipped)
		{
			if (m_Person == null)
			{
				return;
			}

			if (m_Job == null)
			{
				return;
			}

			if (!m_Status.Test(Status.LockedUpdate))
			{
				m_Status.Set(Status.LockedUpdate);
				lock (m_MaskSkillLock)
				{
					m_MaskSkill.Clear();
					AddSkill(m_Person.MaskSkill);
					if (!m_Status.Test(Status.Vision))
					{
						AddSkill(m_Job.MaskSkill);
						AddSkill(m_LearnedJobSkill, SkillData.Categorys.Job);
					}

					AddSkill(m_EquipSkill);
					AddSkill(m_PrivateSkill);
					if (!m_Status.Test(Status.IgnoreSupportedSkill))
					{
						AddSkill(m_SupportedSkill);
					}

					GodUnit godUnit = m_GodLink;
					if (godUnit == null)
					{
						godUnit = m_GodUnit;
					}

					if (godUnit == null || m_Status.Test(Status.IgnoreGodUnit))
					{
						if (m_Ring != null)
						{
							AddSkill(m_Ring.Data.EquipSkills);
						}

						m_ItemList.PutEngageItem(null, false);
					}
					else
					{
						bool isLimitFree;
						if (m_Status.Test(Status.Engaging))
						{
							isLimitFree = true;
						}
						else
						{
							isLimitFree = godUnit.EngageLimit == 0;
						}

						AddSkill(godUnit.GetSyncroSkills(), SkillData.Categorys.God);
						if (isLimitFree)
						{
							GodUnit engageGod = m_GodLink;
							if (engageGod == null)
							{
								engageGod = m_GodUnit;
							}

							if (engageGod != null)
							{
								AddSkill(engageGod.GetEngageSkills(this), SkillData.Categorys.God);
							}
						}

						m_ItemList.PutEngageItem(godUnit, isLimitFree);
					}

					if (m_Status.Test(Status.EngageAttack))
					{
						AddSkill(GetEngageAttack(), SkillData.Categorys.God);
					}

					for (int itemIndex = 0; itemIndex < 8; itemIndex++)
					{
						if (m_ItemList[itemIndex].Index != 0)
						{
							AddSkill(m_ItemList[itemIndex].GetData().PassiveSkills);
						}
					}

					UpdateWeaponMask();
					UnitItem prevSelected = m_ItemSelected;
					UnitItem current = equipped;
					if (equipped == null)
					{
						current = m_ItemList.GetEquipped();
					}

					if (isAutoEquip)
					{
						bool reequip = false;
						if (current == null || !(current != null))
						{
							reequip = true;
						}
						else
						{
							ItemData itemData = current.GetData();
							if (itemData == null)
							{
								reequip = true;
							}
							else
							{
								if (!itemData.Flag.Test(ItemData.Flags.Engage | ItemData.Flags.IgnoreWeaponLevel))
								{
									if (itemData.Kind != ItemData.Kinds.None && 9 >= (int)itemData.Kind && ((m_WeaponMask.Value >> (int)itemData.Kind) & 1) != 0)
									{
										int max = UnityEngine.Mathf.Max((int)m_Job.GetMaxWeaponLevel((int)itemData.Kind, m_OriginalAptitude), (int)m_MaskSkill.WeaponLevels[itemData.Kind]);
										if ((int)itemData.GetWeaponLevel() > max)
										{
											reequip = true;
										}
									}
									else
									{
										reequip = true;
									}
								}
								else if (itemData.Kind == ItemData.Kinds.None || 9 < (int)itemData.Kind)
								{
									reequip = true;
								}

								if (!string.IsNullOrEmpty(itemData.EquipCondition))
								{
									SkillData condition = StructData<SkillData>.TryGet(itemData.EquipCondition);
									if (condition == null || !m_MaskSkill.Test(condition))
									{
										reequip = true;
									}
								}

								if (itemData.Flag.Test(ItemData.Flags.OnlyMale) && IsFemale())
								{
									reequip = true;
								}

								if (itemData.Flag.Test(ItemData.Flags.OnlyFemale) && !IsFemale())
								{
									reequip = true;
								}

								if (m_Status.Test(Status.Engaging))
								{
									GodUnit engageGod = m_GodLink;
									if (engageGod == null)
									{
										engageGod = m_GodUnit;
									}

									GodData godData = engageGod.Data;
									if (engageGod.Parent != null && engageGod.Parent.m_Status.Test(Status.Engaging))
									{
										godData = godData.MainData;
									}

									if (godData.Flag.Test(GodData.Flags.OnlyEngageWeapon) && !itemData.Flag.Test(ItemData.Flags.Engage))
									{
										reequip = true;
									}
								}
							}
						}

						if (reequip)
						{
							ItemEquip();
						}

						current = m_ItemList.GetEquipped();
					}

					if (current != null)
					{
						m_ItemSelected = current;
						SkillArray equipSkills = null;
						GodUnit equippedGod = current.GetEngageWeaponGod();
						if (equippedGod != null)
						{
							equipSkills = equippedGod.TryGetGodWeaponRefineResultEquipSkills(current.Iid, current.IsEnchant);
						}

						if (equipSkills == null)
						{
							if (current.IsEnchant)
							{
								equipSkills = current.GetData().GetEnchantSkills(0);
							}
							else
							{
								equipSkills = current.GetData().EquipSkills;
							}
						}

						AddSkill(equipSkills);
					}

					m_MaskSkill.Commit(this);
					m_MaskSkill.Sort();
					UnitItem commitItem = current;
					if (m_Status.Test(Status.IgnoreEquipEnhance))
					{
						commitItem = null;
					}

					CommitEnhance(commitItem);
					m_EngageCount = (byte)UnityEngine.Mathf.Clamp(m_EngageCount, 0, GetEngageCountLimit());
					m_EngageTurn = (byte)UnityEngine.Mathf.Clamp(m_EngageTurn, 0, GetRemainingEngageTurn());
					m_ItemSelected = prevSelected;
				}
			}

			m_Status.Clear(Status.LockedUpdate);
		}

		private void CommitEnhance(UnitItem equipped)
		{
			int hp = GetMaxHp();
			m_EnhanceCalculator.Clear();
			m_EnhanceCalculator.Commit1st(this, equipped);
			m_EnhanceCalculator.Commit2nd(this);
			int newHp = GetMaxHp();
			int diff = newHp - hp;
			if (diff != 0)
			{
				int minHp = UnityEngine.Mathf.Min(m_Hp.Value, 1);
				if (m_Status.Test(Status.HoldHp))
				{
					diff = 0;
				}

				m_Hp.Value = (byte)UnityEngine.Mathf.Clamp(diff + m_Hp.Value, minHp, newHp);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void TickActor()
		{
			m_Hp.Tick();
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool CheckStatus(Status status)
		{
			return m_Status.Test(status);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool NotStatus(Status status)
		{
			return m_Status.Not(status);
		}

		public void SetStatus(Status status)
		{
			m_Status.Set(status);
		}

		[MethodImpl((MethodImplOptions)256)]
		public StatusField GetStatus()
		{
			return m_Status;
		}

		public string GetName()
		{
			SkillData morph = SkillData.MorphSkill;
			bool isMorph;
			if (morph == null)
			{
				isMorph = false;
			}
			else
			{
				isMorph = m_MaskSkill.Test(morph);
			}

			return GetNameImpl(isMorph);
		}

		private string GetNameImpl(bool isMorph)
		{
			return GetNameImpl(m_Edit, m_Person, m_Job, isMorph, m_Status.Test(Status.Guest), m_RelayPlayerIndex, m_Force != null ? m_Force.ForceType : Force.Type.Absent);
		}

		private static string GetNameImpl(UnitEdit edit, PersonData person, JobData job, bool isMorph, bool isGuest, int relayPlayerIndex, Force.Type forceType)
		{
			if (!edit.IsEnable())
			{
				if (string.IsNullOrEmpty(person.Name))
				{
					return job.GetName();
				}

				return person.GetName();
			}

			if (IsDefaultNameForNet(isGuest, relayPlayerIndex, forceType))
			{
				if (isMorph)
				{
					return Mess.ReplaceStr_DefaultMorphName;
				}

				return Mess.ReplaceStr_DefaultHeroName;
			}

			if (person.IsDerivedHero())
			{
				return person.GetName();
			}

			if (SingletonProcInst<MovieSequence>.Instance == null && SingletonProcInst<FriendListSequence>.Instance == null)
			{
				if (isMorph)
				{
					if (!Mess.IsNesting())
					{
						Mess.SetArgument(0, edit.GetName());
						return Mess.Get("MPID_Morph_Prefix");
					}
				}
			}
			else
			{
				isMorph = false;
			}

			return edit.GetName(isMorph);
		}

		private static bool IsDefaultNameForNet(bool isGuest, int relayPlayerIndex, Force.Type forceType)
		{
			if (Relay.IsValid() && isGuest)
			{
				if (SingletonClass<Relay>.Instance.CurrentPlayerIndex != relayPlayerIndex)
				{
					return true;
				}
			}

			if (Versus.IsVersusMode())
			{
				bool isMock = Versus.IsMockBattle();
				if (forceType == Force.Type.Enemy && !isMock)
				{
					return true;
				}
			}

			return forceType == Force.Type.Player && Versus.IsReplay();
		}

		public string GetAsciiName()
		{
			return m_Person.AsciiName;
		}

		[MethodImpl((MethodImplOptions)256)]
		public Gender GetGender()
		{
			Unit unit = this;
			while (unit.m_Status.Test(Status.Vision))
			{
				Unit owner = UnitPool.GetFromIdent(unit.ForceType, unit.m_OwnerUnit);
				if (owner == null || owner.m_Force == null || ((int)owner.ForceType & 0x1f) > 2 || ((long)owner.m_MaskSkill.Flags & (1L << 59)) == 0)
				{
					break;
				}

				unit = owner;
			}

			unit.m_Edit.IsEnable();
			return unit.m_Person.Gender;
		}

		[MethodImpl((MethodImplOptions)256)]
		public Gender GetDressGender()
		{
			if (m_Status.Test(Status.Vision))
			{
				Unit unit = GetVisionOwner();
				if (unit != null)
				{
					while (unit.m_Status.Test(Status.Vision))
					{
						Unit owner = unit.GetVisionOwner();
						if (owner == null)
						{
							break;
						}

						unit = owner;
					}

					return GetGender(unit.m_Edit, unit.m_Person);
				}
			}

			return GetDressGender(m_Edit, m_Person);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Gender GetGender(UnitEdit edit, PersonData person)
		{
			if (edit.IsEnable())
			{
				return edit.Gender;
			}

			return person.Gender;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Gender GetDressGender(UnitEdit edit, PersonData person)
		{
			if (edit.IsEnable())
			{
				return edit.Gender;
			}

			return person.GetDressGender();
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsFemale()
		{
			Unit unit = this;
			while (unit.m_Status.Test(Status.Vision))
			{
				Unit owner = UnitPool.GetFromIdent(unit.ForceType, unit.m_OwnerUnit);
				if (owner == null || owner.m_Force == null || ((int)owner.ForceType & 0x1f) > 2 || ((long)owner.m_MaskSkill.Flags & (1L << 59)) == 0)
				{
					break;
				}

				unit = owner;
			}

			unit.m_Edit.IsEnable();
			return unit.m_Person.Gender == Gender.Female;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsEngaging()
		{
			return m_Status.Test(Status.Engaging);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsHeroEngaging()
		{
			if (m_Status.Test(Status.Engaging) && m_Person.IsHero() && m_GodLink != null)
			{
				Unit partner = m_GodLink.Parent;
				if (partner == this)
				{
					partner = m_GodLink.Child;
				}

				if (partner != null)
				{
					return true;
				}
			}

			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetMaxHp()
		{
			return GetMaxHpImpl(true);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsTerrainInvalid(TerrainData terrain)
		{
			if (terrain != null && (m_Person == null || (m_Person.BmapSize < 4 && m_Person.BmapSize != 2)) && ((!m_Job.IsFly() && (m_MaskSkill.Flags & (SkillData.Flags)(1L << 49)) == 0) || terrain.IsFlyEnable()))
			{
				return false;
			}

			return true;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool HasSkill(SkillData.Flags flags)
		{
			return (m_MaskSkill.Flags & flags) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool IsVision()
		{
			return m_Status.Test(Status.Vision);
		}

		[MethodImpl((MethodImplOptions)256)]
		public Unit GetVisionOwner()
		{
			if (IsVision())
			{
				Unit owner = UnitPool.GetFromIdent(ForceType, m_OwnerUnit);
				if (Force.IsOnMap(owner) && owner.HasSkill(SkillData.Flags.HasVision))
				{
					return owner;
				}
			}

			return null;
		}

		private SkillData LearnJobSkill(JobData job)
		{
			if (m_LearnedJobSkill != null)
			{
				return null;
			}

			string value = job.LearningSkill;
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}

			SkillData skill = StructData<SkillData>.TryGet(value);
			if (skill == null)
			{
				return null;
			}

			if (m_Person.AssetForce == Force.Type.Enemy)
			{
				GameUserData instance = SingletonClass<GameUserData>.Instance;
				if (instance != null)
				{
					ChapterData chapter = instance.Chapter;
					Difficulty difficulty;
					if (chapter == null || (chapter.Flag & ChapterData.Flags.Challenge) == 0)
					{
						if (!instance.Status.Test(GameUserData.Statuses.RestartMap | GameUserData.Statuses.RecollectionMap) || instance.Chapter.HoldLevel == 0)
						{
							difficulty = instance.GetDifficulty(false);
						}
						else
						{
							difficulty = instance.GetEvilDifficulty();
						}
					}
					else
					{
						difficulty = GameUserData.GetChallengeDifficulty(instance.ChallengeLevel);
					}

					if (difficulty == Difficulty.Normal)
					{
						if (m_Person.Flag.Not(PersonData.Flags.IgnoreJobSkillRemove))
						{
							return null;
						}
					}
				}
			}

			m_LearnedJobSkill = skill;
			return skill;
		}

		private void SetSelectedWeaponFromOriginalAptitude(WeaponMask aptitude)
		{
			int requiredSelectCount = 0;
			m_SelectedWeaponMask.Reset();
			WeaponMask selectable = m_Job.GetSelectableWeaponMask(out requiredSelectCount);
			if (selectable == null)
			{
				return;
			}

			int count = 0;
			for (int i = 1; i < 10; i++)
			{
				if (aptitude.Test(i) && selectable.Test(i) && !m_SelectedWeaponMask.Test(i))
				{
					m_SelectedWeaponMask.Set(i);
					count++;
					if (count >= requiredSelectCount)
					{
						return;
					}
				}
			}

			if (requiredSelectCount <= count)
			{
				return;
			}

			for (int i = 1; i < 10; i++)
			{
				if (selectable.Test(i) && !m_SelectedWeaponMask.Test(i))
				{
					m_SelectedWeaponMask.Set(i);
					count++;
					if (count >= requiredSelectCount)
					{
						return;
					}
				}
			}
		}

		private void AddAptitudeFromWeaponMask()
		{
			if (m_WeaponMask.Test(ItemData.Kinds.Sword))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Sword))
				{
					m_Aptitude.Set(ItemData.Kinds.Sword);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Lance))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Lance))
				{
					m_Aptitude.Set(ItemData.Kinds.Lance);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Axe))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Axe))
				{
					m_Aptitude.Set(ItemData.Kinds.Axe);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Bow))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Bow))
				{
					m_Aptitude.Set(ItemData.Kinds.Bow);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Dagger))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Dagger))
				{
					m_Aptitude.Set(ItemData.Kinds.Dagger);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Magic))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Magic))
				{
					m_Aptitude.Set(ItemData.Kinds.Magic);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Rod))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Rod))
				{
					m_Aptitude.Set(ItemData.Kinds.Rod);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Fist))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Fist))
				{
					m_Aptitude.Set(ItemData.Kinds.Fist);
				}
			}

			if (m_WeaponMask.Test(ItemData.Kinds.Special))
			{
				if (!m_Aptitude.Test(ItemData.Kinds.Special))
				{
					m_Aptitude.Set(ItemData.Kinds.Special);
				}
			}
		}

		private void UpdateWeaponMask()
		{
			m_Job.GetWeaponMask(m_WeaponMask, m_SelectedWeaponMask);
			for (int i = 0; i < m_MaskSkill.Count; i++)
			{
				SkillData skill = m_MaskSkill[i];
				m_WeaponMask.Value |= skill.WeaponProhibit.Value;
			}
		}

		public int ItemAdd(string iid)
		{
			return ItemAdd(new UnitItem(StructData<ItemData>.TryGet(iid)));
		}

		public int ItemAdd(ItemData item)
		{
			return ItemAdd(new UnitItem(item));
		}

		public int ItemAdd(UnitItem unitItem)
		{
			return m_ItemList.Add(unitItem);
		}

		public bool ItemEquip()
		{
			for (int index = 0; index < ItemMax; index++)
			{
				UnitItem unitItem = m_ItemList[index];
				if (unitItem != null)
				{
					ItemData data = unitItem.GetData();
					if (data != null)
					{
						ItemData.Kinds kind = data.Kind;
						bool validKind = (int)kind < 10 && kind != ItemData.Kinds.None && kind != ItemData.Kinds.Rod;
						if (!data.Flag.Test(ItemData.Flags.Engage | ItemData.Flags.IgnoreWeaponLevel))
						{
							if (!validKind || !m_WeaponMask.Test(kind))
							{
								continue;
							}

							int maxLevel = UnityEngine.Mathf.Max((int)m_Job.GetMaxWeaponLevel((int)kind, m_OriginalAptitude), (int)m_MaskSkill.WeaponLevels[kind]);
							if ((int)data.GetWeaponLevel() > maxLevel)
							{
								continue;
							}
						}
						else if (!validKind)
						{
							continue;
						}

						if (!string.IsNullOrEmpty(data.EquipCondition))
						{
							SkillData skill = StructData<SkillData>.TryGet(data.EquipCondition);
							if (skill == null || !m_MaskSkill.Test(skill))
							{
								continue;
							}
						}

						if (data.Flag.Test(ItemData.Flags.OnlyMale))
						{
							if (IsFemale())
							{
								continue;
							}
						}

						if (data.Flag.Test(ItemData.Flags.OnlyFemale))
						{
							if (!IsFemale())
							{
								continue;
							}
						}

						if (!m_Status.Test(Status.Engaging))
						{
							ItemEquip(index, true);
							return true;
						}

						GodUnit godUnit = m_GodLink;
						if (godUnit == null)
						{
							godUnit = m_GodUnit;
						}

						GodData godData = godUnit.Data;
						Unit parent = godUnit.Parent;
						if (parent != null && parent.m_Status.Test(Status.Engaging))
						{
							godData = godData.MainData;
						}

						if (!godData.Flag.Test(GodData.Flags.OnlyEngageWeapon))
						{
							ItemEquip(index, true);
							return true;
						}

						if (data.Flag.Test(ItemData.Flags.Engage))
						{
							ItemEquip(index, true);
							return true;
						}
					}
				}
			}

			return false;
		}

		public bool ItemEquip(int index, bool reoder = true)
		{
			if (index == -1)
			{
				return ItemEquip((UnitItem)null);
			}

			UnitItem lhs = m_ItemList[index];
			if (!(lhs != null))
			{
				return false;
			}

			ItemData itemData = lhs.GetData();
			if (itemData == null)
			{
				return false;
			}

			ItemData.Kinds kind = itemData.Kind;
			if (!itemData.Flag.Test(ItemData.Flags.Engage | ItemData.Flags.IgnoreWeaponLevel))
			{
				if ((int)kind > 9 || kind == ItemData.Kinds.None || kind == ItemData.Kinds.Rod)
				{
					return false;
				}

				if (!m_WeaponMask.Test(kind))
				{
					return false;
				}

				int maxLevel = UnityEngine.Mathf.Max((int)m_Job.GetMaxWeaponLevel((int)kind, m_OriginalAptitude), (int)m_MaskSkill.WeaponLevels[kind]);
				if (maxLevel < (int)itemData.GetWeaponLevel())
				{
					return false;
				}
			}
			else if ((int)kind > 9 || kind == ItemData.Kinds.None || kind == ItemData.Kinds.Rod)
			{
				return false;
			}

			if (!string.IsNullOrEmpty(itemData.EquipCondition))
			{
				SkillData condition = StructData<SkillData>.TryGet(itemData.EquipCondition);
				if (condition == null)
				{
					return false;
				}

				if (!m_MaskSkill.Test(condition))
				{
					return false;
				}
			}

			if (itemData.Flag.Test(ItemData.Flags.OnlyMale))
			{
				Unit unit = this;
				while (unit.m_Status.Test(Status.Vision))
				{
					Unit owner = UnitPool.GetFromIdent(unit.ForceType, unit.m_OwnerUnit);
					if (owner == null || owner.m_Force == null || ((int)owner.ForceType & 0x1f) > 2 || ((long)owner.m_MaskSkill.Flags & (1L << 59)) == 0)
					{
						break;
					}

					unit = owner;
				}

				unit.m_Edit.IsEnable();
				if (unit.m_Person.Gender == Gender.Female)
				{
					return false;
				}
			}

			if (itemData.Flag.Test(ItemData.Flags.OnlyFemale))
			{
				Unit unit = this;
				while (unit.m_Status.Test(Status.Vision))
				{
					Unit owner = UnitPool.GetFromIdent(unit.ForceType, unit.m_OwnerUnit);
					if (owner == null || owner.m_Force == null || ((int)owner.ForceType & 0x1f) > 2 || ((long)owner.m_MaskSkill.Flags & (1L << 59)) == 0)
					{
						break;
					}

					unit = owner;
				}

				unit.m_Edit.IsEnable();
				if (unit.m_Person.Gender != Gender.Female)
				{
					return false;
				}
			}

			if (m_Status.Test(Status.Engaging))
			{
				GodUnit god = m_GodLink;
				if (god == null)
				{
					god = m_GodUnit;
				}

				GodData godData = god.Data;
				if (god.Parent != null && god.Parent.m_Status.Test(Status.Engaging))
				{
					godData = godData.MainData;
				}

				if (godData.Flag.Test(GodData.Flags.OnlyEngageWeapon))
				{
					if (!itemData.Flag.Test(ItemData.Flags.Engage))
					{
						return false;
					}
				}
			}

			m_ItemList.Equip(index);
			if (reoder)
			{
				m_ItemList.Move(index, 0);
			}

			UpdateStateImpl(true, null);
			return true;
		}

		public bool ItemEquip(UnitItem unitItem)
		{
			if (unitItem != null)
			{
				int index;
				if (m_ItemList[0] == unitItem)
				{
					index = 0;
				}
				else if (m_ItemList[1] == unitItem)
				{
					index = 1;
				}
				else if (m_ItemList[2] == unitItem)
				{
					index = 2;
				}
				else if (m_ItemList[3] == unitItem)
				{
					index = 3;
				}
				else if (m_ItemList[4] == unitItem)
				{
					index = 4;
				}
				else if (m_ItemList[5] == unitItem)
				{
					index = 5;
				}
				else if (m_ItemList[6] == unitItem)
				{
					index = 6;
				}
				else if (m_ItemList[7] == unitItem)
				{
					index = 7;
				}
				else
				{
					return false;
				}

				return ItemEquip(index, true);
			}

			return false;
		}

		public GodState GetGodState(int index)
		{
			GodState state = default(GodState);
			if (index >= 0 && m_GodStates != null)
			{
				if (index >= m_GodStates.Length)
				{
					return default(GodState);
				}

				state = m_GodStates[index];
			}

			return state;
		}

		public GodState GetCurrentGodState()
		{
			GodState godState = default(GodState);
			if (m_GodStates != null)
			{
				int stateIndex = m_ExtraHpStockCountMax + m_HpStockCountMax - m_HpStockCount - m_ExtraHpStockCount;
				if (stateIndex >= 0)
				{
					if (stateIndex >= m_GodStates.Length)
					{
						return default(GodState);
					}

					godState = m_GodStates[stateIndex];
				}
			}

			return godState;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetEngageCountLimit()
		{
			GodUnit godUnit = m_GodLink;
			if (godUnit == null && (godUnit = m_GodUnit) == null)
			{
				GodData linkGod = m_Person.LinkGod;
				int count = 0;
				if (linkGod != null && GodPool.TryGet(linkGod, false) != null)
				{
					count = m_Person.LinkGod.EngageCount;
				}

				return count;
			}

			int limit = godUnit.EngageLimit;
			godUnit = m_GodLink;
			if (godUnit == null)
			{
				godUnit = m_GodUnit;
			}

			int sub = godUnit.CanSubEngageCountLimit() ? 1 : 0;
			return UnityEngine.Mathf.Max(limit - sub - (m_MaskSkill.Test(SkillData.Flags.SubEngageCountLimit) ? 1 : 0), 0);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetRemainingEngageTurn()
		{
			int turnLimit;
			GodUnit godUnit = m_GodLink;
			if (godUnit == null)
			{
				godUnit = m_GodUnit;
			}

			bool valid;
			if (godUnit != null)
			{
				int engageLimit = godUnit.EngageLimit;
				GodUnit subUnit = m_GodLink;
				if (subUnit == null)
				{
					subUnit = m_GodUnit;
				}

				bool canSub = subUnit.CanSubEngageCountLimit();
				engageLimit = UnityEngine.Mathf.Max((engageLimit - (canSub ? 1 : 0)) - (int)(((ulong)m_MaskSkill.Flags >> 0x2a) & 1UL), 0);
				valid = engageLimit >= 1;
			}
			else
			{
				GodData linkGod = m_Person.LinkGod;
				valid = linkGod != null && GodPool.TryGet(linkGod, false) != null && m_Person.LinkGod.EngageCount != 0;
			}

			if (!valid)
			{
				turnLimit = 0;
			}
			else
			{
				turnLimit = GameParam.GetInt("エンゲージ継続ターン");
				GodUnit turnUnit = m_GodLink;
				if (turnUnit != null || (turnUnit = m_GodUnit) != null)
				{
					turnLimit += turnUnit.CanAddEngageTurnLimit() ? 1 : 0;
				}
			}

			return turnLimit - m_EngageTurn;
		}

		private void CreateImpl1(PersonData person, JobData job, int level, [Optional] Random random)
		{
			if (random == null)
			{
				random = Random.Game;
			}

			if (person == null)
			{
				person = StructData<PersonData>.Get(0);
			}

			if (job == null)
			{
				job = StructData<JobData>.Get(person.Jid);
				if (job == null)
				{
					job = StructData<JobData>.Get(null);
				}
			}

			m_Person = person;
			m_Job = job;
			if (level < 1)
			{
				level = person.Level;
			}

			int targetLevel = level + 19;
			if (!job.IsHigh())
			{
				targetLevel = level;
			}

			if (person.Items != null)
			{
				foreach (string item in person.Items)
				{
					ItemAdd(item);
				}
			}

			m_GrowCapability[0] = person.Grow[0];
			m_GrowCapability[1] = person.Grow[1];
			m_GrowCapability[2] = person.Grow[2];
			m_GrowCapability[3] = person.Grow[3];
			m_GrowCapability[4] = person.Grow[4];
			m_GrowCapability[5] = person.Grow[5];
			m_GrowCapability[6] = person.Grow[6];
			m_GrowCapability[7] = person.Grow[7];
			m_GrowCapability[8] = person.Grow[8];
			m_OriginalAptitude.Value = m_Person.Aptitude.Value;
			m_Aptitude.Value = m_OriginalAptitude.Value;
			m_Aptitude.Value |= m_Person.SubAptitude.Value;
			m_SelectedWeaponMask.Value = 0;
			UpdateWeaponMask();
			SetSelectedWeaponFromOriginalAptitude(m_OriginalAptitude);
			UpdateWeaponMask();
			AddAptitudeFromWeaponMask();
			m_GrowSeed = (uint)random.GetValue();
			m_DropSeed = (uint)random.GetValue();
			AutoGrowCapability(level, targetLevel);
		}

		private void CreateImpl2()
		{
			JobData job = m_Job;
			if (job.GetLearnJobSkillLevel() <= m_Level)
			{
				LearnJobSkill(job);
			}

			byte baseHp = m_Job.Base.Get(0);
			int limit = UnityEngine.Mathf.Clamp(m_Job.Limit.Get(0) + m_Person.Limit.Get(0), 0, 255);
			int hp = UnityEngine.Mathf.Clamp(m_BaseCapability.Get(0) + baseHp, 0, limit);
			hp = UnityEngine.Mathf.Clamp(m_EnhanceCalculator.Calculate(0, hp), 0, 255);
			hp = UnityEngine.Mathf.Clamp(hp, 1, 255);
			m_Hp.Value = (byte)hp;
			int internalLevel = m_Person.InternalLevel;
			if (internalLevel == 0)
			{
				internalLevel = m_Job.InternalLevel;
			}

			m_InternalLevel = (sbyte)UnityEngine.Mathf.Clamp(internalLevel, -100, 100);
			m_Status.Set(Status.JoinHere);
			UpdateStateImpl(true, null);
			if (m_Person.IsDerivedHero())
			{
				Unit hero = UnitPool.GetHero(false);
				if (hero != null)
				{
					m_Edit.CopyFrom(hero.m_Edit);
				}
			}

			m_Ident = UnitPool.CalcIdent(this);
		}

		private void CalculateAutoGrowCapability(CapabilityInt percents)
		{
			m_BaseCapability.Clear();
			for (int i = 0; i < 11; i++)
			{
				int value = UnitUtil.GetRoundGrow(percents.Get(i));
				var offset = m_Person.GetCapabilityOffset();
				int min;
				int max;
				if (i == 10)
				{
					min = 0;
					max = 2;
				}
				else
				{
					min = -120;
					max = 120;
				}

				value = UnityEngine.Mathf.Clamp(value + offset.Get(i), min, max);
				m_BaseCapability.Set(i, value);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private int GetMaxHpImpl(bool calcEnhance)
		{
			int jobBase = m_Job.Base[0];
			int personLimit = m_Person.Limit.Get(0);
			int jobLimit = m_Job.Limit.Get(0);
			int limit = UnityEngine.Mathf.Clamp(jobLimit + personLimit, 0, 255);
			int value = UnityEngine.Mathf.Clamp(m_BaseCapability[0] + jobBase, 0, limit);
			if (calcEnhance)
			{
				value = m_EnhanceCalculator.Calculate(0, value);
			}

			value = UnityEngine.Mathf.Clamp(value, 0, 255);
			value = UnityEngine.Mathf.Clamp(value, 1, 255);
			return value;
		}

		private void ClearImage()
		{
			if (m_MoveImage != s_MoveImage)
			{
				m_AttackImage.Clear();
				m_RodImage.Clear();
				m_HealImage.Clear();
				m_SupportImage.Clear();
				m_InterferenceImage.Clear();
				m_EngageImage.Clear();
				m_MoveImage.Clear();
			}
		}

		public SkillData GetEngageAttack()
		{
			if (m_GodLink == null && m_GodUnit == null)
			{
				return m_Person.EngageSkill;
			}

			GodUnit godUnit = m_GodLink;
			if (m_Status.Test(Status.EngageLinked) && godUnit != null)
			{
				Unit unit = godUnit.Parent;
				if (unit == this)
				{
					unit = godUnit.Child;
				}

				if (unit != null)
				{
					return godUnit.GetEngageAttack(unit);
				}
			}
			else if (godUnit == null)
			{
				godUnit = m_GodUnit;
			}

			return godUnit.GetEngageAttack(this);
		}

		public bool IsExistDie()
		{
			if (m_Person.ExistDieTiming == 0)
			{
				return false;
			}

			ChapterData chapter = StructData<ChapterData>.TryGet(m_Person.ExistDieCid);
			switch ((int)m_Person.ExistDieTiming)
			{
				case 1:
					if (GameUserData.Instance.Chapter == chapter)
					{
						return false;
					}

					break;
				case 2:
					break;
				case 3:
					return GameUserData.Instance.Chapter != chapter;
				case 4:
					return true;
				default:
					return false;
			}

			if (chapter == null)
			{
				return true;
			}

			return !GameUserData.Instance.Variable.GetBool(chapter.GetClearedFlagName());
		}

		static Unit()
		{
			DefaultGodStates = new GodState[1];
			s_AttackImage = new MapDeployAttackImage();
			s_RodImage = new MapDeployRodImage();
			s_HealImage = new MapDeployHealImage();
			s_SupportImage = new MapDeploySupportImage();
			s_InterferenceImage = new MapDeployInterferenceImage();
			s_EngageImage = new MapDeployEngageImage();
			s_MoveImage = new MapDeployMoveImage();
			LeaderAddLevel = 5;
			s_Engaging = false;
			s_Mind = default;
			s_CanEngageStart = false;
			s_UnitList = new UnitItemList();
			s_TempList = new UnitItemList();
			s_TempTarget = new MapTarget.DataSet(1024);
		}
	}
}
