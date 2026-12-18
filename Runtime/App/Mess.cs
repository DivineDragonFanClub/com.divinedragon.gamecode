using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using TMPro;

namespace App
{
	public class Mess
	{
		public enum TagGroup
		{
			System,
			Arg,
			TalkType,
			Window,
			Wait,
			Expression,
			Name,
			Fade,
			Icon,
			Text,
			Localize,
			Picture
		}

		public enum TagID_Arg
		{
			Arg0 = 0,
			Arg1 = 1,
			Arg2 = 2,
			Arg3 = 3,
			Arg4 = 4,
			Arg5 = 5,
			Arg6 = 6,
			Arg7 = 7,
			ArgB = 8,
			ArgBs = 9,
			ArgB_UNCAP = 10,
			ArgBs_UNCAP = 11,
			ArgMax = 8
		}

		public enum TagID_Name
		{
			Replace,
			Publish,
			Private,
			User,
			Partner,
			Mascot
		}

		public enum TagID_Text
		{
			Space
		}

		public enum TagID_Localize
		{
			MFTag,
			UNCAP,
			CNthird,
			TWthird,
			KRppn01,
			KRppn02
		}

		public struct ArgScope : IDisposable
		{
			private string[] current;
			public ArgScope(int dummy)
			{
				current = s_argArray;
				s_argArray = s_argStack.Pop();
			}

			public void Dispose()
			{
				if (current != null)
				{
					s_argStack.Push(s_argArray);
					s_argArray = current;
					current = null;
				}
			}
		}

		public enum IconCategory
		{
			Item,
			Skill,
			System,
			GodSymbolEngrave
		}

		public const int CharSize = 2;
		public const char ShiftIn = '\u000e';
		public const char ShiftOut = '\u000f';
		public const string NotFoundText = "";
		public static string FileName_HubCommon = "HubCommon";
		public static string FileNameHeader_Reliance = "R_";
		public static string FileNameHeader_GodReliance = "GR_";
		public static string FileNameHeader_MainScenario = "M0";
		public static string FileNameHeader_SideScenario = "S0";
		public static string FileNameHeader_GodScenario = "G0";
		public static string FileNameHeader_EvilScenario = "E0";
		public static string LabelHeader_Reliance = "MID_RELIANCE_";
		public static string LabelHeader_GodReliance = "MID_GR_";
		public static string LabelHeader_Die = "MID_DIE_";
		public static string LabelHeader_Hub = "MID_HUB_";
		public static string ReplaceStr_DefaultHeroName = "";
		public static string ReplaceStr_DefaultMorphName = "";
		public static string ReplaceStr_DefaultMascotName = "";
		public static string ReplaceStr_CNThirdTagMale = "";
		public static string ReplaceStr_CNThirdTagFemale = "";
		public static string ReplaceStr_TWThirdTagMale = "";
		public static string ReplaceStr_TWThirdTagFemale = "";
		public static string ReplaceStr_Bracelet = "";
		public static string ReplaceStr_Bracelets = "";
		public static string ReplaceStr_Bracelet_UNCAP = "";
		public static string ReplaceStr_Bracelets_UNCAP = "";
		private static Dictionary<string, MsgFile> s_messFileDictionary = new Dictionary<string, MsgFile>();
		private static Dictionary<string, MsgFile> s_soundCmdFileDictionary = new Dictionary<string, MsgFile>();
		private static Dictionary<string, MsgFile> s_eventCmdFileDictionary = new Dictionary<string, MsgFile>();
		private static Dictionary<string, IntPtr> s_messDataDictionary = new Dictionary<string, IntPtr>();
		private static Dictionary<string, IntPtr> s_soundCmdDataDictionary = new Dictionary<string, IntPtr>();
		private static Dictionary<string, IntPtr> s_eventCmdDataDictionary = new Dictionary<string, IntPtr>();
		private static Dictionary<string, string> s_pathDictionary = new Dictionary<string, string>();
		private static Stack<Dictionary<string, int>> s_checkStack = new Stack<Dictionary<string, int>>();
		private static string s_mess = null;
		private static bool s_isBody = false;
		private static bool s_isStrToLower = false;
		private static bool s_isNesting = false;
		private const int ArgMax = 8;
		private const int ArgStack = 8;
		private static string[] s_argArray = new string[8];
		private static Stack<string[]> s_argStack = new Stack<string[]>(8);
		private static string s_partnerPid = null;
		private static Dictionary<string, ResourceHandle> s_spriteAssetHandleDictionary = new Dictionary<string, ResourceHandle>();
		public static ArgScope NewArgScope
		{
			get
			{
				return new ArgScope(0);
			}
		}

