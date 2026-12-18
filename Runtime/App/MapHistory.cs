using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using UnityEngine;

namespace App
{
	public static class MapHistory
	{

		private enum Mode
		{
			None,
			Write,
			Read
		}

		private struct Command
		{
			private byte m_Type;
			private ushort m_Size;
			private int m_Offset;
			public int Type
			{
				get
				{
					return m_Type;
				}

				set
				{
					m_Type = (byte)value;
				}
			}

			public int Size
			{
				get
				{
					return m_Size;
				}

				set
				{
					m_Size = (ushort)value;
				}
			}

			public int Offset
			{
				get
				{
					return m_Offset;
				}

				set
				{
					m_Offset = value;
				}
			}

			public int Tail
			{
				get
				{
					return m_Offset + m_Size;
				}
			}

			public void Clear()
			{
				m_Type = 0;
				m_Size = 0;
				m_Offset = 0;
			}
		}

		private class CommandWriter : Stream
		{
			private const int BufferSize = 5120;
			private byte m_Type;
			public int Type
			{
				get
				{
					return (int)m_Type;
				}
			}

			public int Size
			{
				get
				{
					return Position;
				}
			}

			public CommandWriter() : base(0x1400)
			{
			}

			public void Prepare(byte type)
			{
				Clear();
				m_Type = type;
			}

			public void WriteVariableKey(string key)
			{
				WriteVariableKey(this, key);
			}

			public static void WriteVariableKey(Stream stream, string key)
			{
				byte data;
				if (string.IsNullOrEmpty(key))
				{
					data = 0xff;
				}
				else
				{
					data = (byte)SingletonClass<VariableMap>.Instance.Entry(key);
				}

				stream.WriteByte(data);
			}
		}

		private class CommandReader : Stream
		{
			protected byte m_Type;

			public void Prepare(Command command)
			{
				m_Type = (byte)command.Type;
				Position = command.Offset;
			}

			public string ReadGid()
			{
				int index = m_Position;
				if (index + 1 <= m_Buffer.Length)
				{
					m_Position = index + 1;
					index = m_Buffer[index];
				}
				else
				{
					index = 0;
				}

				return SingletonClass<GidMap>.Instance.TryGet(index);
			}

			public string ReadRnid()
			{
				byte index;
				if (m_Buffer.Length < m_Position + 1)
				{
					index = 0;
				}
				else
				{
					index = m_Buffer[m_Position++];
				}

				return SingletonClass<RnidMap>.Instance.TryGet(index);
			}
		}

		private abstract class Base<T>
			where T : Base<T>, new()
		{
			protected const int StreamAdditionalSize = 4;
			protected byte[] m_CommandStreamBuffer;
			protected Stream m_CommandStream;
			protected Command[] m_Commands;
			protected int m_NumCommand;
			protected int m_NumSplit;
			private static T s_Instance;

			protected virtual uint MaxCommandCount
			{
				get
				{
					return 0x4000;
				}
			}

			public static T Instance
			{
				get
				{
					return s_Instance;
				}
			}

			protected bool Add(CommandWriter writer)
			{
				Command command = default(Command);
				Preadd(writer);
				command = default(Command);
				command.Type = writer.Type;
				command.Size = writer.Size;
				command.Offset = m_CommandStream.Position + 4;
				m_Commands[m_NumCommand++] = command;
				if (writer.Type == 1)
				{
					m_NumSplit++;
				}

				m_CommandStream.WriteStream(writer);
				return true;
			}

			protected virtual void Preadd(CommandWriter writer)
			{
			}

			public void Clear()
			{
				m_CommandStream.Clear();
				for (int i = 0; i < m_Commands.Length; i++)
				{
					m_Commands[i].Clear();
				}

				m_NumCommand = 0;
				m_NumSplit = 0;
			}

			protected Base()
			{
			}
		}

		private class UnitMapBase<T, U> : SingletonClass<T> where T : UnitMapBase<T, U>, new()
			where U : struct, UnitMapBase<T, U>.IData
		{
			public interface IData
			{
				Unit unit { get; set; }

				bool IsUsed();
				void Clear();
			}

			public delegate void NoEmptyFunction();
			protected const int MaxDataCount = 250;
			protected U[] m_Data;
			protected NoEmptyFunction m_NoEmptyFunction;

			public UnitMapBase()
			{
				m_Data = new U[MaxDataCount];
				m_NoEmptyFunction = null;
				Clear();
			}

			public void Delete(int index)
			{
				if (index == 0xff)
				{
					return;
				}

				m_Data[index].Clear();
			}

			public void Clear()
			{
				for (int i = 0; i < 250; i++)
				{
					m_Data[i].Clear();
				}
			}
		}

