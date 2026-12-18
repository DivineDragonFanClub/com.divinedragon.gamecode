using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using TMPro;

namespace App
{
	public class Language
	{
		public enum Langs
		{
			JP_Japanese,
			US_English,
			US_French,
			US_Spanish,
			EU_English,
			EU_French,
			EU_Spanish,
			EU_German,
			EU_Italian,
			CN_Traditional,
			CN_Simplified,
			KR_Korean,
			Max
		}

		public enum Voices
		{
			Japanese,
			English,
			Max
		}

		private static Langs s_Lang;
		private static Voices s_Voice;
		private static event Action s_LangChanged;
		private static CultureInfo s_CultureInfo;
		public static event Action LangChanged
		{
			add
			{
				s_LangChanged += value;
			}

			remove
			{
				s_LangChanged -= value;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Langs GetLang()
		{
			return s_Lang;
		}

		public static void SetLang(Langs lang)
		{
			s_Lang = lang;
			s_CultureInfo = GetCultureInfo(lang);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static Voices GetVoice()
		{
			return s_Voice;
		}

		private static CultureInfo GetCultureInfo(Langs lang)
		{
			string name = "ja-JP";
			switch (s_Lang)
			{
				case Langs.US_English:
					name = "en-US";
					break;
				case Langs.US_French:
					name = "fr-CA";
					break;
				case Langs.US_Spanish:
				case Langs.EU_French:
				case Langs.EU_Spanish:
					name = "fr-FR";
					break;
				case Langs.EU_English:
					name = "en-GB";
					break;
				case Langs.EU_German:
					name = "de-DE";
					break;
				case Langs.EU_Italian:
					name = "it-IT";
					break;
				case Langs.CN_Traditional:
					name = "zh-TW";
					break;
				case Langs.CN_Simplified:
					name = "zh-CN";
					break;
				case Langs.KR_Korean:
					name = "ko-KR";
					break;
			}

			return new CultureInfo(name);
		}

		public Language()
		{
		}
	}
}
