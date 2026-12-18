using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace App
{
	public class SkillArray
	{
		public struct Entity
		{
			private uint Value;
			public int Index
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return (int)(Value & 0xfff);
				}

				[MethodImpl((MethodImplOptions)256)]
				set
				{
					Value = (Value & 0xfffff000u) | (uint)(value & 0xfff);
				}
			}

			public int Group
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return (int)((Value >> 12) & 0xff);
				}

				[MethodImpl((MethodImplOptions)256)]
				set
				{
					uint v = Value;
					Value = (v & 0xfff00000u) | (v & 0xfffu) | ((uint)(value & 0xff) << 12);
				}
			}

			public int Age
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return (int)((Value >> 20) & 0xff);
				}

				[MethodImpl((MethodImplOptions)256)]
				set
				{
					uint v = Value;
					Value = (v & 0xf0000000u) | (v & 0xfffffu) | ((uint)(value & 0xff) << 20);
				}
			}

			public SkillData.Categorys Category
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return (SkillData.Categorys)(Value >> 28);
				}

				[MethodImpl((MethodImplOptions)256)]
				set
				{
					Value = (Value & 0xfffffffu) | ((uint)value << 28);
				}
			}

			public SkillData Skill
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return StructData<SkillData>.UnsafeGet((int)(Value & 0xfff));
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public Entity(int index, int group, SkillData.Categorys category, int age = 0)
			{
				Value = (uint)(index | (group << 12) | ((int)category << 28) | (age << 20));
			}
		}

		public struct Enumerator : IEnumerator<SkillData>, IEnumerator, IDisposable
		{
			private SkillArray m_Array;
			private SkillData m_Current;
			private int m_Index;
			object IEnumerator.Current
			{
				get
				{
					return m_Current;
				}
			}

			public SkillData Current
			{
				get
				{
					return m_Current;
				}
			}

			public Enumerator(SkillArray skillArray)
			{
				m_Array = skillArray;
				m_Current = null;
				m_Index = 0;
			}

			public void Dispose()
			{
				m_Array = null;
				m_Current = null;
				m_Index = 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool MoveNext()
			{
				if (m_Index < m_Array.m_List.Count)
				{
					m_Current = m_Array.m_List[m_Index].Skill;
				}
				else
				{
					m_Current = null;
				}

				if (m_Current == null)
				{
					return false;
				}

				m_Index++;
				return true;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Reset()
			{
				m_Current = null;
				m_Index = 0;
			}
		}

		public const int MaxCount = 1280;
		public const int Capacity = 32;
		private const int Version = 1;
		private BitStruct m_Mask;
		private List<Entity> m_List;
		private SkillData.Flags m_Flags;
		private SkillData.CycleMasks m_Cycles;
		private SkillData.TimingMasks m_Timings;
		private SkillData.Attrs m_Efficacys;
		private SkillData.Attrs m_EfficacyIgnores;
		private SkillData.States m_BadStates;
		private SkillData.States m_BadIgnore;
		private WeaponLevels m_WeaponLevels;
		private bool m_IsEquipSkillFirstNull;
		public SkillData.Flags Flags
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_Flags;
			}
		}

		public int Count
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_List.Count;
			}
		}

		public SkillData this[int index]
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_List[index].Skill;
			}
		}

		public WeaponLevels WeaponLevels
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_WeaponLevels;
			}
		}

		public bool IsEquipSkillFirstNull
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return m_IsEquipSkillFirstNull;
			}

			set
			{
				m_IsEquipSkillFirstNull = value;
			}
		}

		public SkillArray()
		{
			m_Mask = new BitStruct(0x500);
			m_List = new List<Entity>(0x20);
			m_WeaponLevels = new WeaponLevels();
		}

		public SkillArray(SkillArray src)
		{
			Clear();
			Copy(src);
		}

		public Enumerator GetEnumerator()
		{
			return new Enumerator(this);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Test(string sid)
		{
			SkillData skill = StructData<SkillData>.TryGet(sid);
			if (skill != null)
			{
				return Test(skill);
			}

			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Test(SkillData skill)
		{
			if (skill == null)
			{
				return false;
			}

			return m_Mask[skill.Index];
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Test(SkillData.Flags flags)
		{
			return (m_Flags & flags) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public SkillData.States GetBadStates()
		{
			return m_BadStates;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Set(string[] sids, SkillData.Categorys category)
		{
			Clear();
			if (sids != null)
			{
				if (sids.Length > 0)
				{
					bool result = false;
					for (int i = 0; i < sids.Length; i++)
					{
						result |= AddImpl(sids[i], category, 0);
					}

					if (result)
					{
						UpdateImpl();
					}
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Add(string sid, SkillData.Categorys category, int age = 0)
		{
			if (string.IsNullOrEmpty(sid))
			{
				return false;
			}

			SkillData skill = StructData<SkillData>.Get(sid);
			if (skill == null)
			{
				return false;
			}

			if (!AddImpl(skill, category, age))
			{
				return false;
			}

			Update();
			return true;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Add(SkillData skill, SkillData.Categorys category, int age = 0)
		{
			if (skill == null)
			{
				return false;
			}

			if (m_Mask[skill.Index])
			{
				if (skill.Cycle != SkillData.Cycles.None)
				{
					for (int i = 0; i < m_List.Count; i++)
					{
						Entity entity = m_List[i];
						if (entity.Index == skill.Index)
						{
							entity.Age = age;
							m_List[i] = entity;
							UpdateImpl();
							return true;
						}
					}
				}

				return false;
			}

			bool replaced = false;
			if ((skill.PrivateFlag & SkillData.PrivateFlags.CanOverride) != 0)
			{
				for (int i = 0; i < m_List.Count; i++)
				{
					if (skill.Group == m_List[i].Group)
					{
						SkillData current = StructData<SkillData>.UnsafeGet(m_List[i].Index);
						if (skill.Priority < current.Priority)
						{
							return false;
						}

						if (i >= m_List.Count)
						{
							return false;
						}

						if (m_Mask[skill.Index])
						{
							return false;
						}

						m_Mask.Clear(m_List[i].Index);
						m_List[i] = new Entity(skill.Index, skill.Group, category, age);
						m_Mask.Set(m_List[i].Index);
						replaced = true;
						break;
					}
				}
			}

			if (!replaced)
			{
				Entity added = new Entity(skill.Index, skill.Group, category, age);
				m_List.Add(added);
				m_Mask.Set(skill.Index);
			}

			UpdateImpl();
			return true;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool AddWithoutUpdate(SkillData skill, SkillData.Categorys category, int age = 0)
		{
			if (skill != null)
			{
				int index = skill.Index;
				if (!m_Mask[index])
				{
					if ((((byte)skill.PrivateFlag >> 1) & 1) != 0 && m_List.Count > 0)
					{
						for (int i = 0; i < m_List.Count; i++)
						{
							if (skill.Group == m_List[i].Group)
							{
								if (skill.Priority < StructData<SkillData>.UnsafeGet(m_List[i].Index).Priority)
								{
									return false;
								}

								if (m_List.Count <= i)
								{
									return false;
								}

								if (m_Mask[skill.Index])
								{
									return false;
								}

								m_Mask[m_List[i].Index] = false;
								m_List[i] = new SkillArray.Entity(skill.Index, skill.Group, category, age);
								m_Mask[m_List[i].Index] = true;
								return true;
							}
						}
					}

					m_List.Add(new SkillArray.Entity(index, skill.Group, category, age));
					m_Mask[index] = true;
					return true;
				}

				if (skill.Cycle != 0)
				{
					for (int i = 0; i < m_List.Count; i++)
					{
						if (m_List[i].Index == index)
						{
							SkillArray.Entity entity = m_List[i];
							entity.Age = age;
							m_List[i] = entity;
							return true;
						}
					}
				}
			}

			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Update()
		{
			m_Efficacys = 0;
			m_EfficacyIgnores = 0;
			m_BadStates = 0;
			m_BadIgnore = 0;
			m_Flags = 0;
			m_Cycles = 0;
			m_Timings = 0;
			m_WeaponLevels.Clear();
			for (int i = 0; i < m_List.Count; i++)
			{
				SkillData skill = m_List[i].Skill;
				if (skill != null)
				{
					m_Flags |= skill.Flag;
					m_Cycles |= skill.CycleMask;
					m_Timings |= skill.TimingMask;
					m_Efficacys |= skill.Efficacy;
					m_EfficacyIgnores |= skill.EfficacyIgnore;
					m_BadStates |= skill.BadState;
					m_BadIgnore |= skill.BadIgnore;
					if (skill.GetWeaponLevelMask().Exist)
					{
						m_WeaponLevels.Add(skill.WeaponLevel);
					}
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Add(string[] sids, SkillData.Categorys category)
		{
			bool result = false;
			if (sids != null)
			{
				if (sids.Length < 1)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < sids.Length; i++)
					{
						result |= AddImpl(sids[i], category, 0);
					}

					if (result)
					{
						UpdateImpl();
					}
				}
			}

			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Add(SkillArray src)
		{
			bool result = false;
			if (src != null)
			{
				for (int i = 0; i < src.m_List.Count; i++)
				{
					result |= AddImpl(src.m_List[i].Skill, src.m_List[i].Category, src.m_List[i].Age);
				}

				if (result)
				{
					Update();
				}
			}

			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Sort()
		{
			m_List.Sort((a, b) => a.Skill.Priority - b.Skill.Priority);
		}

		[MethodImpl((MethodImplOptions)256)]
		private bool AddImpl(string sid, SkillData.Categorys category, int age)
		{
			if (!string.IsNullOrEmpty(sid))
			{
				SkillData skill = StructData<SkillData>.Get(sid);
				if (skill != null)
				{
					int index = skill.Index;
					if (!m_Mask[index])
					{
						if ((((byte)skill.PrivateFlag >> 1) & 1) != 0 && m_List.Count > 0)
						{
							for (int i = 0; i < m_List.Count; i++)
							{
								if (skill.Group == m_List[i].Group)
								{
									if (skill.Priority < StructData<SkillData>.UnsafeGet(m_List[i].Index).Priority)
									{
										return false;
									}

									if (m_List.Count <= i)
									{
										return false;
									}

									if (m_Mask[skill.Index])
									{
										return false;
									}

									m_Mask[m_List[i].Index] = false;
									m_List[i] = new SkillArray.Entity(skill.Index, skill.Group, category, age);
									m_Mask[m_List[i].Index] = true;
									return true;
								}
							}
						}

						m_List.Add(new SkillArray.Entity(index, skill.Group, category, age));
						m_Mask[index] = true;
						return true;
					}

					if (skill.Cycle != 0)
					{
						for (int i = 0; i < m_List.Count; i++)
						{
							if (m_List[i].Index == index)
							{
								SkillArray.Entity entity = m_List[i];
								entity.Age = age;
								m_List[i] = entity;
								return true;
							}
						}
					}
				}
			}

			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		private bool AddImpl(SkillData skill, SkillData.Categorys category, int age)
		{
			if (skill != null)
			{
				int index = skill.Index;
				if (!m_Mask[index])
				{
					if ((((byte)skill.PrivateFlag >> 1) & 1) != 0 && m_List.Count > 0)
					{
						for (int i = 0; i < m_List.Count; i++)
						{
							if (skill.Group == m_List[i].Group)
							{
								if (skill.Priority < this[i].Priority)
								{
									return false;
								}

								if (m_List.Count <= i)
								{
									return false;
								}

								if (m_Mask[skill.Index])
								{
									return false;
								}

								m_Mask[m_List[i].Index] = false;
								m_List[i] = new SkillArray.Entity(skill.Index, skill.Group, category, age);
								m_Mask[m_List[i].Index] = true;
								return true;
							}
						}
					}

					m_List.Add(new SkillArray.Entity(skill.Index, skill.Group, category, age));
					m_Mask[index] = true;
					return true;
				}

				if (skill.Cycle != 0)
				{
					for (int i = 0; i < m_List.Count; i++)
					{
						if (m_List[i].Index == index)
						{
							SkillArray.Entity entity = m_List[i];
							entity.Age = age;
							m_List[i] = entity;
							return true;
						}
					}
				}
			}

			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		private bool AddSyncImpl(Unit unit, SkillData skill, SkillData.Categorys category)
		{
			bool result = false;
			for (int i = 0; i < skill.SyncSkills.Count; i++)
			{
				SkillData sync = skill.SyncSkills[i];
				if (!skill.IsSyncCondition(unit, i))
				{
					continue;
				}

				if (AddImpl(sync, category, 0))
				{
					if (sync.SyncSkills.Count > 0)
					{
						AddSyncImpl(unit, sync, category);
					}

					result = true;
				}
			}

			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Commit(Unit unit)
		{
			bool changed = false;
			for (int i = 0; i < m_List.Count; i++)
			{
				SkillData skill = GetSkill(i);
				if (skill.SyncSkills.Count > 0)
				{
					changed |= AddSyncImpl(unit, skill, m_List[i].Category);
				}
			}

			if (changed)
			{
				Update();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private void UpdateImpl()
		{
			m_Efficacys = 0;
			m_EfficacyIgnores = 0;
			m_BadStates = 0;
			m_BadIgnore = 0;
			m_Flags = 0;
			m_Cycles = 0;
			m_Timings = 0;
			m_WeaponLevels.Clear();
			for (int i = 0; i < m_List.Count; i++)
			{
				SkillData skill = m_List[i].Skill;
				if (skill != null)
				{
					m_Flags |= skill.Flag;
					m_Cycles |= skill.CycleMask;
					m_Timings |= skill.TimingMask;
					m_Efficacys |= skill.Efficacy;
					m_EfficacyIgnores |= skill.EfficacyIgnore;
					m_BadStates |= skill.BadState;
					m_BadIgnore |= skill.BadIgnore;
					if (skill.GetWeaponLevelMask().Exist)
					{
						m_WeaponLevels.Add(skill.WeaponLevel);
					}
				}
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Clear()
		{
			m_List.Clear();
			m_Mask.Clear();
			m_Efficacys = 0;
			m_EfficacyIgnores = 0;
			m_BadStates = 0;
			m_BadIgnore = 0;
			m_Flags = 0;
			m_Cycles = 0;
			m_Timings = 0;
			m_WeaponLevels.Clear();
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Copy(SkillArray src)
		{
			m_List.Clear();
			m_Mask.Clear();
			m_Efficacys = 0;
			m_EfficacyIgnores = 0;
			m_BadStates = 0;
			m_BadIgnore = 0;
			m_Flags = 0;
			m_Cycles = 0;
			m_Timings = 0;
			m_WeaponLevels.Clear();
			if (src != null)
			{
				for (int i = 0; i < src.m_List.Count; i++)
				{
					m_List.Add(src.m_List[i]);
					m_Mask.Set(m_List[i].Index);
				}

				m_Flags = src.m_Flags;
				m_Cycles = src.m_Cycles;
				m_Timings = src.m_Timings;
				m_Efficacys = src.m_Efficacys;
				m_EfficacyIgnores = src.m_EfficacyIgnores;
				m_BadStates = src.m_BadStates;
				m_BadIgnore = src.m_BadIgnore;
				m_WeaponLevels.Copy(src.m_WeaponLevels);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Change(int index)
		{
			bool changed = false;
			for (int i = 0; i < m_List.Count; i++)
			{
				SkillData skill = GetSkill(i);
				SkillData[] changes = skill.ChangeSkills;
				if (changes.Length > 1 && index < changes.Length)
				{
					SkillData change = changes[index];
					if (change != null && !m_Mask[change.Index])
					{
						m_Mask.Clear(m_List[i].Index);
						m_List[i] = new Entity(change.Index, change.Group, m_List[i].Category, m_List[i].Age);
						m_Mask.Set(m_List[i].Index);
						changed = true;
					}
				}
			}

			if (changed)
			{
				Update();
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public SkillData GetSkill(int index)
		{
			return m_List[index].Skill;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int GetAge(int index)
		{
			return m_List[index].Age;
		}

		[MethodImpl((MethodImplOptions)256)]
		public SkillData.Categorys GetCategory(int index)
		{
			return m_List[index].Category;
		}

		public int CalcWork(int value, SkillData.Works work)
		{
			if (Test(SkillData.Flags.HasWork))
			{
				for (int i = 0; i < Count; i++)
				{
					SkillData skill = GetSkill(i);
					if (skill.Work == work)
					{
						value = skill.CalcWork(value);
					}
				}
			}

			return value;
		}
	}
}