		private abstract class IdMapBase<T> : SingletonClass<T> where T : SingletonClass<T>, new()
		{
			protected List<string> m_Ids;
			protected Dictionary<string, byte> m_IdIndexDict;
			public IdMapBase(int capacity)
			{
				m_Ids = new List<string>(capacity);
				m_IdIndexDict = new Dictionary<string, byte>(capacity);
				Clear();
			}

			protected int EntryInternal(string id)
			{
				return EntryInternal(id, GetNextIndex());
			}

			protected int EntryInternal(string id, byte index)
			{
				if (!m_IdIndexDict.ContainsKey(id))
				{
					m_Ids.Add(id);
					m_IdIndexDict.Add(id, index);
				}
				else
				{
					index = m_IdIndexDict[id];
				}

				return index;
			}

			protected byte GetNextIndex()
			{
				return (byte)m_Ids.Count;
			}

			public void Clear()
			{
				m_Ids.Clear();
				m_IdIndexDict.Clear();
			}

			protected string TryGetInternal(int index)
			{
				if (index == InvalidIndex)
				{
					return null;
				}

				return m_Ids[index];
			}
		}

		private abstract class IdMap<T> : IdMapBase<T> where T : SingletonClass<T>, new()
		{

			public IdMap(int capacity) : base(capacity)
			{
			}

			public int Entry(string id)
			{
				return EntryInternal(id);
			}

			public string TryGet(int index)
			{
				return TryGetInternal(index);
			}
		}

		private class VariableMap : IdMap<VariableMap>
		{

			public VariableMap() : base(0x100)
			{
			}
		}

		private class GidMap : IdMap<GidMap>
		{
			public GidMap() : base(0x20)
			{
			}
		}

		private class RnidMap : IdMap<RnidMap>
		{
			public RnidMap() : base(0x20)
			{
			}
		}

		private class Rewind : Base<Rewind>
		{

			private class BattleCalcData
			{
			}

			private struct LatestInspectorData
			{
			}

			public class OverlapData : Pool.Node
			{
				public bool hasData;
				public byte x;
				public byte z;
				public byte hp;
				public byte life;
				public short turn;
				public byte phase;
				public byte tidMapIndex;
				public bool isDone;
				public override void OnEnter()
				{
					turn = 0;
					phase = 0;
					hasData = false;
					x = 0;
					z = 0;
					hp = 0;
					life = 0;
					tidMapIndex = 0xff;
					isDone = false;
				}

				public override void OnExit()
{}
				public OverlapData()
				{
					return;
				}
			}

			private class OverlapDataPool : Pool.List<OverlapData>
			{
				public OverlapDataPool(int max) : base(max)
{}			}

			private struct WorkTerrainData
			{
			}

			private const int MaxLogCommand = 4;
			private const int Version = 35;
			private Mode m_Mode;
			private int m_UseCount;
			private RewindCommandWriter[] m_Writers;
			private RewindCommandWriter m_Writer;
			private RewindCommandReader m_Reader;
			private int m_PreviewIndex;
			private Stream m_LatestStream;
			private Dictionary<int, string> m_GodChangedInfos;
			private List<LatestInspectorData> m_LatestInspectors;
			private HashSet<string> m_AbsentPids;
			private string m_FieldBgmPlayerPhaseBgm;
			private string m_FieldBgmEnemyPhaseBgm;
			private string m_FieldBgmAllyPhaseBgm;
			private string m_FieldBgmWarSituation;
			private int m_FieldBgmSpecialTurn;
			private string m_PostChangeBgmEvent;
			private BattleCalcData m_BattleCalcData;
			private int m_UnitPhaseCountPos;
			private int m_UnitPhaseCount;
			private int m_UnitPhaseBeginOnePos;
			private int m_UnitPhaseBeginCountPos;
			private int m_UnitPhaseBeginCount;
			private int m_UnitPhaseBeginFlags;
			private int m_TerrainSetCountPos;
			private int m_TerrainSetCount;
			private int m_OverlapCountPos;
			private int m_OverlapCount;
			private int m_RangeCountPos;
			private int m_RangeCount;
			private int m_EffectDeleteCountPos;
			private int m_EffectDeleteCount;
			private bool m_HasMaterialFloat;
			private bool m_HasMaterialColor;
			private int m_PositionListCountPos;
			private List<byte> m_PositionListUnits;
			private List<WorkTerrainData> m_WorkTerrains;
			private OverlapDataPool m_OverlapPool;
			private Dictionary<int, OverlapData> m_LatestOverlaps;
			private Dictionary<int, OverlapData> m_PostapplyOverlaps;
			private MapKillBonus.KindImage m_KillBonusKindImage;
			private SkillArray m_Skills;
			private UnitItem m_UnitItem;
			private UnitItemList m_UnitItemList;
			private GameParam.Holder m_MaxUseCountNormalHolder;
			private GameParam.Holder m_MaxUseCountHardHolder;
			private GameParam.Holder m_MaxUseCountLunaticHolder;
			private GameParam.Holder m_MaxSplitHolder;

