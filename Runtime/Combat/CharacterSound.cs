using System;
using App;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterSound : MonoBehaviour
	{
		private Character _cp;
		private GameSound.ResultLoad m_LoadObj;
		private string m_VoiceID;
		private bool m_bLoaded;
		private bool m_bWinVoicePlayed;
		public int VoiceCancelTimes { get; set; }
		public float WalkingSpeed { get; set; }
		public bool IsMute { get; set; }

		[Tooltip("ボイスをロードするかどうか？")]
		public bool m_IsVoiceLoad;
		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		private bool IsVoiceReady
		{
			get
			{
				if (!m_IsVoiceLoad)
				{
					return false;
				}

				if (!m_bLoaded)
				{
					m_bLoaded = m_LoadObj != null && !m_LoadObj.IsLoading() && m_LoadObj.IsLoadSuccess();
				}

				return CombatWorld.Instance == null || m_bLoaded;
			}
		}

		private void Start()
		{
			CP.CallOnSetupDone(delegate
			{
				MyStart();
			});
		}

		private void MyStart()
		{
			if (!IsMute)
			{
				LoadVoice();
				Character cp = CP;
				if (cp.Signal)
				{
					GameObject go = cp.gameObject;
					UniRx.ObservableExtensions.Subscribe<Character>(cp.Signal.Subject音汎用, delegate (Character c)
					{
						PlayWithDetail(c.PlayingEvent.stringParameter);
					}).AddToWorldDisposer(go);
					UniRx.ObservableExtensions.Subscribe<Character>(CP.Signal.Subject音ボイス, delegate (Character c)
					{
						PlayVoice(c.PlayingEvent.stringParameter);
					}).AddToWorldDisposer(go);
					UniRx.ObservableExtensions.Subscribe<Character>(CP.Signal.Subject音必殺ボイス, delegate (Character c)
					{
						PlayVoice("V_Critical");
					}).AddToWorldDisposer(go);
					UniRx.ObservableExtensions.Subscribe<Character>(CP.Signal.Subject音攻撃ボイス, delegate (Character c)
					{
						if (c == null || Side.IsChain(c.Side))
						{
							return;
						}

						string eventName;
						if (c.PlayingHash == -0x56203bfa || c.PlayingHash == -0x530f334a || c.GameStatus == null || !c.GameStatus.IsDying)
						{
							if (Side.IsPairedGrandew(c.Side))
							{
								Character master = c.Master;
								if (master.PlayingHash == 0x2f234971 || master.PlayingHash == -0x530f334a)
								{
									PlayVoice("V_Attack_H");
									return;
								}
							}

							eventName = c.PlayingEvent.stringParameter;
						}
						else
						{
							eventName = "V_Attack_F";
						}

						PlayVoice(eventName);
					}).AddToWorldDisposer(go);
					UniRx.ObservableExtensions.Subscribe<Character>(CP.Signal.Subject羽ばたき, delegate (Character c)
					{
						if (CP.IsVisible)
						{
							Flap();
						}
					}).AddToWorldDisposer(go);
					UniRx.ObservableExtensions.Subscribe<Character>(CP.Signal.Subject命中直後, delegate (Character c)
					{
						if (c.Phase.IsDeadSomeone())
						{
							GameSound.PostEvent("Field_Combat_Win_Enter", gameObject, null);
						}
					}).AddToWorldDisposer(go);
					if (cp.Observable != null)
					{
						UniRx.ObservableExtensions.Subscribe<(Character, GameObject)>(UniRx.Observable.Take<(Character, GameObject)>(cp.Observable.OnWeaponDropped, 5), delegate ((Character, GameObject) x)
						{
							GameObject item = x.Item2;
							if (item == null)
							{
								return;
							}

							if (item.transform.childCount < 1)
							{
								return;
							}

							GameObject child = item.transform.GetChild(0).gameObject;
							Vector3 position = item.transform.position;
							string groundMaterial = GameSoundUtil.GetGroundMaterialName(position);
							CharacterBuilder builder = x.Item1.Builder;
							string assetWeaponName;
							ItemData.Kinds itemKind;
							if (child == builder.Left || child == builder.Right)
							{
								assetWeaponName = builder.WeaponName;
								itemKind = builder.WeaponKind;
							}
							else
							{
								itemKind = ItemData.Kinds.None;
								assetWeaponName = "";
							}

							GameSound.WeaponLanding(item, assetWeaponName, itemKind, groundMaterial);
						}).AddToWorldDisposer(go);
					}
				}

				WalkingSpeed = 100f;
			}
		}

		private void OnDestroy()
		{
			if (m_IsVoiceLoad && !string.IsNullOrEmpty(m_VoiceID))
			{
				string personSwitchName = CalculateMobVoiceID();
				GameSound.UnloadSystemVoice(personSwitchName);
				return;
			}
		}

		private void LoadVoice()
		{
			if (m_IsVoiceLoad)
			{
				m_VoiceID = CP.Builder.Appearance.Sound.VoiceID;
				if (!string.IsNullOrEmpty(m_VoiceID))
				{
					string personSwitchName = CalculateMobVoiceID();
					m_LoadObj = GameSound.LoadSystemVoice(personSwitchName);
				}
			}
		}

		private void UnloadVoice()
		{
			if (m_IsVoiceLoad && !string.IsNullOrEmpty(m_VoiceID))
			{
				string personSwitchName = CalculateMobVoiceID();
				GameSound.UnloadSystemVoice(personSwitchName);
				return;
			}
		}

		public void Play(string eventName)
		{
			GameSound.PostEvent(eventName, gameObject, null);
		}

		public void PlayWithDetail(string eventName)
		{
			GameObject gameObject = this.gameObject;
			AssetTable.Sound sound = CP.Builder.Appearance.Sound;
			Vector3 position = transform.position;
			string assetWeaponName = CP.Builder.WeaponName;
			ItemData.Kinds itemKind = CP.Builder.WeaponKind;
			CharacterTimespace timespace = CP.Timespace;
			float unitSpeed;
			if ((object)timespace == null)
			{
				unitSpeed = 1f;
			}
			else
			{
				unitSpeed = timespace.PlaybackRate;
			}

			GameSound.UnitSound(eventName, gameObject, sound, position, assetWeaponName, itemKind, unitSpeed);
		}

		public void PlayVoice(string eventName)
		{
			if (VoiceCancelTimes < 1)
			{
				if (m_IsVoiceLoad && IsVoiceReady)
				{
					if (Kaneko.IsNotNull(m_VoiceID))
					{
						string soundId = null;
						if (CP != null)
						{
							CharacterGameStatus gs = CP.GameStatus;
							if (gs.IsValid())
							{
								GodUnit god = gs.Unit.GodUnit;
								if (god != null)
								{
									soundId = god.InfoData.SoundID;
								}
							}
						}

						string personSwitchName = CalculateMobVoiceID();
						GameSound.PersonVoice(gameObject, personSwitchName, soundId, eventName, CP);
						return;
					}
				}
			}
			else
			{
				VoiceCancelTimes--;
			}
		}

		public void PlayVoice_ArenaName(string eventName)
		{
			if (VoiceCancelTimes > 0)
			{
				VoiceCancelTimes--;
				return;
			}

			if (Kaneko.IsNotNull(m_VoiceID))
			{
				string soundId = null;
				if (CP != null)
				{
					CharacterGameStatus gs = CP.GameStatus;
					if (gs.IsValid())
					{
						GodUnit god = gs.Unit.GodUnit;
						if (god != null)
						{
							soundId = god.InfoData.SoundID;
						}
					}
				}

				string personSwitchName = CalculateMobVoiceID();
				GameSound.PersonVoice(gameObject, personSwitchName, soundId, eventName, CP);
			}
		}

		private string CalculateMobVoiceID()
		{
			int num = 0;
			if (!string.IsNullOrEmpty(m_VoiceID) && m_VoiceID.StartsWith("_MOB_"))
			{
				string text = m_VoiceID.Substring("_MOB_".Length, m_VoiceID.Length - "_MOB_".Length);
				if (int.TryParse(text.Substring(text.Length - 1, 1), out num))
				{
					if (CP != null)
					{
						if (CP.GameStatus != null)
						{
							if (CP.GameStatus.IsValid())
							{
								Unit unit = CP.GameStatus.Unit;
								if (unit != null)
								{
									int num2 = UnityEngine.Mathf.Max(0, unit.DisposZ + unit.DisposX);
									int num3 = 0;
									if (num != 0)
									{
										num3 = num2 / num;
									}

									num3 *= num;
									text = text.Substring(0, text.Length - 1);
									return string.Format("{0}{1}", text, num2 - num3 + 1);
								}
							}
						}
					}
				}
			}

			return m_VoiceID;
		}

		public void Footstep()
		{
			GameObject gameObject = this.gameObject;
			Vector3 position = transform.position;
			AssetTable.Sound sound = CP.Builder.Appearance.Sound;
			GameSound.Footstep(gameObject, position, sound, WalkingSpeed);
		}

		public void Swing()
		{
			GameObject gameObject = this.gameObject;
			string weaponName = CP.Builder.WeaponName;
			var weaponKind = CP.Builder.WeaponKind;
			CharacterTimespace timespace = CP.Timespace;
			float unitSpeed = 1f;
			if ((object)timespace != null)
			{
				unitSpeed = timespace.PlaybackRate;
			}

			GameSound.Swing(gameObject, weaponName, weaponKind, unitSpeed);
		}

		public void Flap()
		{
			UnityEngine.GameObject go = gameObject;
			CharacterBuilder builder = CP.Builder;
			string footstepID = builder.Appearance.Sound.FootstepID;
			App.GameSound.Flap(go, footstepID);
		}

		public void WeaponOpen()
		{
			GameSound.WeaponOpen(gameObject, CP.Builder.WeaponName, CP.Builder.WeaponKind);
		}

		public void WeaponClose()
		{
			GameSound.WeaponClose(gameObject, CP.Builder.WeaponName, CP.Builder.WeaponKind);
		}

		public void Shoot()
		{
			GameObject gameObject = this.gameObject;
			string assetWeaponName = CP.Builder.WeaponName;
			App.ItemData.Kinds itemKind = CP.Builder.WeaponKind;
			CharacterTimespace timespace = CP.Timespace;
			float unitSpeed;
			if (timespace is null)
			{
				unitSpeed = 1f;
			}
			else
			{
				unitSpeed = timespace.PlaybackRate;
			}

			App.GameSound.Shoot(gameObject, assetWeaponName, itemKind, unitSpeed);
		}

		public void PlayWinVoice()
		{
			if (m_bWinVoicePlayed)
			{
				return;
			}

			m_bWinVoicePlayed = true;
			Character chr = CP;
			string eventName = SelectWinVoice(chr);
			PlayVoice(eventName);
		}

		public void OnDie()
		{
			CharacterGameStatus gs = CP.GameStatus;
			if (gs.IsValid())
			{
				if (SingletonProcInst<ArenaCombatSequence>.Instance != null)
				{
					return;
				}

				if (SingletonProcInst<JobIntroSequence>.Instance != null)
				{
					return;
				}

				CombatRecord record = CP.Record;
				if (record == null)
				{
					return;
				}

				string eventName = null;
				if (record.FinishStyle == (FinishStyle)2)
				{
					if (!gs.Unit.GetStatus().Test(Unit.Status.Vision) && !gs.Unit.GetStatus().Test(Unit.Status.Summon))
					{
						GameSound.FieldBgm_Pause(300);
						GameSound.PostEvent("BGM_Sys_Die", null);
						eventName = "BGM_Reverb_On";
					}
				}

				if (record.FinishStyle == (FinishStyle)5)
				{
					GameSound.FieldBgm_Final();
					GameSound.StopAllEnv((GameSound.FadeSpeedType)2);
					GameSound.PostEvent("BGM_Reverb_On", null);
					eventName = "Sombre_Die_In";
				}

				if (eventName != null)
				{
					GameSound.PostEvent(eventName, null);
				}
			}
		}

		private static string SelectWinVoice(Character chr)
		{
			if (CombatWorld.Instance.Record.CombatStyle.Any(CombatStyle.Training))
			{
				return "V_Arena_Win";
			}

			if (Side.IsChain(chr.Phase.AttackSide) && Side.IsMaster(chr.Side))
			{
				return "V_Win_Chain";
			}

			if (App.GameSound.IsSeriousChapter())
			{
				return "V_Win_Serious";
			}

			if ((uint)chr.GameStatus.EngageStyle - 1u < 2u)
			{
				return "V_Win_Engage";
			}

			ChapterData m011 = StructData<ChapterData>.Get("M011");
			if (m011 != null && SingletonClass<GameUserData>.Instance.Variable.GetNumber(m011.GetClearedFlagName()) != 0)
			{
				if (chr.GameStatus.Person.Pid == "PID_リュール")
				{
					return "V_Win_After12";
				}
			}
			else
			{
				ChapterData m001 = StructData<ChapterData>.Get("M001");
				if (SingletonClass<GameUserData>.Instance.Chapter == m001)
				{
					if (chr.GameStatus.Person.Pid == "PID_リュール")
					{
						return "V_Win_M001";
					}
				}
			}

			return "V_Win";
		}

		public CharacterSound()
		{
			m_IsVoiceLoad = true;
		}
	}
}
