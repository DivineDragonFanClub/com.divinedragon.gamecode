using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class AssetTable : StructData<AssetTable>
	{
		public enum Modes
		{
			Common,
			Onmap,
			Combat,
			Gmap,
			Num
		}

		public enum States
		{
			None,
			Engaging,
			EngageAttack,
			EngageLinkAttackMain,
			EngageLinkAttackSub
		}

		public class Accessory
		{
			public string Locator { get; private set; }
			public string Model { get; private set; }

			public bool Exist
			{
				get
				{
					return !string.IsNullOrEmpty(Locator);
				}
			}

			public override string ToString()
			{
				return string.Format("{0}, {1}", Locator, Model);
			}

			public Accessory()
			{
			}
		}

		public class AccessoryList : List<Accessory>
		{
			public void TryAdd(Accessory accessory)
			{
				if (string.IsNullOrEmpty(accessory.Locator))
				{
					return;
				}

				Add(accessory);
			}

			public override string ToString()
			{
				if (Count > 0)
				{
					System.Text.StringBuilder builder = new System.Text.StringBuilder();
					for (int i = 0; i < Count; i++)
					{
						builder.Append("{");
						builder.Append(this[i].ToString());
						builder.Append("},");
					}

					return builder.ToString();
				}

				return "empty";
			}

			public AccessoryList()
			{
				;
			}
		}

		private class ConditionIndexes
		{
			private List<List<int>> m_List;
			public void Clear()
			{
				m_List.Clear();
			}

			public void Add(List<int> indexes)
			{
				m_List.Add(indexes);
			}

			public void Commit()
			{
				return;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool Test(ConditionFlags flags)
			{
				for (int i = 0; i < m_List.Count; i++)
				{
					List<int> indexes = m_List[i];
					if (indexes.Count < 1)
					{
						return false;
					}

					bool result = false;
					for (int j = 0; j < indexes.Count; j++)
					{
						result |= flags.Test(indexes[j]);
					}

					if (!result)
					{
						return false;
					}
				}

				return true;
			}

			public ConditionIndexes()
			{
				m_List = new List<List<int>>();
			}
		}

		private class ConditionFlags
		{
			private BitStruct m_Bits;
			private List<string> m_Keys;
			private List<int> m_Hits;
			private Dictionary<string, int> m_Dics;

			public ConditionFlags()
			{
				m_Bits = new BitStruct(0x1000);
				m_Keys = new List<string>(0x100);
				m_Hits = new List<int>(0x100);
				m_Dics = new Dictionary<string, int>(0x100);
			}

			public void Clear()
			{
				m_Keys.Clear();
				m_Dics.Clear();
				m_Hits.Clear();
				// Ghidra 0x7101BAFA50 works on the raw byte array: bytes 0..0xFF cleared (bits 0..2047, conditions set),
				// bytes 0x100..0x1FF filled with 0xFF (bits 2048..4095, "not negated"). BitStruct.Clear/Fill take bit
				// indexes, so the decomp's (0, 0x100)/(0x100, 0x100) only touched 256 bits and made conditions
				// 256..511 always true.
				m_Bits.Clear(0, 0x800);
				m_Bits.Fill(0x800, 0x800);
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool Test(int index)
			{
				return m_Bits.Get(index);
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool Test(string key)
			{
				return m_Dics.ContainsKey(key);
			}

			public void Add(string[] keys)
			{
				if (keys != null)
				{
					for (int i = 0; i < keys?.Length; i++)
					{
						Add(keys[i]);
					}
				}
			}

			public void Add(string key)
			{
				if (!string.IsNullOrEmpty(key) && !m_Dics.ContainsKey(key))
				{
					int index = 0;
					if (s_ConditionIndexes.TryGetValue(key, out index))
					{
						m_Bits[index] = true;
						m_Bits[index + 2048] = false;
					}
					else
					{
						index = 0;
					}

					m_Keys.Add(key);
					m_Dics.Add(key, index);
				}
			}

#if UNITY_EDITOR
			public string[] Snapshot() => m_Keys.ToArray();

			// Apply the unit edit before the person supplies its defaults, as in Setup(Unit).
			public void AddViewerEdit(PersonData person, UnitEdit edit)
			{
				if (person != null && edit != null && edit.IsEnable())
					AddGender(Unit.GetGender(edit, person), Unit.GetDressGender(edit, person));
			}

			// Used only on the editor's private flags. The compiled rule reads the positive
			// bit and its inverse, so this also detects a rule disabled by an extra key.
			public bool TestWithExtra(ConditionIndexes rule, string key)
			{
				int index = s_ConditionIndexes[key];
				m_Bits[index] = true;
				m_Bits[index + BitCount] = false;
				bool matches = rule.Test(this);
				m_Bits[index] = false;
				m_Bits[index + BitCount] = true;
				return matches;
			}
#endif

			public void Add(ItemData item)
			{
				if (item == null || item.Index == 0)
				{
					Add("武器無し");
				}
				else
				{
					Add(item.Iid);
					Add(item.Aid);
					Add(ItemData.GetKindName(item.Kind));
					if (item.IsBullet())
					{
						Add("弾丸");
					}

					if (item.IsDragon())
					{
						Add("竜石");
					}
				}
			}

			public void Add(Force.Type force)
			{
				if ((uint)force > 2)
				{
					return;
				}

				string item = null;
				switch (force)
				{
					case Force.Type.Player:
						item = "青軍";
						break;
					case Force.Type.Enemy:
						item = "赤軍";
						break;
					case Force.Type.Ally:
						item = "緑軍";
						break;
				}

				Add(item);
			}

			private static States GetState(Unit unit)
			{
				if (unit != null)
				{
					if (unit.GetStatus().Test(Unit.Status.EngageAttack))
					{
						SkillData skill = unit.GetEngageAttack();
						if (skill != null)
						{
							if ((skill.Flag & (SkillData.Flags)8) == 0)
							{
								return States.EngageAttack;
							}

							if (unit.GetStatus().Test(Unit.Status.EngageLinked))
							{
								return States.EngageLinkAttackSub;
							}

							return States.EngageLinkAttackMain;
						}
					}

					if (unit.GetStatus().Test(Unit.Status.Engaging))
					{
						return States.Engaging;
					}
				}

				return States.None;
			}

			public void Add(Unit unit)
			{
				AssetTable.States state = GetState(unit);
				if (state != 0)
				{
					GodUnit god = unit.GodUnit;
					if (god == null)
					{
						Add(state, null, false);
					}
					else
					{
						Add(state, god.Data, god.IsDarkness);
					}
				}

				UnitAccessoryList accessoryList = unit.AccessoryList;
				uint mask = 0;
				for (int i = 0; i < accessoryList.Count; i++)
				{
					if (accessoryList[i].IsExist())
					{
						AccessoryData data = accessoryList[i].GetData();
						Add(data.Aid);
						Add(data.Asset);
						mask |= (uint)data.Mask;
					}
				}

				if ((mask & 1) == 0)
				{
					Add("体アクセサリ無し");
				}

				if (((mask >> 1) & 1) == 0)
				{
					Add("頭アクセサリ無し");
				}

				if (((mask >> 2) & 1) == 0)
				{
					Add("顔アクセサリ無し");
				}

				if (((mask >> 3) & 1) == 0)
				{
					Add("背アクセサリ無し");
				}
			}

			public void AddGender(Gender gender, Gender dressGender)
			{
				if (m_Dics.ContainsKey("性別"))
				{
					return;
				}

				if (gender == Gender.Male)
				{
					Add("男性");
				}
				else if (gender == Gender.Female)
				{
					Add("女性");
				}

				if (dressGender == Gender.Male)
				{
					Add("男装");
				}
				else if (dressGender == Gender.Female)
				{
					Add("女装");
				}

				Add("性別");
			}

			public void AddGender(PersonData person)
			{
				if (m_Dics.ContainsKey("性別"))
				{
					return;
				}

				Gender gender;
				Gender dressGender;
				Unit hero;
				if ((person.IsDerivedHero() || person.IsHero()) && (hero = UnitPool.GetHero(false)) != null)
				{
					gender = hero.GetGender();
					dressGender = hero.GetDressGender();
				}
				else
				{
					gender = person.Gender;
					dressGender = person.GetDressGender();
				}

				AddGender(gender, dressGender);
			}

			public void AddGender(Unit unit)
			{
				Gender gender = unit.GetGender();
				Gender dressGender = unit.GetDressGender();
				AddGender(gender, dressGender);
			}

			public void AddGender(GodData goidData)
			{
				Gender gender = goidData.GetGender();
				Gender dressGender = goidData.GetGender();
				AddGender(gender, dressGender);
			}

			public void Add(PersonData person, JobData job, Force.Type force)
			{
				if (person != null)
				{
					Add(person.Pid);
					if (!string.IsNullOrEmpty(person.Aid))
					{
						Add(person.Aid);
					}

					if (!string.IsNullOrEmpty(person.Name))
					{
						Add(person.Name);
					}

					if (!string.IsNullOrEmpty(person.Belong))
					{
						Add(person.Belong);
					}

					AddGender(person);
				}

				if (job != null)
				{
					Add(job.Jid);
					if (job.IsRider())
					{
						Add("騎乗");
					}

					Add(BattleStyle.GetName(job.Style));
					Add(JobData.GetMoveTypeName(job.MoveType));
				}

				if ((uint)force < 3)
				{
					Add(force);
				}
				else if (((uint)force & 0xfffffffeU) == 4)
				{
					Add("青軍");
				}

				GameUserData userData = SingletonClass<GameUserData>.Instance;
				if (userData != null && SingletonClass<GameUserData>.Instance.Chapter != null)
				{
					Add(SingletonClass<GameUserData>.Instance.Chapter.Cid);
				}
			}

			public void Add(SkillArray skills)
			{
				if (skills != null)
				{
					for (int i = 0; i < skills.Count; i++)
					{
						SkillData skill = skills[i];
						if (skill.Condition == null)
						{
							Add(skills[i].Sid);
						}
					}
				}
			}

			public void Add(States state, [Optional] GodData godData, bool isDarkness = false)
			{
				switch (state)
				{
					case States.Engaging:
						Add("エンゲージ中");
						break;
					case States.EngageAttack:
						if (godData == null || !(godData.Gid == "GID_E001_敵チキ" || godData.Gid == "GID_E006_敵チキ"))
						{
							Add("エンゲージ技");
						}

						break;
					case States.EngageLinkAttackMain:
						Add("エンゲージ合体技");
						Add("メイン");
						break;
					case States.EngageLinkAttackSub:
						Add("エンゲージ合体技");
						Add("サブ");
						break;
				}

				if (godData == null)
				{
					return;
				}

				if (m_Dics.ContainsKey("エンゲージ開始") && godData.ChangeData.Length == 2)
				{
					godData = godData.MainData;
				}

				if ((uint)state - 1U < 4U)
				{
					godData = godData.MainData;
					Add(ReplaceGid2Eid(godData.Gid));
					Add("EID_" + godData.Mid.Substring(5));
					Add(godData.AssetID);
				}
				else
				{
					Add(godData.Gid);
					Add(godData.Mid);
					Add("紋章士");
					Add("神将");
					AddGender(godData);
					Add(godData.AssetID);
				}

				if (isDarkness)
				{
					Add("闇化");
				}
				else if (godData.ForceType != Force.Type.Enemy)
				{
					return;
				}

				if (Versus.IsValid())
				{
					return;
				}

				Add("闇紋章士");
			}

			private string ReplaceGid2Eid(string gid)
			{
				int startIndex;
				if (Versus.IsValid() && gid.StartsWith("GID_相手"))
				{
					startIndex = 6;
				}
				else
				{
					startIndex = 4;
				}

				return "EID_" + gid.Substring(startIndex);
			}
		}

		public struct Sound
		{
			public string VoiceID;
			public string FootstepID;
			public string MaterialID;
			public override string ToString()
			{
				System.Text.StringBuilder builder = new System.Text.StringBuilder();
				builder.AppendFormat("{0},", VoiceID);
				builder.AppendFormat("{0},", FootstepID);
				builder.AppendFormat("{0},", MaterialID);
				return builder.ToString();
			}
		}

		public class Result : IDisposable
		{
#if UNITY_EDITOR
			// A preview can follow the same matching rows, in order, before placeholder substitution.
			public Action<AssetTable> OnRowApplied { get; set; }
			public UnitEdit ViewerEdit { get; set; }
#endif
			public string Pid { get; private set; }
			public string Jid { get; private set; }
			public string BodyModel { get; private set; }
			public string DressModel { get; private set; }
			public string HeadModel { get; private set; }
			public string HairModel { get; private set; }
			public string RideModel { get; private set; }
			public string RideDressModel { get; private set; }
			public string LeftHand { get; private set; }
			public string RightHand { get; private set; }
			public string Trail { get; private set; }
			public string Magic { get; private set; }
			public string BodyAnim { get; private set; }
			public string RideAnim { get; private set; }
			public Color HairColor { get; private set; }
			public Color GradColor { get; private set; }
			public Color SkinColor { get; private set; }
			public Color ToonShadowColor { get; private set; }
			public Color MaskColor100 { get; private set; }
			public Color MaskColor075 { get; private set; }
			public Color MaskColor050 { get; private set; }
			public Color MaskColor025 { get; private set; }
			public float ScaleAll { get; private set; }
			public float ScaleHead { get; private set; }
			public float ScaleNeck { get; private set; }
			public float ScaleTorso { get; private set; }
			public float ScaleShoulders { get; private set; }
			public float ScaleArms { get; private set; }
			public float ScaleHands { get; private set; }
			public float ScaleLegs { get; private set; }
			public float ScaleFeet { get; private set; }
			public float VolumeBust { get; private set; }
			public float VolumeAbdomen { get; private set; }
			public float VolumeTorso { get; private set; }
			private float VolumeBaseArms { get; set; }
			private float VolumeBaseLegs { get; set; }
			private float VolumeScaleArms { get; set; }
			private float VolumeScaleLegs { get; set; }
			public float MapScaleAll { get; private set; }
			public float MapScaleHead { get; private set; }
			public float MapScaleWing { get; private set; }
			public Sound Sound { get; private set; }

			private string m_InfoAnim;
			private string m_TalkAnim;
			private string m_DemoAnim;
			private string m_HubAnim;
			private string m_ForceID;
			private string m_WeaponID;
			private List<string> m_BodyAnims;
			private AccessoryList m_Accessories;
			private Dictionary<string, Accessory> m_AccessoryDictionary;
			public float VolumeArms
			{
				get
				{
					return VolumeBaseArms * VolumeScaleArms;
				}
			}

			public float VolumeLegs
			{
				get
				{
					return VolumeBaseLegs * VolumeScaleLegs;
				}
			}

			public List<string> BodyAnims
			{
				get
				{
					return m_BodyAnims;
				}
			}

			public AccessoryList Accessories
			{
				get
				{
					return m_Accessories;
				}
			}

			public Result()
			{
				m_BodyAnims = new List<string>();
				m_Accessories = new AccessoryList();
				m_AccessoryDictionary = new Dictionary<string, Accessory>();
			}

			public Result Setup(Modes mode, Unit unit, ItemData equipped, params string[] conditions)
			{
				Clear();
				if (unit != null)
				{
					s_ConditionFlags.Add(conditions);
					if (unit.GetStatus().Test(Unit.Status.Vision))
					{
						Unit visionOwner = UnitUtil.GetVisionOwner(unit);
						if (visionOwner != null)
						{
							unit = visionOwner;
						}

						s_ConditionFlags.Add("残像");
					}

					if (unit.GetCurrentGodState() == GodState.Rampage)
					{
						s_ConditionFlags.Add("暴走");
					}

					s_ConditionFlags.AddGender(unit);
					JobData job = unit.Job;
					Force force = unit.Force;
					Force.Type forceType = force == null ? Force.Type.Empty : force.ForceType;
					s_ConditionFlags.Add(unit.Person, job, forceType);
					s_ConditionFlags.Add(unit.MaskSkill);
					s_ConditionFlags.Add(equipped);
					for (int index = 0; index < 8; index++)
					{
						UnitItem unitItem = unit.ItemList[index];
						if (unitItem.Index != 0 && !unitItem.IsWeapon() && unitItem.Kind != ItemData.Kinds.Rod)
						{
							s_ConditionFlags.Add((ItemData)unit.ItemList[index]);
						}
					}

					s_ConditionFlags.Add(unit);
					Commit(mode, unit.Person, unit.Job, equipped);
				}

				return this;
			}

			public Result Setup(Modes mode, GodData godData, bool isDarkness, params string[] conditions)
			{
				Clear();
				if (godData != null)
				{
					s_ConditionFlags.Add(conditions);
					s_ConditionFlags.Add(States.None, godData, isDarkness);
					Commit(mode, godData);
				}

				return this;
			}

			public Result Setup(AssetTable data)
			{
				Clear();
				if (data != null)
				{
					Commit(data);
					Replace(data.Mode);
				}

				return this;
			}

			public Result Setup(Modes mode, PersonData person, params string[] conditions)
			{
				Clear();
				JobData job;
				Force.Type force;
				if (person == null)
				{
					job = null;
					force = (Force.Type)7;
				}
				else
				{
					force = person.AssetForce;
					job = person.GetJob();
				}

				s_ConditionFlags.Add(conditions);
				s_ConditionFlags.Add(person, job, force);
				Commit(mode, person, job, null);
				return this;
			}

			public Result Setup(Modes mode, PersonData person, JobData job, ItemData equipped, params string[] conditions)
			{
				Clear();
				ConditionFlags flags = s_ConditionFlags;
				Force.Type force = person == null ? Force.Type.Empty : person.AssetForce;
#if UNITY_EDITOR
				flags.AddViewerEdit(person, ViewerEdit);
#endif
				flags.Add(person, job, force);
				s_ConditionFlags.Add(equipped);
				s_ConditionFlags.Add(conditions);
				Commit(mode, person, null, equipped);
				return this;
			}

			private void Commit(Modes mode)
			{
				List<AssetTable> list = s_SearchLists[(int)mode];
				for (int i = 0; i < list.Count; i++)
				{
					AssetTable data = list[i];
					if (data.m_ConditionIndexes.Test(s_ConditionFlags))
					{
						Commit(data);
					}
				}
			}

			private void Commit(Modes mode, PersonData person, JobData job, ItemData equipped)
			{
				if (person != null)
				{
					Pid = person.Pid;
				}

				if (job != null)
				{
					Jid = job.Jid;
				}

				Commit(mode);
				if (s_ConditionFlags.Test("赤軍"))
				{
					m_ForceID = "1";
				}
				else if (s_ConditionFlags.Test("緑軍"))
				{
					m_ForceID = "2";
				}
				else
				{
					m_ForceID = "0";
				}

				if (equipped != null)
				{
					switch (equipped.Kind)
					{
						case ItemData.Kinds.Sword:
							m_WeaponID = "Sw1";
							break;
						case ItemData.Kinds.Lance:
							m_WeaponID = "Lc1";
							break;
						case ItemData.Kinds.Axe:
							m_WeaponID = "Ax1";
							break;
						case ItemData.Kinds.Bow:
							m_WeaponID = "Bw1";
							break;
						case ItemData.Kinds.Dagger:
							m_WeaponID = "Dg1";
							break;
						case ItemData.Kinds.Magic:
							m_WeaponID = "Mg1";
							break;
						case ItemData.Kinds.Rod:
							m_WeaponID = "Rd1";
							break;
						case ItemData.Kinds.Fist:
							m_WeaponID = "Ft1";
							break;
						default:
							m_WeaponID = "No1";
							break;
					}
				}

				Replace(mode);
			}

			private void Commit(Modes mode, GodData godData)
			{
				Commit(mode);
				Replace(mode);
			}

			private void Commit(AssetTable data)
			{
#if UNITY_EDITOR
				OnRowApplied?.Invoke(data);
#endif
				string voiceID = null;
				string footstepID = null;
				string materialID = null;
				BodyModel = data.BodyModel == "null" ? null : (data.BodyModel != null ? data.BodyModel : BodyModel);
				DressModel = data.DressModel == "null" ? null : (data.DressModel != null ? data.DressModel : DressModel);
				HeadModel = data.HeadModel == "null" ? null : (data.HeadModel != null ? data.HeadModel : HeadModel);
				HairModel = data.HairModel == "null" ? null : (data.HairModel != null ? data.HairModel : HairModel);
				RideModel = data.RideModel == "null" ? null : (data.RideModel != null ? data.RideModel : RideModel);
				RideDressModel = data.RideDressModel == "null" ? null : (data.RideDressModel != null ? data.RideDressModel : RideDressModel);
				LeftHand = data.LeftHand == "null" ? null : (data.LeftHand != null ? data.LeftHand : LeftHand);
				RightHand = data.RightHand == "null" ? null : (data.RightHand != null ? data.RightHand : RightHand);
				Trail = data.Trail == "null" ? null : (data.Trail != null ? data.Trail : Trail);
				Magic = data.Magic == "null" ? null : (data.Magic != null ? data.Magic : Magic);
				BodyAnim = data.BodyAnim == "null" ? null : (data.BodyAnim != null ? data.BodyAnim : BodyAnim);
				RideAnim = data.RideAnim == "null" ? null : (data.RideAnim != null ? data.RideAnim : RideAnim);
				m_InfoAnim = data.InfoAnim == "null" ? null : (data.InfoAnim != null ? data.InfoAnim : m_InfoAnim);
				m_TalkAnim = data.TalkAnim == "null" ? null : (data.TalkAnim != null ? data.TalkAnim : m_TalkAnim);
				m_DemoAnim = data.DemoAnim == "null" ? null : (data.DemoAnim != null ? data.DemoAnim : m_DemoAnim);
				m_HubAnim = data.HubAnim == "null" ? null : (data.HubAnim != null ? data.HubAnim : m_HubAnim);
				string bodyAnim = data.BodyAnim;
				if (bodyAnim != null)
				{
					m_BodyAnims.Add(bodyAnim);
				}

				HairColor = AssetTable.HasColor(data.HairColor) ? data.HairColor : HairColor;
				GradColor = AssetTable.HasColor(data.GradColor) ? data.GradColor : GradColor;
				SkinColor = AssetTable.HasColor(data.SkinColor) ? data.SkinColor : SkinColor;
				ToonShadowColor = AssetTable.HasColor(data.ToonShadowColor) ? data.ToonShadowColor : ToonShadowColor;
				MaskColor100 = AssetTable.HasColor(data.MaskColor100) ? data.MaskColor100 : MaskColor100;
				MaskColor075 = AssetTable.HasColor(data.MaskColor075) ? data.MaskColor075 : MaskColor075;
				MaskColor050 = AssetTable.HasColor(data.MaskColor050) ? data.MaskColor050 : MaskColor050;
				MaskColor025 = AssetTable.HasColor(data.MaskColor025) ? data.MaskColor025 : MaskColor025;
				ScaleAll = data.ScaleAll == 0f ? ScaleAll : data.ScaleAll;
				ScaleHead = data.ScaleHead == 0f ? ScaleHead : data.ScaleHead;
				ScaleNeck = data.ScaleNeck == 0f ? ScaleNeck : data.ScaleNeck;
				ScaleTorso = data.ScaleTorso == 0f ? ScaleTorso : data.ScaleTorso;
				ScaleShoulders = data.ScaleShoulders == 0f ? ScaleShoulders : data.ScaleShoulders;
				ScaleArms = data.ScaleArms == 0f ? ScaleArms : data.ScaleArms;
				ScaleHands = data.ScaleHands == 0f ? ScaleHands : data.ScaleHands;
				ScaleLegs = data.ScaleLegs == 0f ? ScaleLegs : data.ScaleLegs;
				ScaleFeet = data.ScaleFeet == 0f ? ScaleFeet : data.ScaleFeet;
				VolumeBaseArms = data.VolumeArms == 0f ? VolumeBaseArms : data.VolumeArms;
				VolumeBaseLegs = data.VolumeLegs == 0f ? VolumeBaseLegs : data.VolumeLegs;
				VolumeScaleArms = data.VolumeScaleArms == 0f ? VolumeScaleArms : data.VolumeScaleArms;
				VolumeScaleLegs = data.VolumeScaleLegs == 0f ? VolumeScaleLegs : data.VolumeScaleLegs;
				VolumeBust = data.VolumeBust == 0f ? VolumeBust : data.VolumeBust;
				VolumeAbdomen = data.VolumeAbdomen == 0f ? VolumeAbdomen : data.VolumeAbdomen;
				VolumeTorso = data.VolumeTorso == 0f ? VolumeTorso : data.VolumeTorso;
				MapScaleAll = data.MapScaleAll == 0f ? MapScaleAll : data.MapScaleAll;
				MapScaleHead = data.MapScaleHead == 0f ? MapScaleHead : data.MapScaleHead;
				MapScaleWing = data.MapScaleWing == 0f ? MapScaleWing : data.MapScaleWing;
				voiceID = data.Voice == "null" ? null : (data.Voice != null ? data.Voice : Sound.VoiceID);
				footstepID = data.FootStep == "null" ? null : (data.FootStep != null ? data.FootStep : Sound.FootstepID);
				materialID = data.Material == "null" ? null : (data.Material != null ? data.Material : Sound.MaterialID);
				AssetTable.Sound sound = Sound;
				sound.VoiceID = voiceID;
				sound.FootstepID = footstepID;
				sound.MaterialID = materialID;
				Sound = sound;
				for (int i = 0; i < data.Accessories.Count; i++)
				{
					Commit(data.Accessories[i]);
				}
			}

			private void Commit(Accessory accessory)
			{
				if (!string.IsNullOrEmpty(accessory.Locator))
				{
					bool isNull = accessory.Model == "null";
					bool contains = m_AccessoryDictionary.ContainsKey(accessory.Locator);
					if (!isNull)
					{
						if (contains)
						{
							m_AccessoryDictionary[accessory.Locator] = accessory;
							return;
						}

						m_AccessoryDictionary.Add(accessory.Locator, accessory);
						return;
					}

					if (contains)
					{
						m_AccessoryDictionary.Remove(accessory.Locator);
						return;
					}
				}
			}

			private void Replace(Modes mode)
			{
				BodyModel = Replace(BodyModel, mode, null);
				HeadModel = Replace(HeadModel, mode, null);
				HairModel = Replace(HairModel, mode, null);
				RideModel = Replace(RideModel, mode, null);
				DressModel = Replace(DressModel, mode, null);
				LeftHand = Replace(LeftHand, mode, null);
				RightHand = Replace(RightHand, mode, null);
				BodyAnim = Replace(BodyAnim, mode, m_WeaponID);
				RideAnim = Replace(RideAnim, mode, m_WeaponID);
				m_InfoAnim = Replace(m_InfoAnim, mode, m_WeaponID);
				m_TalkAnim = Replace(m_TalkAnim, mode, m_WeaponID);
				m_DemoAnim = Replace(m_DemoAnim, mode, m_WeaponID);
				m_HubAnim = Replace(m_HubAnim, mode, m_WeaponID);
				for (int i = 0; i < m_BodyAnims.Count; i++)
				{
					m_BodyAnims[i] = Replace(m_BodyAnims[i], mode, m_WeaponID);
				}

				ScaleAll = ScaleAll != 0f ? ScaleAll : 1f;
				ScaleHead = ScaleHead != 0f ? ScaleHead : 1f;
				ScaleNeck = ScaleNeck != 0f ? ScaleNeck : 1f;
				ScaleTorso = ScaleTorso != 0f ? ScaleTorso : 1f;
				ScaleShoulders = ScaleShoulders != 0f ? ScaleShoulders : 1f;
				ScaleArms = ScaleArms != 0f ? ScaleArms : 1f;
				ScaleHands = ScaleHands != 0f ? ScaleHands : 1f;
				ScaleLegs = ScaleLegs != 0f ? ScaleLegs : 1f;
				ScaleFeet = ScaleFeet != 0f ? ScaleFeet : 1f;
				VolumeBaseArms = VolumeBaseArms != 0f ? VolumeBaseArms : 1f;
				VolumeBaseLegs = VolumeBaseLegs != 0f ? VolumeBaseLegs : 1f;
				VolumeBust = VolumeBust != 0f ? VolumeBust : 1f;
				VolumeAbdomen = VolumeAbdomen != 0f ? VolumeAbdomen : 1f;
				VolumeTorso = VolumeTorso != 0f ? VolumeTorso : 1f;
				VolumeScaleArms = VolumeScaleArms != 0f ? VolumeScaleArms : 1f;
				VolumeScaleLegs = VolumeScaleLegs != 0f ? VolumeScaleLegs : 1f;
				MapScaleAll = MapScaleAll != 0f ? MapScaleAll : 1f;
				MapScaleHead = MapScaleHead != 0f ? MapScaleHead : 1f;
				MapScaleWing = MapScaleWing != 0f ? MapScaleWing : 1f;
				m_Accessories.Clear();
				Dictionary<string, Accessory>.Enumerator enumerator = m_AccessoryDictionary.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Accessory accessory = enumerator.Current.Value;
					if (!string.IsNullOrEmpty(accessory.Locator))
					{
						m_Accessories.Add(accessory);
					}
				}

				enumerator.Dispose();
			}

			private string Replace(string name, Modes mode, [Optional] string rename)
			{
				if (string.IsNullOrEmpty(name))
				{
					return name;
				}

				if (mode == Modes.Onmap)
				{
					name = name.Replace('*', 'o');
				}
				else if (mode == Modes.Combat)
				{
					name = name.Replace('*', 'u');
				}

				if (!string.IsNullOrEmpty(m_ForceID))
				{
					name = name.Replace("?", m_ForceID);
				}

				char genderChar = 'F';
				if (!s_ConditionFlags.Test("女性"))
				{
					genderChar = 'M';
				}

				string result = name.Replace('$', genderChar);
				if (string.IsNullOrEmpty(rename))
				{
					return result;
				}

				return result.Replace("#", rename);
			}

			public void Clear()
			{
				Pid = null;
				Jid = null;
				BodyModel = null;
				DressModel = null;
				HeadModel = null;
				HairModel = null;
				RideModel = null;
				RideDressModel = null;
				LeftHand = null;
				RightHand = null;
				Trail = null;
				Magic = null;
				BodyAnim = null;
				RideAnim = null;
				HairColor = NullColor;
				GradColor = NullColor;
				SkinColor = NullColor;
				ToonShadowColor = NullColor;
				MaskColor100 = NullColor;
				MaskColor075 = NullColor;
				MaskColor050 = NullColor;
				MaskColor025 = NullColor;
				ScaleAll = 0f;
				ScaleHead = 0f;
				VolumeScaleArms = 0f;
				VolumeScaleLegs = 0f;
				MapScaleAll = 0f;
				MapScaleHead = 0f;
				MapScaleWing = 0f;
				VolumeAbdomen = 0f;
				VolumeTorso = 0f;
				VolumeBaseArms = 0f;
				VolumeBaseLegs = 0f;
				ScaleHands = 0f;
				ScaleLegs = 0f;
				ScaleFeet = 0f;
				VolumeBust = 0f;
				ScaleNeck = 0f;
				ScaleTorso = 0f;
				ScaleShoulders = 0f;
				ScaleArms = 0f;
				Sound = NullSound;
				m_InfoAnim = null;
				m_TalkAnim = null;
				m_DemoAnim = null;
				m_HubAnim = null;
				m_ForceID = "0";
				m_WeaponID = "No1";
				m_BodyAnims.Clear();
				m_Accessories.Clear();
				m_AccessoryDictionary.Clear();
				s_ConditionFlags.Clear();
			}

			public void Dispose()
			{
				;
			}

			public override int GetHashCode()
			{
				int hash = (int)Ut.Hash_FNV_1(BodyModel);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(DressModel);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(RideModel);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(RideDressModel);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(HeadModel);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(HairModel);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(BodyAnim);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(RideAnim);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(RightHand);
				hash = hash * 3 + (int)Ut.Hash_FNV_1(LeftHand);
				foreach (Accessory accessory in m_Accessories)
				{
					hash = hash * 3 + (int)Ut.Hash_FNV_1(accessory.Model);
				}

				return hash;
			}

			public Result TryDump()
			{
				return this;
			}

			public static Result GetFromUnit(Modes mode, Unit unit, ItemData equipped, params string[] conditions)
			{
				Result result = new Result();
				return result.Setup(mode, unit, equipped, conditions);
			}

			public static Result GetFromGod(Modes mode, GodUnit godUnit, params string[] conditions)
			{
				Result result = new Result();
				GodData godData = godUnit.ActualData;
				if (godData != null && godUnit.Parent != null)
				{
					bool engaging = godUnit.Parent.GetStatus().Test(Unit.Status.Engaging);
					godData = godUnit.ActualData;
					if (engaging)
					{
						godData = godData.MainData;
					}
				}

				return result.Setup(mode, godData, godUnit.IsDarkness, conditions);
			}

			public static Result GetFromItem(Modes mode, ItemData item)
			{
				Result result = new Result();
				return result.Setup(mode, null, null, item, System.Array.Empty<string>());
			}

			public static Result GetFromPreset(string name)
			{
				Result result = new Result();
				AssetTable data = StructData<AssetTable>.TryGet(name);
				result.Clear();
				if (data != null)
				{
					result.Commit(data);
					result.Replace(data.Mode);
				}

				return result;
			}
		}

		private static List<string> s_PresetNames = new List<string>();
		public string PresetName { get; private set; }
		public Modes Mode { get; private set; }
		public string[] Conditions { get; private set; }
		public string BodyModel { get; private set; }
		public string DressModel { get; private set; }
		public string HeadModel { get; private set; }
		public string HairModel { get; private set; }
		public string RideModel { get; private set; }
		public string RideDressModel { get; private set; }
		public string LeftHand { get; private set; }
		public string RightHand { get; private set; }
		public string Trail { get; private set; }
		public string Magic { get; private set; }
		public string BodyAnim { get; private set; }
		public string RideAnim { get; private set; }
		public string InfoAnim { get; private set; }
		public string TalkAnim { get; private set; }
		public string DemoAnim { get; private set; }
		public string HubAnim { get; private set; }
		public byte HairR { get; private set; }
		public byte HairG { get; private set; }
		public byte HairB { get; private set; }
		public byte GradR { get; private set; }
		public byte GradG { get; private set; }
		public byte GradB { get; private set; }
		public byte SkinR { get; private set; }
		public byte SkinG { get; private set; }
		public byte SkinB { get; private set; }
		public byte ToonR { get; private set; }
		public byte ToonG { get; private set; }
		public byte ToonB { get; private set; }
		public byte MaskColor100R { get; private set; }
		public byte MaskColor100G { get; private set; }
		public byte MaskColor100B { get; private set; }
		public byte MaskColor075R { get; private set; }
		public byte MaskColor075G { get; private set; }
		public byte MaskColor075B { get; private set; }
		public byte MaskColor050R { get; private set; }
		public byte MaskColor050G { get; private set; }
		public byte MaskColor050B { get; private set; }
		public byte MaskColor025R { get; private set; }
		public byte MaskColor025G { get; private set; }
		public byte MaskColor025B { get; private set; }

		public Color HairColor;
		public Color GradColor;
		public Color SkinColor;
		public Color ToonShadowColor;
		public Color MaskColor100;
		public Color MaskColor075;
		public Color MaskColor050;
		public Color MaskColor025;
		public Accessory Acc1 { get; private set; } = new Accessory();
		public Accessory Acc2 { get; private set; } = new Accessory();
		public Accessory Acc3 { get; private set; } = new Accessory();
		public Accessory Acc4 { get; private set; } = new Accessory();
		public Accessory Acc5 { get; private set; } = new Accessory();
		public Accessory Acc6 { get; private set; } = new Accessory();
		public Accessory Acc7 { get; private set; } = new Accessory();
		public Accessory Acc8 { get; private set; } = new Accessory();
		public AccessoryList Accessories { get; private set; }
		public float ScaleAll { get; private set; }
		public float ScaleHead { get; private set; }
		public float ScaleNeck { get; private set; }
		public float ScaleTorso { get; private set; }
		public float ScaleShoulders { get; private set; }
		public float ScaleArms { get; private set; }
		public float ScaleHands { get; private set; }
		public float ScaleLegs { get; private set; }
		public float ScaleFeet { get; private set; }
		public float VolumeArms { get; private set; }
		public float VolumeLegs { get; private set; }
		public float VolumeBust { get; private set; }
		public float VolumeAbdomen { get; private set; }
		public float VolumeTorso { get; private set; }
		public float VolumeScaleArms { get; private set; }
		public float VolumeScaleLegs { get; private set; }
		public float MapScaleAll { get; private set; }
		public float MapScaleHead { get; private set; }
		public float MapScaleWing { get; private set; }
		public string Voice { get; private set; }
		public string FootStep { get; private set; }
		public string Material { get; private set; }
		public string Comment { get; private set; }

		private ConditionIndexes m_ConditionIndexes = new ConditionIndexes();
		private const int BitCount = 2048;
		private static List<AssetTable>[] s_SearchLists = new List<AssetTable>[4];
		private static Dictionary<string, int> s_ConditionIndexes = new Dictionary<string, int>();
		private static ConditionFlags s_ConditionFlags = new ConditionFlags();
		public static readonly Sound NullSound = default(Sound);
		public static readonly Color NullColor = new Color(0f, 0f, 0f, 0f);
		public static Result Shared = new Result();
		public static string[] PresetNames
		{
			get
			{
				return s_PresetNames.ToArray();
			}
		}

#if UNITY_EDITOR
		private static GodData GodAtEngageStart(GodData god) =>
			god.ChangeData?.Length == 2 ? god.MainData ?? god : god;

		// The collapsed viewer summary needs the same automatic key as the picker,
		// without comparing every AssetTable rule or touching the live lookup.
		public static string ViewerGenderKey(PersonData person, UnitEdit edit, GodData god, string[] extras)
		{
			var flags = new ConditionFlags();
			flags.Clear();
			if (god != null)
				flags.AddGender(extras != null && Array.IndexOf(extras, "エンゲージ開始") >= 0 ? GodAtEngageStart(god) : god);
			else if (person != null)
			{
				flags.AddViewerEdit(person, edit);
				flags.AddGender(person);
			}
			return flags.Test("女性") ? "女性" : flags.Test("男性") ? "男性" : null;
		}

		/// <summary>Count rules affected by each additional key, without touching the live query.</summary>
		public static Dictionary<string, int> InspectConditions(Modes mode, PersonData person, JobData job,
			ItemData equipped, string[] extras, out string[] automatic, UnitEdit viewerEdit = null)
		{
			var flags = new ConditionFlags();
			flags.Clear();
			flags.AddViewerEdit(person, viewerEdit);
			flags.Add(person, job, person == null ? Force.Type.Empty : person.AssetForce);
			flags.Add(equipped);
			automatic = flags.Snapshot();
			flags.Add(extras);
			return CountConditionChanges(mode, flags);
		}

		/// <summary>Inspect the Emblem's own flags, including the variant supplied by the viewer.</summary>
		public static Dictionary<string, int> InspectGodConditions(Modes mode, GodData god, string[] extras,
			out string[] automatic, bool isDarkness = false, string variant = null)
		{
			if (god == null)
			{
				automatic = Array.Empty<string>();
				return new Dictionary<string, int>();
			}

			const string start = "エンゲージ開始";
			var flags = new ConditionFlags();
			flags.Clear();
			flags.Add(variant);
			bool starting = extras != null && Array.IndexOf(extras, start) >= 0;
			flags.Add(States.None, starting ? GodAtEngageStart(god) : god, isDarkness);
			automatic = flags.Snapshot();

			// Result.Setup applies extra keys before deriving the Emblem's flags.
			flags.Clear();
			flags.Add(extras);
			flags.Add(variant);
			flags.Add(States.None, god, isDarkness);
			var changes = CountConditionChanges(mode, flags);

			// For a paired Emblem, Engage start can switch the entire identity.
			if (!flags.Test(start) && GodAtEngageStart(god) != god)
			{
				var paired = new ConditionFlags();
				paired.Clear();
				paired.Add(extras);
				paired.Add(variant);
				paired.Add(start);
				paired.Add(States.None, god, isDarkness);
				int count = 0;
				foreach (var row in s_SearchLists[(int)mode])
					if (row.m_ConditionIndexes.Test(flags) != row.m_ConditionIndexes.Test(paired)) count++;
				changes[start] = count;
			}
			return changes;
		}

		private static Dictionary<string, int> CountConditionChanges(Modes mode, ConditionFlags flags)
		{
			var changes = new Dictionary<string, int>();
			var keys = new HashSet<string>();
			foreach (var row in s_SearchLists[(int)mode])
			{
				if (row.Conditions == null) continue;
				keys.Clear();
				foreach (var group in row.Conditions)
				{
					foreach (string part in group.Split('|'))
					{
						string key = part.Trim();
						if (key.StartsWith("!")) key = key.Substring(1);
						if (key.Length != 0) keys.Add(key);
					}
				}

				bool matches = row.m_ConditionIndexes.Test(flags);
				foreach (string key in keys)
				{
					changes.TryGetValue(key, out int count);
					if (!flags.Test(key) && flags.TestWithExtra(row.m_ConditionIndexes, key) != matches)
						count++;
					changes[key] = count;
				}
			}
			return changes;
		}
#endif

		public static void Load()
		{
			StructData<AssetTable>.Load("AssetTable", "アセット", null);
		}

		public AssetTable()
		{
			Accessories = new AccessoryList();
		}

		public override void OnBuild()
		{
			if (PresetName != null)
			{
				s_PresetNames.Add(PresetName);
			}

			Accessories.Clear();
			Accessories.TryAdd(Acc1);
			Accessories.TryAdd(Acc2);
			Accessories.TryAdd(Acc3);
			Accessories.TryAdd(Acc4);
			Accessories.TryAdd(Acc5);
			Accessories.TryAdd(Acc6);
			Accessories.TryAdd(Acc7);
			Accessories.TryAdd(Acc8);
			HairColor = new UnityEngine.Color(HairR / 255f, HairG / 255f, HairB / 255f, 1f);
			GradColor = new UnityEngine.Color(GradR / 255f, GradG / 255f, GradB / 255f, 1f);
			SkinColor = new UnityEngine.Color(SkinR / 255f, SkinG / 255f, SkinB / 255f, 1f);
			ToonShadowColor = new UnityEngine.Color(ToonR / 255f, ToonG / 255f, ToonB / 255f, 1f);
			MaskColor100 = new UnityEngine.Color(MaskColor100R / 255f, MaskColor100G / 255f, MaskColor100B / 255f, 1f);
			MaskColor075 = new UnityEngine.Color(MaskColor075R / 255f, MaskColor075G / 255f, MaskColor075B / 255f, 1f);
			MaskColor050 = new UnityEngine.Color(MaskColor050R / 255f, MaskColor050G / 255f, MaskColor050B / 255f, 1f);
			MaskColor025 = new UnityEngine.Color(MaskColor025R / 255f, MaskColor025G / 255f, MaskColor025B / 255f, 1f);
			if (!string.IsNullOrEmpty(BodyAnim))
			{
				if (BodyAnim.StartsWith("AOC"))
				{
					int startIndex = BodyAnim.IndexOf('-');
					if (startIndex < 3)
					{
						return;
					}

					if (BodyAnim[startIndex - 2] == 'A')
					{
						return;
					}

					RideAnim = BodyAnim.Substring(0, startIndex - 1) + "R" + BodyAnim.Substring(startIndex);
				}
				else
				{
					if (!BodyAnim.StartsWith("UAS"))
					{
						return;
					}

					if (BodyAnim[BodyAnim.Length - 2] == 'A')
					{
						return;
					}

					RideAnim = BodyAnim.Substring(0, BodyAnim.Length - 1) + "R";
				}
			}
		}

		public override void OnRelease()
		{
			if (PresetName != null)
			{
				s_PresetNames.Remove(PresetName);
			}
		}

		public override void OnCompletedEnd()
		{
			s_SearchLists[0] = new List<AssetTable>();
			s_SearchLists[1] = new List<AssetTable>();
			s_SearchLists[2] = new List<AssetTable>();
			s_SearchLists[3] = new List<AssetTable>();
			s_ConditionIndexes.Clear();
			int index = 0;
			int globalIndex = 0;
			foreach (AssetTable item in StructData<AssetTable>.GetList())
			{
				if (!string.IsNullOrEmpty(item.PresetName))
				{
					continue;
				}

				if (item.Conditions != null && item.Conditions.Length != 0)
				{
					item.m_ConditionIndexes.Clear();
					for (int i = 0; i < item.Conditions.Length; i++)
					{
						string condition = item.Conditions[i].Trim();
						if (!string.IsNullOrEmpty(condition))
						{
							List<int> indexes = new List<int>();
							string[] parts = condition.Split(new char[] { '|' });
							for (int j = 0; j < parts.Length; j++)
							{
								string part = parts[j].Trim();
								if (!string.IsNullOrEmpty(part))
								{
									bool negate = part.StartsWith("!");
									if (negate)
									{
										part = part.Substring(1);
									}

									if (!s_ConditionIndexes.TryGetValue(part, out index))
									{
										globalIndex++;
										index = globalIndex;
										s_ConditionIndexes.Add(part, index);
									}

									if (negate)
									{
										index += 0x800;
									}

									indexes.Add(index);
								}
							}

							if (indexes.Count > 0)
							{
								item.m_ConditionIndexes.Add(indexes);
							}
						}
					}

					item.m_ConditionIndexes.Commit();
				}

				switch ((int)item.Mode)
				{
					case 0:
						s_SearchLists[0].Add(item);
						s_SearchLists[2].Add(item);
						s_SearchLists[1].Add(item);
						s_SearchLists[3].Add(item);
						break;
					case 1:
						s_SearchLists[0].Add(item);
						s_SearchLists[1].Add(item);
						break;
					case 2:
						s_SearchLists[0].Add(item);
						s_SearchLists[2].Add(item);
						break;
					case 3:
						s_SearchLists[0].Add(item);
						s_SearchLists[3].Add(item);
						break;
				}
			}
		}

		public static bool HasColor(Color color)
		{
			return color.r + color.g + color.b != 0f;
		}

		static AssetTable()
		{
			s_PresetNames = new List<string>();
			s_SearchLists = new List<AssetTable>[4];
			s_ConditionIndexes = new Dictionary<string, int>();
			s_ConditionFlags = new ConditionFlags();
			NullSound = default(Sound);
			NullColor = new Color(0f, 0f, 0f, 0f);
			Shared = new Result();
		}
	}
}