			public bool IsEnable()
			{
				if (SingletonClass<GameUserData>.Instance.IsRewindEnable)
				{
					int maxUseCount = GetMaxUseCount();
					if (maxUseCount < 0 || m_UseCount < maxUseCount)
					{
						return true;
					}
				}

				return false;
			}

			public int GetMaxUseCount()
			{
				GameUserData instance = SingletonClass<GameUserData>.Instance;
				Difficulty difficulty;
				if (instance.Chapter != null && instance.Chapter.IsFlag(ChapterData.Flags.Challenge))
				{
					difficulty = GameUserData.GetChallengeDifficulty(instance.ChallengeLevel);
				}
				else if (instance.Status.Test(GameUserData.Statuses.RestartMap | GameUserData.Statuses.RecollectionMap) && instance.Chapter.HoldLevel != 0)
				{
					difficulty = instance.GetEvilDifficulty();
				}
				else
				{
					difficulty = instance.GetDifficulty(false);
				}

				if (difficulty == Difficulty.Lunatic)
				{
				}
				else if (difficulty == Difficulty.Hard)
				{
				}
				else
				{
				}

				return m_MaxUseCountNormalHolder.GetInt();
			}

			public bool IsPreviewing()
			{
				return m_Mode == Mode.Read;
			}

			protected override void Preadd(CommandWriter writer)
			{
				DeleteOldCommandsIfNotEnoughSpace(writer);
			}

			private void DeleteOldCommandsIfNotEnoughSpace(CommandWriter writer)
			{
				int size = writer.Size;
				int numCommand = m_NumCommand;
				uint maxCommandCount = MaxCommandCount;
				int position = m_CommandStream.Position;
				int bufferLength = m_CommandStreamBuffer.Length;
				int maxSplit = m_MaxSplitHolder.GetInt();
				int threshold;
				if (writer.Type == 1 && m_NumSplit >= maxSplit)
				{
					threshold = m_NumSplit - maxSplit + 1;
				}
				else
				{
					if (numCommand < maxCommandCount && position + size + 4 <= bufferLength)
					{
						return;
					}

					threshold = 0;
				}

				maxCommandCount = MaxCommandCount;
				if (maxCommandCount != 0)
				{
					int commandCount = 0;
					int newTopCommandIndex = 1;
					do
					{
						Command command = m_Commands[newTopCommandIndex - 1];
						if (command.Type == 1)
						{
							commandCount++;
							int tail = command.Tail;
							if (threshold <= commandCount && size + 4 <= tail)
							{
								if (newTopCommandIndex > -1)
								{
									if (newTopCommandIndex < MaxCommandCount)
									{
										DeleteOldCommands(newTopCommandIndex, commandCount);
										return;
									}

									DeleteUnneededUnits(-1);
									goto Done;
								}

								break;
							}
						}

						newTopCommandIndex++;
					}
					while (newTopCommandIndex - 1 < MaxCommandCount);
				}

				DeleteUnneededUnits(-1);
				Done:
					Clear();
			}

			private void DeleteOldCommands(int newTopCommandIndex, int numDeleteSplit)
			{
				DeleteUnneededUnits(newTopCommandIndex);
				if (newTopCommandIndex - 1U < (uint)m_Commands.Length)
				{
					int tail = m_Commands[newTopCommandIndex - 1].Tail;
					Buffer.BlockCopy(m_CommandStreamBuffer, tail, m_CommandStreamBuffer, 0, m_CommandStreamBuffer.Length - tail);
					Array.Copy(m_Commands, newTopCommandIndex, m_Commands, 0, m_Commands.Length - newTopCommandIndex);
					m_NumCommand -= newTopCommandIndex;
					m_NumSplit -= numDeleteSplit;
					for (int i = 0; i < m_NumCommand; i++)
					{
						m_Commands[i].Offset -= tail;
						if (m_Commands[i].Offset < 0)
						{
							DeleteUnneededUnits(-1);
							Clear();
							return;
						}
					}

					m_CommandStream.Position -= tail;
					if (m_CommandStream.Position < 0)
					{
						DeleteUnneededUnits(-1);
						Clear();
					}
				}
			}