		private static bool IsSpriteExistInSpriteAsset(string spriteAssetName, string spriteName)
		{
			if (!string.IsNullOrEmpty(spriteAssetName) && !string.IsNullOrEmpty(spriteName) && s_spriteAssetHandleDictionary.TryGetValue(spriteAssetName, out ResourceHandle handle))
			{
				TMP_SpriteAsset asset = handle.GetAsset<TMP_SpriteAsset>();
				if (asset != null)
				{
					asset.UpdateLookupTables();
					asset.SortGlyphTable();
					if (asset.GetSpriteIndexFromName(spriteName) > -1)
					{
						return true;
					}
				}
			}

			return false;
		}

		private static string GetItemSpriteAssetsName(ItemData item)
		{
			if (item == null)
			{
				return null;
			}

			if (IsSpriteExistInSpriteAsset("Item", item.Icon))
			{
				return "Item";
			}

			if (IsSpriteExistInSpriteAsset("Item_P0", item.Icon))
			{
				return "Item_P0";
			}

			if (IsSpriteExistInSpriteAsset("Item_P1", item.Icon))
			{
				return "Item_P1";
			}

			if (IsSpriteExistInSpriteAsset("Item_P2", item.Icon))
			{
				return "Item_P2";
			}

			if (IsSpriteExistInSpriteAsset("Item_P3", item.Icon))
			{
				return "Item_P3";
			}

			return null;
		}

		private static string GetSkillSpriteAssetsName(SkillData skill)
		{
			if (skill == null)
			{
				return null;
			}

			if (IsSpriteExistInSpriteAsset("Skill", skill.IconLabel))
			{
				return "Skill";
			}

			if (IsSpriteExistInSpriteAsset("Skill_P0", skill.IconLabel))
			{
				return "Skill_P0";
			}

			if (IsSpriteExistInSpriteAsset("Skill_P1", skill.IconLabel))
			{
				return "Skill_P1";
			}

			if (IsSpriteExistInSpriteAsset("Skill_P2", skill.IconLabel))
			{
				return "Skill_P2";
			}

			if (IsSpriteExistInSpriteAsset("Skill_P3", skill.IconLabel))
			{
				return "Skill_P3";
			}

			return null;
		}

		private static string GetSystemSpriteAssetsName(string iconName)
		{
			if (IsSpriteExistInSpriteAsset("System", iconName))
			{
				return "System";
			}

			if (IsSpriteExistInSpriteAsset("System_P2", iconName))
			{
				return "System_P2";
			}

			return null;
		}

		private static string GetGodSymbolEngraveSpriteAssetsName(string iconName)
		{
			if (IsSpriteExistInSpriteAsset("GodSymbolEngrave", iconName))
			{
				return "GodSymbolEngrave";
			}

			if (IsSpriteExistInSpriteAsset("GodSymbolEngrave_P0", iconName))
			{
				return "GodSymbolEngrave_P0";
			}

			if (IsSpriteExistInSpriteAsset("GodSymbolEngrave_P1", iconName))
			{
				return "GodSymbolEngrave_P1";
			}

			if (IsSpriteExistInSpriteAsset("GodSymbolEngrave_P2", iconName))
			{
				return "GodSymbolEngrave_P2";
			}

			return null;
		}

		public static bool Load(string fileName)
		{
			return LoadImpl(fileName, true);
		}