			private void DeleteUnneededUnits(int newTopCommandIndex = -1)
			{
				if (newTopCommandIndex < 0)
				{
					newTopCommandIndex = m_NumCommand;
				}

				for (int i = 0; i < newTopCommandIndex; i++)
				{
					Command command = m_Commands[i];
					int version;
					if (command.Type == (int)RewindType.TransferV0)
					{
						version = 0;
					}
					else if (command.Type == (int)RewindType.TransferV1)
					{
						version = 1;
					}
					else
					{
						continue;
					}

					m_Reader.Prepare(command);
					ReadTransferImpl(version, out int mapHistoryIndex, out Force.Type forceType, out Force.Type nextForceType, out int prevUnitMapHistoryIndex, out long status, out bool isReadUnitItemList, out bool isGodChanged, out string gid, out string actualGid, out string rnid);
					if (forceType < Force.Type.MapNum && nextForceType == Force.Type.Empty)
					{
						SingletonClass<RewindUnitMap>.Instance.Delete(mapHistoryIndex);
					}
				}
			}

			public void Variable(string key)
			{
				if (m_Mode == Mode.Write && IsEnable())
				{
					GameVariable variable = SingletonClass<GameUserData>.Instance.Variable;
					m_Writer.Prepare(RewindType.Variable);
					m_Writer.WriteVariableKey(key);
					if (!variable.IsExist(key))
					{
						m_Writer.WriteByte(0);
					}
					else
					{
						string str = variable.GetString(key);
						if (str == null)
						{
							m_Writer.WriteByte(2);
							m_Writer.WriteInt(variable.GetNumber(key));
						}
						else
						{
							m_Writer.WriteByte(1);
							m_Writer.WriteString(variable.GetString(key));
						}
					}

					Add(m_Writer);
				}
			}

			private void ReadTransferImpl(int version, out int mapHistoryIndex, out Force.Type forceType, out Force.Type nextForceType, out int prevUnitMapHistoryIndex, out long status, out bool isReadUnitItemList, out bool isGodChanged, out string gid, out string actualGid, out string rnid)
			{
				mapHistoryIndex = m_Reader.ReadUnitByIndex();
				forceType = m_Reader.ReadForce();
				nextForceType = m_Reader.ReadForce();
				prevUnitMapHistoryIndex = m_Reader.ReadUnitByIndex();
				status = m_Reader.ReadStatus();
				isReadUnitItemList = false;
				switch (nextForceType)
				{
					case (Force.Type)0:
					case (Force.Type)3:
					case (Force.Type)4:
					case (Force.Type)5:
						m_Reader.ReadUnitItemList(m_UnitItemList);
						isReadUnitItemList = true;
						break;
				}

				isGodChanged = m_Reader.ReadBool();
				gid = null;
				if (version < 1)
				{
					actualGid = null;
				}
				else
				{
					if (isGodChanged)
					{
						gid = m_Reader.ReadGid();
					}

					actualGid = null;
					if (m_Reader.ReadBool())
					{
						actualGid = m_Reader.ReadGid();
					}
				}

				rnid = null;
				if (m_Reader.ReadBool())
				{
					rnid = m_Reader.ReadRnid();
				}
			}

			public Rewind()
			{
				m_MaxUseCountNormalHolder = new GameParam.Holder("巻き戻し最大回数ノーマル");
				m_MaxUseCountHardHolder = new GameParam.Holder("巻き戻し最大回数ハード");
				m_MaxUseCountLunaticHolder = new GameParam.Holder("巻き戻し最大回数ルナティック");
				m_MaxSplitHolder = new GameParam.Holder("巻き戻し最大項目数");
			}
		}