		private static bool LoadImpl(string fileName, bool isWarning)
		{
			bool messLoaded = LoadImpl(CreateMessFilePath(fileName), ref s_messFileDictionary, ref s_messDataDictionary, isWarning);
			bool soundLoaded = LoadImpl(string.Concat("Message/So/Sound/", fileName, ".bytes"), ref s_soundCmdFileDictionary, ref s_soundCmdDataDictionary, isWarning);
			bool eventLoaded = LoadImpl(string.Concat("Message/Pu/Puppet/", fileName, ".bytes"), ref s_eventCmdFileDictionary, ref s_eventCmdDataDictionary, isWarning);
			return messLoaded && soundLoaded && eventLoaded;
		}

		private static bool LoadImpl(string filePath, ref Dictionary<string, MsgFile> fileDictionary, ref Dictionary<string, IntPtr> dataDictionary, bool isWarning)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				return false;
			}

			if (fileDictionary != null && dataDictionary != null)
			{
				string fileName = Path.GetFileNameWithoutExtension(filePath);
				if (!fileDictionary.TryGetValue(fileName, out MsgFile msgFile))
				{
					msgFile = new MsgFile();
				}

				if (msgFile.GetReference() != 0)
				{
					msgFile.IncReference();
					return true;
				}

				using (TextAssetBundle bundle = new TextAssetBundle(filePath))
				{
					msgFile.Load(bundle.Bytes);
				}

				if (msgFile.IsFileLoaded)
				{
					fileDictionary.Add(fileName, msgFile);
					int textNum = msgFile.GetTextNum();
					for (int i = 0; i < textNum; i++)
					{
						string label = msgFile.GetLabel(i);
						IntPtr text = msgFile.GetText(i);
						if (!dataDictionary.ContainsKey(label))
						{
							dataDictionary.Add(label, text);
							if (!s_pathDictionary.ContainsKey(label))
							{
								s_pathDictionary.Add(label, fileName);
							}
						}
					}

					msgFile.SetReference(1);
					return true;
				}
			}

			return false;
		}

		public static bool Free(string fileName)
		{
			bool messFreed = FreeImpl(fileName, ref s_messFileDictionary, ref s_messDataDictionary, true);
			bool soundFreed = FreeImpl(fileName, ref s_soundCmdFileDictionary, ref s_soundCmdDataDictionary, true);
			bool eventFreed = FreeImpl(fileName, ref s_eventCmdFileDictionary, ref s_eventCmdDataDictionary, true);
			return messFreed && soundFreed && eventFreed;
		}

		private static bool FreeImpl(string fileName, ref Dictionary<string, MsgFile> fileDictionary, ref Dictionary<string, IntPtr> dataDictionary, bool isWarning)
		{
			if (fileDictionary == null)
			{
				return false;
			}

			if (dataDictionary == null || !fileDictionary.TryGetValue(fileName, out MsgFile msgFile))
			{
				return false;
			}

			msgFile.DecReference();
			if (msgFile.GetReference() < 1)
			{
				int textNum = msgFile.GetTextNum();
				for (int i = 0; i < textNum; i++)
				{
					string label = msgFile.GetLabel(i);
					dataDictionary.Remove(label);
					if (s_pathDictionary.ContainsKey(label))
					{
						s_pathDictionary.Remove(label);
					}
				}

				fileDictionary.Remove(fileName);
				msgFile.Dispose();
			}

			return true;
		}

		public static bool IsHeroFemale()
		{
			Unit hero = UnitPool.GetFromPerson("PID_リュール", true);
			if (hero == null)
			{
				return false;
			}

			while (hero.CheckStatus(Unit.Status.Vision))
			{
				Unit owner = hero.GetVisionOwner();
				if (owner == null)
				{
					break;
				}

				hero = owner;
			}

			return Unit.GetGender(hero.Edit, hero.Person) == Gender.Female;
		}

		public static string GetLanguageDirectoryName()
		{
			switch (Language.GetLang())
			{
				case Language.Langs.US_English:
					return "US/USen";
				case Language.Langs.US_French:
					return "US/USfr";
				case Language.Langs.US_Spanish:
					return "US/USes";
				case Language.Langs.EU_English:
					return "EU/EUen";
				case Language.Langs.EU_French:
					return "EU/EUfr";
				case Language.Langs.EU_Spanish:
					return "EU/EUes";
				case Language.Langs.EU_German:
					return "EU/EUde";
				case Language.Langs.EU_Italian:
					return "EU/EUit";
				case Language.Langs.CN_Traditional:
					return "TW/TWzh";
				case Language.Langs.CN_Simplified:
					return "CN/CNzh";
				case Language.Langs.KR_Korean:
					return "KR/KRko";
				default:
					return "JP/JPja";
			}
		}

		public static string CreateMessFilePath(string fileName)
		{
			return "Message/" + GetLanguageDirectoryName() + "/" + fileName + ".bytes";
		}

		public static string Get(string label)
		{
			return GetImpl(label, true);
		}

		public static string Get(string label, string arg0)
		{
			SetArgument(0, arg0);
			string text = GetImpl(label, true);
			s_argArray[0] = null;
			return text;
		}

		private static string GetImpl(string label, bool isReplace)
		{
			if (!string.IsNullOrEmpty(label) && s_messDataDictionary.TryGetValue(label, out IntPtr pMessData))
			{
				return GetString(label, pMessData, false);
			}

			return "";
		}

		public static bool IsExist(string label)
		{
			return s_messDataDictionary.ContainsKey(label);
		}

		public static bool IsNesting()
		{
			return s_isNesting;
		}

		private static string GetString(string label, IntPtr pMessData, bool isReplace)
		{
			s_mess = string.Empty;
			int offset = 0;
			s_isBody = false;
			s_isNesting = true;
			while (true)
			{
				char c = ReadChar(pMessData, offset);
				if (c >= '\u000b' && (c == ShiftOut || c == ShiftIn))
				{
					ushort tagGroupId;
					ushort tagId;
					byte[] param;
					if (c == ShiftOut)
					{
						tagGroupId = (ushort)Marshal.ReadInt16(pMessData, offset + 2);
						tagId = (ushort)Marshal.ReadInt16(pMessData, offset + 4);
						offset += 6;
						param = null;
					}
					else
					{
						tagGroupId = (ushort)Marshal.ReadInt16(pMessData, offset + 2);
						tagId = (ushort)Marshal.ReadInt16(pMessData, offset + 4);
						ushort paramSize = (ushort)Marshal.ReadInt16(pMessData, offset + 6);
						offset += 8;
						if (paramSize == 0)
						{
							param = null;
						}
						else
						{
							param = new byte[paramSize];
							for (int i = 0; i < paramSize; i++)
							{
								param[i] = Marshal.ReadByte(pMessData, offset + i);
							}

							offset += paramSize;
						}
					}

					AddTagString(tagGroupId, tagId, param);
					continue;
				}

				if (c == '\n')
				{
					if (s_isBody)
					{
						s_mess = string.Concat(s_mess, c.ToString());
					}

					offset += 2;
					continue;
				}

				if (c == '\0')
				{
					s_isNesting = false;
					return s_mess;
				}

				if (!s_isBody)
				{
					s_isBody = true;
				}

				if (s_isStrToLower && c != '\n' && c != ' ' && c != '\u3000')
				{
					c = char.ToLower(c);
					s_isStrToLower = false;
				}

				s_mess = string.Concat(s_mess, c.ToString());
				offset += 2;
			}
		}

		private static char ReadChar(IntPtr p, int offset)
		{
			byte low = Marshal.ReadByte(p, offset);
			byte high = Marshal.ReadByte(p, offset + 1);
			return Convert.ToChar((uint)((high << 8) | low));
		}

		private static void AddTagString(ushort tagGroupId, ushort tagId, byte[] param)
		{
			switch ((TagGroup)tagGroupId)
			{
				case TagGroup.Arg:
					ReplaceArgString((TagID_Arg)tagId);
					break;
				case TagGroup.Name:
					if (tagId == (ushort)TagID_Name.Mascot)
					{
						s_mess = string.Concat(s_mess, SingletonClass<GameUserData>.Instance.MascotName);
					}
					else if (tagId == (ushort)TagID_Name.User)
					{
						Unit hero = UnitPool.GetHero(true);
						string heroName;
						if (hero == null)
						{
							heroName = ReplaceStr_DefaultHeroName;
						}
						else
						{
							heroName = hero.GetName();
						}

						s_mess = string.Concat(s_mess, heroName);
					}

					break;
				case TagGroup.Icon:
					if (param != null)
					{
						ushort length = BitConverter.ToUInt16(param, 0);
						string kindName = Encoding.Unicode.GetString(param, 2, length);
						s_mess = string.Concat(s_mess, CreateSpriteTag((IconCategory)tagId, kindName));
					}

					break;
				case TagGroup.Text:
					if (tagId == (ushort)TagID_Text.Space && param != null)
					{
						uint pixel = BitConverter.ToUInt32(param, 0);
						s_mess = string.Concat(s_mess, string.Format("<space={0}>", pixel));
					}

					break;
				case TagGroup.Localize:
					AddTagString_Localize(tagId, param);
					break;
			}
		}

		private static void ReplaceArgString(TagID_Arg tagId)
		{
			int index;
			switch (tagId)
			{
				case TagID_Arg.ArgB:
					if (!GodPool.HasArmlet())
					{
						return;
					}

					s_mess = string.Concat(s_mess, ReplaceStr_Bracelet);
					return;
				case TagID_Arg.ArgBs:
					if (!GodPool.HasArmlet())
					{
						return;
					}

					s_mess = string.Concat(s_mess, ReplaceStr_Bracelets);
					return;
				case TagID_Arg.ArgB_UNCAP:
					if (!GodPool.HasArmlet())
					{
						return;
					}

					s_mess = string.Concat(s_mess, ReplaceStr_Bracelet_UNCAP);
					return;
				case TagID_Arg.ArgBs_UNCAP:
					if (!GodPool.HasArmlet())
					{
						return;
					}

					s_mess = string.Concat(s_mess, ReplaceStr_Bracelets_UNCAP);
					return;
				case TagID_Arg.Arg1:
					index = 1;
					break;
				case TagID_Arg.Arg2:
					index = 2;
					break;
				case TagID_Arg.Arg3:
					index = 3;
					break;
				case TagID_Arg.Arg4:
					index = 4;
					break;
				case TagID_Arg.Arg5:
					index = 5;
					break;
				case TagID_Arg.Arg6:
					index = 6;
					break;
				case TagID_Arg.Arg7:
					index = 7;
					break;
				default:
					index = 0;
					break;
			}

			s_mess = string.Concat(s_mess, s_argArray[index]);
		}

		private static void AddTagString_Localize(ushort tagId, byte[] param)
		{
			switch ((TagID_Localize)tagId)
			{
				case TagID_Localize.MFTag:
				{
					ushort maleLength = BitConverter.ToUInt16(param, 0);
					string male = Encoding.Unicode.GetString(param, 2, maleLength);
					ushort femaleLength = BitConverter.ToUInt16(param, maleLength + 2);
					string female = Encoding.Unicode.GetString(param, maleLength + 4, femaleLength);
					s_mess = string.Concat(s_mess, IsHeroFemale() ? female : male);
					break;
				}

				case TagID_Localize.UNCAP:
					s_isStrToLower = true;
					break;
				case TagID_Localize.CNthird:
					s_mess = string.Concat(s_mess, IsHeroFemale() ? ReplaceStr_CNThirdTagFemale : ReplaceStr_CNThirdTagMale);
					break;
				case TagID_Localize.TWthird:
					s_mess = string.Concat(s_mess, IsHeroFemale() ? ReplaceStr_TWThirdTagFemale : ReplaceStr_TWThirdTagMale);
					break;
				case TagID_Localize.KRppn01:
				case TagID_Localize.KRppn02:
				{
					ushort firstLength = BitConverter.ToUInt16(param, 0);
					string first = Encoding.Unicode.GetString(param, 2, firstLength);
					ushort secondLength = BitConverter.ToUInt16(param, firstLength + 2);
					string second = Encoding.Unicode.GetString(param, firstLength + 4, secondLength);
					char last = ' ';
					int startIndex = s_mess.Length - 1;
					while (startIndex >= 0)
					{
						int index = startIndex;
						if (s_mess[index] == '>')
						{
							bool found = false;
							do
							{
								int spriteIndex = s_mess.IndexOf("<sprite", startIndex);
								startIndex--;
								if (spriteIndex >= 0)
								{
									found = true;
									break;
								}
							}
							while (startIndex >= 0);
							if (found)
							{
								continue;
							}
						}

						last = s_mess[index];
						if (last != '\n' && last != '\u3000' && last != ' ')
						{
							break;
						}

						startIndex = index - 1;
					}

					bool isPatchim = tagId == (ushort)TagID_Localize.KRppn02 ? IsPatchim2(last) : IsPatchim1(last);
					s_mess = string.Concat(s_mess, isPatchim ? first : second);
					break;
				}
			}
		}

		public static bool IsPatchim1(char c)
		{
			int code = Convert.ToInt32(c);
			uint hangul = (uint)(code - 0xAC00);
			if (hangul < 11172u)
			{
				return hangul % 28 != 0;
			}

			if (code >= '0' && code <= '9')
			{
				switch (code)
				{
					case '2':
					case '4':
					case '5':
					case '9':
						return false;
				}

				return true;
			}

			return false;
		}

		public static bool IsPatchim2(char c)
		{
			int code = Convert.ToInt32(c);
			uint hangul = (uint)(code - 0xAC00);
			if (hangul < 11172u)
			{
				uint jong = hangul % 28;
				return jong != 0 && jong != 8;
			}

			if (code >= '0' && code <= '9')
			{
				switch (code)
				{
					case '1':
					case '2':
					case '4':
					case '5':
					case '7':
					case '8':
					case '9':
						return false;
				}

				return true;
			}

			return false;
		}

		public static void SetArgument(int index, int value)
		{
			SetArgument(index, value.ToString());
		}

		public static void SetArgument(int index, string value)
		{
			if (index < 0 || index >= ArgMax)
			{
				index = 0;
			}

			s_argArray[index] = value;
		}

		public static string CreateSpriteTag(IconCategory iconCategory, string kindName)
		{
			if (string.IsNullOrEmpty(kindName))
			{
				return "";
			}

			string spriteAssetName;
			switch (iconCategory)
			{
				case IconCategory.Item:
					return CreateItemSpriteTag(StructData<ItemData>.Get(kindName), true);
				case IconCategory.Skill:
				{
					SkillData skill = StructData<SkillData>.Get(kindName);
					if (skill == null)
					{
						return "";
					}

					return CreateSpriteTag(GetSkillSpriteAssetsName(skill), skill.IconLabel);
				}

				case IconCategory.System:
					spriteAssetName = GetSystemSpriteAssetsName(kindName);
					break;
				case IconCategory.GodSymbolEngrave:
					spriteAssetName = GetGodSymbolEngraveSpriteAssetsName(kindName);
					break;
				default:
					return "";
			}

			return CreateSpriteTag(spriteAssetName, kindName);
		}

		private static string CreateSpriteTag(string spriteAssetName, string iconName)
		{
			if (!IsSpriteExistInSpriteAsset(spriteAssetName, iconName))
			{
				return "";
			}

			return "<sprite=\"" + spriteAssetName + "\" name=\"" + iconName + "\">";
		}

		public static string CreateItemSpriteTag(ItemData item, bool forSystem = true)
		{
			if (item == null)
			{
				return "";
			}

			bool useItemAsset;
			if (forSystem)
			{
				useItemAsset = !GameIcon.TryGetSystem(item.Icon);
			}
			else
			{
				useItemAsset = GameIcon.TryGetItem(item.Icon);
			}

			if (useItemAsset)
			{
				string spriteAssetName = GetItemSpriteAssetsName(item);
				if (spriteAssetName == null)
				{
					return "";
				}

				return CreateSpriteTag(spriteAssetName, item.Icon);
			}

			return CreateSpriteTag("System", item.Icon);
		}

		public static string CreateGodSymbleEngraveSpriteTag(string iconName)
		{
			return CreateSpriteTag(GetGodSymbolEngraveSpriteAssetsName(iconName), iconName);
		}

		public Mess()
		{
		}
	}
}