		private enum RewindType
		{
			PhaseBegin = 2,
			PhaseNext,
			PickUp,
			Fixed,
			Talk,
			Attack,
			Rod,
			EngageCharge,
			Destroy,
			ItemUse,
			Trade,
			Visit,
			Breakdown,
			Escape,
			Door,
			Torch,
			TreasureBox,
			Transporter,
			Dance,
			Guard,
			OverlapSkill,
			CommandSkill,
			VisionCreate,
			VisionDelete,
			DestroyVillage,
			EventBattle,
			BattleCalc,
			MindDone,
			GainItem,
			Status,
			Hp,
			BaseCapability,
			EngageCount,
			ExtraSight,
			Exp,
			LevelUp,
			ClassChange,
			Position,
			Angle,
			PrivateSkill,
			EnhanceFactorItem,
			AIActive,
			AIBand,
			AIPriority,
			AISequence,
			AIValue,
			AIProhibitEngageAttack,
			AIProhibitRod,
			AIProhibitOverlap,
			AIRerewarp,
			AIRerewarpCount,
			Engage,
			Dead,
			TransferV0,
			ReviveV0,
			UnitPhaseBegin,
			UnitPhaseEnd,
			UnitItem,
			UnitItemList,
			Dispos,
			GodCreate,
			GodDelete,
			GodConnect,
			GodDisconnect,
			GodChange,
			GodExp,
			GodLevelUpV0,
			GodDarkness,
			GodState,
			RelianceScore,
			TransporterData,
			CannonShells,
			TerrainOpen,
			TerrainBroken,
			TerrainSet,
			Overlap,
			Gold,
			Material,
			PieceOfBond,
			Variable,
			KizunaRecord,
			WinRule,
			WinRuleEnemyNum,
			WinRuleLimitTurn,
			WinRuleMID,
			FieldBgmPhaseBgm,
			FieldBgmWarSituation,
			EngageBreak,
			Range,
			GodEscaping,
			GodNotifyLevelCapTalk,
			AIEngageAttackOnceDone,
			TerrainAction,
			DangerShowing,
			MapKillBonus,
			PutOff,
			GodDirty,
			EffectCreate,
			EffectDelete,
			MaterialFloat,
			MaterialColor,
			FieldBgmSpecialTurn,
			PostChangeBgmEvent,
			TerrainEndurance,
			TerrainState,
			LoseRuleMID,
			BattleStart,
			PhaseBeginAfter,
			ClearRing,
			MapKillBonusCount,
			UnitRecord,
			ExtraHpStock,
			EngageTurn,
			EngageWait,
			EngageSummon,
			TransferV1,
			MapSightUsable,
			PlainHpStock,
			Contract,
			FullBullet,
			ResetLockTarget,
			ReviveV1,
			Enchant,
			EnchantWeapon,
			AIBulletPattern,
			GodLevelUpV1,
			PositionList,
			AIMoveLimit,
			TerrainActionMove,
			AIMagicShieldOnceDone,
			RandomGame,
			LockTarget,
			AIEnchantWeaponDone
		}

		private class RewindCommandWriter : CommandWriter
		{
			public void Prepare(RewindType type)
			{
				Prepare((byte)type);
			}

			public RewindCommandWriter()
			{
				;
			}
		}

		private class RewindCommandReader : CommandReader
		{

			public int ReadUnitByIndex()
			{
				if (m_Buffer.Length < m_Position + 1)
				{
					return 0;
				}

				return m_Buffer[m_Position++];
			}

			public long ReadStatus()
			{
				byte[] buffer = m_Buffer;
				int position = m_Position;
				if (buffer.Length < position + 8)
				{
					return 0;
				}

				long value = BitConverter.ToInt64(buffer, position);
				m_Position += 8;
				return value;
			}

			public Force.Type ReadForce()
			{
				return (Force.Type)ReadByte();
			}

			public void ReadUnitItemList(UnitItemList itemList)
			{
				itemList.Deserialize(this);
			}
		}

		private class RewindUnitMap : UnitMapBase<RewindUnitMap, RewindUnitMap.Data>
		{
			public struct Data : IData
			{
				public Unit unit { readonly get; set; }

				public Force.Type forceType;
				public Stream stream;
				public byte[] buffer;
				public bool isRestoredInPreview;
				public bool isCreatedInPreview;
				public bool isUsedInPreview;
				public bool isBeforeDisposInPreview;
				public bool IsUsed()
{return default;}
				public void Clear()
				{
					unit = null;
					forceType = 0;
					stream = null;
					buffer = null;
					isRestoredInPreview = false;
					isCreatedInPreview = false;
					isUsedInPreview = false;
					isBeforeDisposInPreview = false;
				}
			}

			private const int StreamBufferSize = 5120;

			public RewindUnitMap()
			{
				;
			}
		}

		public const byte InvalidIndex = byte.MaxValue;
		private const byte Version = 1;
		private static bool s_IsSerializeDisabled;
		private const int UnitStreamBufferSize = 5120;

		public static void Variable(string key)
		{
			Rewind rewind = Rewind.Instance;
			if (rewind == null)
			{
				return;
			}

			rewind.Variable(key);
		}

		public static bool RewindIsPreviewing()
		{
			if (Rewind.Instance == null)
			{
				return false;
			}

			return Rewind.Instance.IsPreviewing();
		}
	}
}
