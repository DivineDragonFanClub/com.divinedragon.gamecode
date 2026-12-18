using System;
using System.Collections.Generic;
using Combat;
using UnityEngine;

namespace App
{
	public class SoundWwise
	{
		public class SoundHandle : SoundSystem.SoundHandle
		{
			private string m_eventName;
			private uint m_eventId;
			private string m_lipSyncDataFileName;
			private GameObject m_gameObject;
			private uint m_playingId;
			private bool m_isPlaying;
			private bool m_isTemporaryGameObject;
			private Character m_character;
			private EventCharacterMouthController m_eventCharacterMouthController;
			public SoundHandle() : base()
			{
			}

			public void Init(string eventName, GameObject gameObject, uint playingId, bool isTemporaryGameObject)
			{
				m_eventName = eventName;
				m_eventId = AkSoundEngine.GetIDFromString(eventName);
				if (!gameObject)
				{
					gameObject = GetWwiseGlobalObject();
				}

				m_gameObject = gameObject;
				m_isTemporaryGameObject = isTemporaryGameObject;
				m_playingId = playingId;
				m_isPlaying = IsEnable();
			}

			public override string GetEventName()
			{
				return m_eventName;
			}

			public override uint GetEventId()
			{
				return m_eventId;
			}

			public override bool IsPlaying()
			{
				return m_isPlaying;
			}

			public override GameObject GetGameObject()
			{
				return m_gameObject;
			}

			public override uint GetPlayingId()
			{
				return m_playingId;
			}

			public override Character GetCharacter()
			{
				return m_character;
			}

			public override EventCharacterMouthController GetEventCharacterMouthController()
			{
				return m_eventCharacterMouthController;
			}

			public override void SetCharacter(Character character)
			{
				m_character = character;
			}

			public override void SetEventCharacterMouthController(EventCharacterMouthController eventCharacterMouthController)
			{
				m_eventCharacterMouthController = eventCharacterMouthController;
			}

			public override string GetLipSyncDataFileName()
			{
				return m_lipSyncDataFileName;
			}

			public bool IsTemporaryObject()
			{
				return m_isTemporaryGameObject;
			}

			public void SetIsPlaying(bool isPlaying)
			{
				m_isPlaying = isPlaying;
			}

			public void SetLipSyncDataFileName(string lipSyncDataFileName)
			{
				m_lipSyncDataFileName = lipSyncDataFileName;
			}

			public override bool IsEnable()
			{
				if (!string.IsNullOrEmpty(m_eventName))
				{
					if (!(m_gameObject == null))
					{
						return m_playingId != 0;
					}
				}

				return false;
			}

			public override void Stop(int fadeMsec)
			{
				SoundWwise.StopSoundOnEvent(m_eventName, fadeMsec, m_gameObject, m_playingId);
			}

			public override void Pause(int fadeMsec)
			{
				PauseSoundOnEvent(m_eventName, fadeMsec, m_gameObject, m_playingId);
			}
		}

		public class SoundParam : SoundSystem.ISoundParam
		{
			private static int MasterVolumeMin = 0;
			private static int MasterVolumeMax = 100;
			private static int ConfigVolumeMin = 0;
			private static int ConfigVolumeMax = 120;
			private static string MasterBgmVolumeName = "VolumeControlSystem_BGM";
			private static string MasterEnvVolumeName = "VolumeControlSystem_Env";
			private static string MasterSeVolumeName = "VolumeControlSystem_SE";
			private static string MasterVoiceVolumeName = "VolumeControlSystem_Voice";
			private static string ConfigBgmVolumeName = "VolumeControlConfig_BGM";
			private static string ConfigEnvVolumeName = "VolumeControlConfig_Env";
			private static string ConfigSeVolumeName = "VolumeControlConfig_SE";
			private static string ConfigVoiceVolumeName = "VolumeControlConfig_Voice";
			private GameObject m_rootGameObject;
			public SoundParam()
			{
				m_rootGameObject = SoundWwise.GetWwiseGlobalObject();
			}

			private float GetVolumeCommon(string paramName, float min, float max)
			{
				float value = 0f;
				SoundWwise.GetGameParameter(paramName, out value);
				value = System.Math.Max(value, min);
				float clamped = System.Math.Min(value, max);
				return (clamped - min) / (max - min);
			}

			private void SetVolumeCommon(string paramName, float vol, float min, float max, int fadeMsec)
			{
				float clamped = System.Math.Min(System.Math.Max(vol, min), max);
				SoundWwise.SetGameParameter(paramName, (max - min) * clamped + min, fadeMsec);
			}

			private float GetMasterVolumeCommon(string paramName)
			{
				return GetVolumeCommon(paramName, MasterVolumeMin, MasterVolumeMax);
			}

			private void SetConfigVolumeCommon(string paramName, float vol, int fadeMsec)
			{
				SetVolumeCommon(paramName, vol, (float)ConfigVolumeMin, (float)ConfigVolumeMax, fadeMsec);
			}

			public float GetMasterBgmVolume()
			{
				return GetMasterVolumeCommon(MasterBgmVolumeName);
			}

			public float GetMasterSeVolume()
			{
				return GetMasterVolumeCommon(MasterSeVolumeName);
			}

			public float GetMasterEnvVolume()
			{
				return GetMasterVolumeCommon(MasterEnvVolumeName);
			}

			public float GetMasterVoiceVolume()
			{
				return GetMasterVolumeCommon(MasterVoiceVolumeName);
			}

			public void SetMasterBgmVolume(float vol, int fadeMsec)
			{
				SetVolumeCommon(MasterBgmVolumeName, vol, MasterVolumeMin, MasterVolumeMax, fadeMsec);
			}

			public void SetMasterSeVolume(float vol, int fadeMsec)
			{
				SetVolumeCommon(MasterSeVolumeName, vol, MasterVolumeMin, MasterVolumeMax, fadeMsec);
			}

			public void SetMasterEnvVolume(float vol, int fadeMsec)
			{
				SetVolumeCommon(MasterEnvVolumeName, vol, MasterVolumeMin, MasterVolumeMax, fadeMsec);
			}

			public void SetMasterVoiceVolume(float vol, int fadeMsec)
			{
				SetVolumeCommon(MasterVoiceVolumeName, vol, MasterVolumeMin, MasterVolumeMax, fadeMsec);
			}

			public void ResetMasterBgmVolume(int fadeMsec)
			{
				SoundWwise.ResetGameParameter(MasterBgmVolumeName, fadeMsec);
			}

			public void ResetMasterSeVolume(int fadeMsec)
			{
				SoundWwise.ResetGameParameter(MasterSeVolumeName, fadeMsec);
			}

			public void ResetMasterEnvVolume(int fadeMsec)
			{
				SoundWwise.ResetGameParameter(MasterEnvVolumeName, fadeMsec);
			}

			public void ResetMasterVoiceVolume(int fadeMsec)
			{
				SoundWwise.ResetGameParameter(MasterVoiceVolumeName, fadeMsec);
			}

			public float GetConfigBgmVolume()
{return default;}
			public float GetConfigSeVolume()
{return default;}
			public float GetConfigEnvVolume()
{return default;}
			public float GetConfigVoiceVolume()
{return default;}
			public void SetConfigBgmVolume(float vol, int fadeMsec)
			{
				SetConfigVolumeCommon(ConfigBgmVolumeName, vol, fadeMsec);
			}

			public void SetConfigSeVolume(float vol, int fadeMsec)
			{
				SetVolumeCommon(ConfigSeVolumeName, vol, ConfigVolumeMin, ConfigVolumeMax, fadeMsec);
			}

			public void SetConfigEnvVolume(float vol, int fadeMsec)
			{
				SetConfigVolumeCommon(ConfigEnvVolumeName, vol, fadeMsec);
			}

			public void SetConfigVoiceVolume(float vol, int fadeMsec)
			{
				SetVolumeCommon(ConfigVoiceVolumeName, vol, ConfigVolumeMin, ConfigVolumeMax, fadeMsec);
			}

			public void SetVolume(float vol, GameObject gameObject)
			{
				SoundWwise.SetVolume(vol, gameObject);
			}

			public bool GetValue(string valueName, bool isGlobal, out uint value)
{value = default;return default;}
			public bool GetValue(string valueName, GameObject gameObject, bool isGlobal, out uint value)
{value = default;return default;}
			public bool GetValue(string valueName, out float value)
			{
				return SoundWwise.GetGameParameter(valueName, out value);
			}

			public bool GetValue(string valueName, GameObject gameObject, out float value)
{value = default;return default;}
			public bool SetValue(string valueName, bool isGlobal, string value)
			{
				if (string.IsNullOrEmpty(valueName))
				{
					return false;
				}

				if (isGlobal)
				{
					return SoundWwise.SetState(valueName, value);
				}

				if (!string.IsNullOrEmpty(valueName) && !string.IsNullOrEmpty(value))
				{
					return AkSoundEngine.SetSwitch(valueName, value, m_rootGameObject) == AKRESULT.AK_Success;
				}

				return false;
			}

			public bool SetValue(string valueName, bool isGlobal, uint value)
{return default;}
			public bool SetValue(string valueName, bool isGlobal, string value, GameObject gameObject)
			{
				if (string.IsNullOrEmpty(valueName))
				{
					return false;
				}

				if (isGlobal)
				{
					return SoundWwise.SetState(valueName, value);
				}

				return SoundWwise.SetSwitch(valueName, value, gameObject);
			}

			public bool SetValue(string valueName, bool isGlobal, uint value, GameObject gameObject)
{return default;}
			public bool SetValue(string valueName, float value)
			{
				return SoundWwise.SetGameParameter(valueName, value, 0);
			}

			public bool SetValue(string valueName, float value, GameObject gameObject)
			{
				return SoundWwise.SetGameParameter(valueName, value, gameObject, 0);
			}

			public bool SetPosition(Vector3 pos, Vector3 foward, Vector3 up, GameObject gameObject)
{return default;}
			public GameObject GetAudioListenerObject()
{return default;}
			public Vector3 GetAudioListenerPosistion()
{return default;}
			public Quaternion GetAudioListenerRotation()
{return default;}
			public void SetAudioListenerPosition(Vector3 listenerPos)
			{
				SoundWwise.SetAudioListenerPosistion(listenerPos);
			}

			public void SetAudioListenerRotation(Quaternion listenerRot)
			{
				SoundWwise.SetAudioListenerRotation(listenerRot);
			}

			static SoundParam()
			{
				MasterVolumeMin = 0;
				MasterVolumeMax = 100;
				ConfigVolumeMin = 0;
				ConfigVolumeMax = 120;
				MasterBgmVolumeName = "VolumeControlSystem_BGM";
				MasterEnvVolumeName = "VolumeControlSystem_Env";
				MasterSeVolumeName = "VolumeControlSystem_SE";
				MasterVoiceVolumeName = "VolumeControlSystem_Voice";
				ConfigBgmVolumeName = "VolumeControlConfig_BGM";
				ConfigEnvVolumeName = "VolumeControlConfig_Env";
				ConfigSeVolumeName = "VolumeControlConfig_SE";
				ConfigVoiceVolumeName = "VolumeControlConfig_Voice";
			}
		}

		public class SoundLoad : SoundSystem.ISoundLoad
		{
			public void Load(string name)
			{
				SoundWwise.SoundBankManager.LoadBank(name);
			}

			public void LoadAsync(string name)
{}
			public bool IsLoading()
{return default;}
			public bool IsLoading(string name)
{return default;}
			public bool IsLoaded(string name)
{return default;}
			public void Unload(string name)
			{
				SoundBankManager.UnloadBank(name);
			}

			public void UnloadAll()
{}
			public void ReloadBySetLanguage(Language.Voices language)
{}
			public bool PrepareEvent(string eventName)
{return default;}
			public bool PrepareEvent(string[] eventNameArray)
{return default;}
			public bool PrepareEventAsync(string eventName, out SoundSystem.ResultSoundLoad resultSoundLoad)
			{
				AKRESULT result = App.SoundWwise.PrepareEventAsync(eventName, out resultSoundLoad);
				return result == AKRESULT.AK_Success || result == AKRESULT.AK_BankAlreadyLoaded;
			}

			public bool PrepareEventAsync(string[] eventNameArray, out SoundSystem.ResultSoundLoad resultSoundLoad)
{resultSoundLoad = default;return default;}
			public void UnprepareEvent(string eventName)
			{
				string[] eventNameArray = new string[1]
				{
					eventName
				};
				SoundWwise.UnprepareEvent(eventNameArray);
			}

			public void UnprepareEvent(string[] eventNameArray)
{}
			public bool PrepareSwitch(string switchGroupName, string switchName)
{return default;}
			public bool PrepareSwitch(string switchGroupName, string[] switchNameArray)
{return default;}
			public bool PrepareSwitchAsync(string switchGroupName, string switchName, out SoundSystem.ResultSoundLoad resultSoundLoad)
			{
				AKRESULT result = global::App.SoundWwise.PrepareSwitchAsync(switchGroupName, switchName, out resultSoundLoad);
				return result == AKRESULT.AK_Success || result == AKRESULT.AK_BankAlreadyLoaded;
			}

			public bool PrepareSwitchAsync(string switchGroupName, string[] switchNameArray, out SoundSystem.ResultSoundLoad resultSoundLoad)
			{
				AKRESULT result = SoundWwise.PrepareSwitchAsync(switchGroupName, switchNameArray, out resultSoundLoad);
				return result == AKRESULT.AK_Success || result == AKRESULT.AK_BankAlreadyLoaded;
			}

			public void UnprepareSwitch(string switchGroupName, string switchName)
			{
				SoundWwise.UnprepareSwitch(switchGroupName, switchName);
			}

			public void UnprepareSwitch(string switchGroupName, string[] switchNameArray)
			{
				SoundWwise.UnprepareSwitch(switchGroupName, switchNameArray);
			}

			public void ClearPrepare()
{}
			public SoundLoad()
			{
			}
		}

		public class SoundPlay : SoundSystem.ISoundPlay
		{
			private class GameObjectPool
			{
				private const int GameObjectDefaultNum = 128;
				private List<GameObject> m_objList;
				public GameObjectPool(GameObject parent)
				{
					m_objList = new List<GameObject>();
					for (int i = 0; i < 128; i++)
					{
						GameObject obj = new GameObject();
						obj.name = "SndObj";
						obj.transform.parent = parent.transform;
						m_objList.Add(obj);
					}
				}

				public void Push(GameObject obj)
				{
					if (m_objList.Count < 128)
					{
						m_objList.Add(obj);
					}
				}
			}

			private const uint DefaultCallbackFlag = 5u;
			private const uint GetPositionFlag = 3145728u;
			private GameObject m_rootGameObject;
			private GameObjectPool m_soundObjects;
			public SoundPlay()
			{
				m_rootGameObject = SoundWwise.GetWwiseGlobalObject();
				m_soundObjects = new GameObjectPool(m_rootGameObject);
			}

			public GameObject PopTemporaryGameObject()
{return default;}
			public void PostEventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo)
			{
				if (cookie != null)
				{
					SoundHandle handle = (SoundHandle)cookie;
					GameObject obj = handle.GetGameObject();
					string eventName = handle.GetEventName();
					uint eventId = handle.GetEventId();
					uint playingId = handle.GetPlayingId();
					if (type == AkCallbackType.AK_Marker)
					{
						AkMarkerCallbackInfo markerInfo = (AkMarkerCallbackInfo)callbackInfo;
						string label = markerInfo.strLabel;
						if (label.StartsWith("Expression:"))
						{
							Character character = handle.GetCharacter();
							if (!(character != null))
							{
								return;
							}

							string[] args = GetMarkerCmdArgs(label, "Expression:");
							character.PlayFacial(args[0]);
							return;
						}

						if (label.StartsWith("Motion:"))
						{
							Character character = handle.GetCharacter();
							if (!(character != null))
							{
								return;
							}

							string[] args = GetMarkerCmdArgs(label, "Motion:");
							character.Play(args[0], 0, -1f, -1f);
							return;
						}

						if (label.StartsWith("Event:"))
						{
							string[] args = GetMarkerCmdArgs(label, "Event:");
							string markerEventName = args[0];
							GameSound.PostEvent(markerEventName, null);
							return;
						}

						if (label.StartsWith("Caption:"))
						{
							string[] args = GetMarkerCmdArgs(label, "Caption:");
							MovieSequence.StartCaption(args[0], int.Parse(args[1]));
							return;
						}

						if (label.StartsWith("TitleLogo:"))
						{
							string[] args = GetMarkerCmdArgs(label, "TitleLogo:");
							MovieSequence.StartTitleLogo(int.Parse(args[0]));
							return;
						}

						if (label.StartsWith("Wakeup_Fadeout:"))
						{
							string[] args = GetMarkerCmdArgs(label, "Wakeup_Fadeout:");
							Fade.FadeOut(float.Parse(args[0]) * 0.001f);
							return;
						}

						if (!label.StartsWith("V_"))
						{
							return;
						}

						EventCharacterMouthController mouthController = handle.GetEventCharacterMouthController();
						if (!(mouthController != null))
						{
							return;
						}

						mouthController.SetVoiceEventName(eventName);
						if (handle.GetLipSyncDataFileName() != null)
						{
							return;
						}

						handle.SetLipSyncDataFileName(label);
						SingletonMonoBehaviour<SoundManager>.Instance.LoadLipSyncDataAsync(label);
						return;
					}

					if (type == AkCallbackType.AK_EndOfEvent)
					{
						string lipSyncDataFileName = handle.GetLipSyncDataFileName();
						if (!string.IsNullOrEmpty(lipSyncDataFileName))
						{
							SingletonMonoBehaviour<SoundManager>.Instance.UnloadLipSyncData(lipSyncDataFileName);
							handle.SetLipSyncDataFileName(null);
						}

						if (handle.IsTemporaryObject())
						{
							m_soundObjects.Push(obj);
						}

						handle.SetIsPlaying(false);
					}
				}
			}

			private string[] GetMarkerCmdArgs(string markerName, string cmdName)
			{
				string text = markerName.Replace(cmdName, "");
				string[] removeWords = new string[2]
				{
					"\u3000",
					" "
				};
				foreach (string removeWord in removeWords)
				{
					text = text.Replace(removeWord, "");
				}

				return text.Split(new char[1] { ',' });
			}

			public bool IsEventLoaded(string eventName)
{return default;}
			public SoundSystem.SoundHandle PostEvent(string eventName, bool isGetPosition)
			{
				SoundWwise.SoundHandle soundHandle = new SoundWwise.SoundHandle();
				if (SoundWwise.IsEventLoaded(eventName))
				{
					UnityEngine.GameObject gameObject = m_rootGameObject;
					uint flag = isGetPosition ? 0x300005u : 5u;
					AkCallbackManager.EventCallback callback = new AkCallbackManager.EventCallback(PostEventCallback);
					uint playingId = SoundWwise.PostEvent(eventName, gameObject, flag, callback, soundHandle);
					soundHandle.Init(eventName, m_rootGameObject, playingId, false);
				}

				return soundHandle;
			}

			public SoundSystem.SoundHandle PostEvent(string eventName, GameObject gameObject, bool isGetPosition)
			{
				SoundWwise.SoundHandle soundHandle = new SoundWwise.SoundHandle();
				if (SoundWwise.IsEventLoaded(eventName))
				{
					uint flag = isGetPosition ? 0x300005u : 5u;
					uint playingId = SoundWwise.PostEvent(eventName, gameObject, flag, new AkCallbackManager.EventCallback(PostEventCallback), soundHandle);
					soundHandle.Init(eventName, gameObject, playingId, false);
				}

				return soundHandle;
			}

			public SoundSystem.SoundHandle PostEventWithTemporaryGameObject(string eventName, GameObject temporaryGameObject, bool isGetPosition)
{return default;}
			public void StopSoundOnEvent(string eventName, int fadeMsec)
{}
			public void StopSoundOnEvent(string eventName, int fadeMsec, GameObject gameObject)
{}
			public void PauseSoundOnEvent(string eventName, int fadeMsec)
{}
			public void PauseSoundOnEvent(string eventName, int fadeMsec, GameObject gameObject)
{}
			public void ResumeSoundOnEvent(string eventName, int fadeMsec)
{}
			public void ResumeSoundOnEvent(string eventName, int fadeMsec, GameObject gameObject)
{}
			public void StopByPlayingId(uint playingId, int fadeMsec)
{}
			public int GetPlayPosition(uint playingId, int positionOffset)
{return default;}		}

		public class SoundBankManager : SingletonProcInst<SoundBankManager>
		{
			public enum States
			{
				Loading,
				Loaded,
				Unexist
			}

			private enum InternalStates
			{
				Loading,
				LoadSucceeded,
				LoadFailed
			}

			private class BankHandle
			{
				protected bool m_isPrepareLoad;
				protected string m_bankName;
				protected uint m_bankID;
				protected int m_refCount;
				protected States m_state;
				protected InternalStates m_internalState;
				public string BankName
				{
					get
					{
						return m_bankName;
					}
				}

				public int RefCount
				{
					get
					{
						return m_refCount;
					}
				}

				public States State
				{
					get
					{
						return m_state;
					}

					set
					{
						m_state = value;
					}
				}

				public InternalStates InternalState
				{
					get
					{
						return m_internalState;
					}
				}

				public BankHandle(string bankName, bool isPrepareLoad)
				{
					m_bankName = bankName;
					m_isPrepareLoad = isPrepareLoad;
					m_bankID = 0;
					m_refCount = 0;
					m_state = States.Loading;
					m_internalState = InternalStates.Loading;
				}

				public bool LoadBank()
				{
					bool success = true;
					if (m_refCount == 0)
					{
						if (DoLoadBank() != AKRESULT.AK_Success)
						{
							AkSoundEngine.IsInitialized();
							success = false;
						}
					}

					m_refCount++;
					return success;
				}

				public void UnloadBank()
				{
					DoUnloadBank();
				}

				public void IncRef()
				{
					m_refCount++;
				}

				public void DecRef()
				{
					m_refCount--;
				}

				protected virtual AKRESULT DoLoadBank()
				{
					AKRESULT result;
					if (!m_isPrepareLoad)
					{
						result = AkSoundEngine.LoadBank(m_bankName, out m_bankID);
					}
					else
					{
						result = AkSoundEngine.PrepareBank(AkPreparationType.Preparation_Load, m_bankName, AkBankContent.AkBankContent_StructureOnly);
					}

					if (result == AKRESULT.AK_Success)
					{
						m_state = States.Loaded;
						m_internalState = InternalStates.LoadSucceeded;
					}

					return result;
				}

				protected virtual void DoUnloadBank()
				{
					if (m_isPrepareLoad)
					{
						AkSoundEngine.PrepareBank(AkPreparationType.Preparation_Unload, m_bankName);
						return;
					}

					AkSoundEngine.UnloadBank(m_bankID, System.IntPtr.Zero, null, null);
				}
			}

			private Dictionary<string, BankHandle> m_bankHandles;
			private List<BankHandle> m_workRemovingHandles;
			public static void Create()
			{
				SoundBankManager soundBankManager = new SoundBankManager();
				soundBankManager.CreateNoDesc(Proc.GetRootLow());
			}

			public static bool LoadBank(string name)
			{
				return SingletonProcInst<SoundBankManager>.Instance.LoadBankImpl(name);
			}

			public static void UnloadBank(string name)
			{
				BankHandle handle;
				if (SingletonProcInst<SoundBankManager>.Instance.m_bankHandles.TryGetValue(name, out handle))
				{
					handle.DecRef();
				}
			}

			protected override void OnTick()
			{
				Dictionary<string, BankHandle>.Enumerator enumerator = m_bankHandles.GetEnumerator();
				while (enumerator.MoveNext())
				{
					BankHandle item = enumerator.Current.Value;
					if (item.State == States.Loading)
					{
						if (item.InternalState == InternalStates.LoadFailed)
						{
							m_workRemovingHandles.Add(item);
						}
						else if (item.InternalState == InternalStates.LoadSucceeded)
						{
							item.State = States.Loaded;
						}
					}
					else if (item.RefCount < 1)
					{
						item.UnloadBank();
						m_workRemovingHandles.Add(item);
					}
				}

				enumerator.Dispose();
				for (int i = 0; i < m_workRemovingHandles.Count; i++)
				{
					m_bankHandles.Remove(m_workRemovingHandles[i].BankName);
				}

				m_workRemovingHandles.Clear();
			}

			protected override void OnDispose()
			{
				CleanupImpl();
				base.OnDispose();
			}

			private bool LoadBankImpl(string bankName)
			{
				BankHandle handle = null;
				if (!m_bankHandles.TryGetValue(bankName, out handle))
				{
					handle = new BankHandle(bankName, false);
					if (!handle.LoadBank())
					{
						return false;
					}

					m_bankHandles.Add(bankName, handle);
				}
				else
				{
					handle.IncRef();
				}

				return true;
			}

			private void CleanupImpl()
			{
				foreach (KeyValuePair<string, BankHandle> bankHandle in m_bankHandles)
				{
					bankHandle.Value.UnloadBank();
				}

				m_bankHandles.Clear();
			}

			public SoundBankManager()
			{
				m_bankHandles = new Dictionary<string, BankHandle>();
				m_workRemovingHandles = new List<BankHandle>();
			}
		}

		public class SoundPrepareManager
		{
			private class Param
			{
				private int m_reference;
				public bool IncRef()
				{
					m_reference++;
					return m_reference == 1;
				}

				public bool DecRef()
				{
					m_reference--;
					return m_reference < 1;
				}

				public Param()
				{
				}
			}

			private class EventParam : Param
			{
				private string m_eventName;
				public EventParam(string eventName)
				{
					m_eventName = eventName;
				}
			}

			private class SwitchParam : Param
			{
				private string m_switchGroupName;
				private string m_switchName;
				public SwitchParam(string switchGroupName, string switchName)
				{
					m_switchGroupName = switchGroupName;
					m_switchName = switchName;
				}
			}

			private class EventParamList
			{
				private Dictionary<string, EventParam> m_paramList;
				public bool IncRef(string eventName)
				{
					EventParam param;
					if (!m_paramList.TryGetValue(eventName, out param))
					{
						param = new EventParam(eventName);
						m_paramList.Add(eventName, param);
					}

					return param.IncRef();
				}

				public bool DecRef(string eventName)
				{
					EventParam param;
					if (m_paramList.TryGetValue(eventName, out param) && param.DecRef())
					{
						m_paramList.Remove(eventName);
						return true;
					}

					return false;
				}

				public EventParamList()
				{
					m_paramList = new Dictionary<string, EventParam>();
				}
			}

			private class SwitchParamList
			{
				private string m_switchGroupName;
				private Dictionary<string, SwitchParam> m_paramList;
				public SwitchParamList(string switchGroupName)
				{
					m_switchGroupName = switchGroupName;
					m_paramList = new Dictionary<string, SwitchParam>();
				}

				public bool IncRef(string switchName)
				{
					SwitchParam param;
					if (!m_paramList.TryGetValue(switchName, out param))
					{
						param = new SwitchParam(m_switchGroupName, switchName);
						m_paramList.Add(switchName, param);
					}

					return param.IncRef();
				}

				public bool DecRef(string switchName)
				{
					SwitchParam param;
					if (m_paramList.TryGetValue(switchName, out param) && param.DecRef())
					{
						m_paramList.Remove(switchName);
						return true;
					}

					return false;
				}
			}

			private class SwitchGroupParamList
			{
				private Dictionary<string, SwitchParamList> m_paramListList;
				public bool IncRef(string switchGroupName, string switchName)
				{
					SwitchParamList paramList = null;
					if (!m_paramListList.TryGetValue(switchGroupName, out paramList))
					{
						paramList = new SwitchParamList(switchGroupName);
						m_paramListList.Add(switchGroupName, paramList);
					}

					return paramList.IncRef(switchName);
				}

				public bool DecRef(string switchGroupName, string switchName)
				{
					if (!m_paramListList.TryGetValue(switchGroupName, out var paramList))
					{
						return false;
					}

					return paramList.DecRef(switchName);
				}

				public SwitchGroupParamList()
				{
					m_paramListList = new Dictionary<string, SwitchParamList>();
				}
			}

			private static EventParamList m_eventParamList = new EventParamList();
			private static SwitchGroupParamList m_switchGroupParamList = new SwitchGroupParamList();
			public static bool IncRef_Event(string eventName)
			{
				return m_eventParamList.IncRef(eventName);
			}

			public static bool DecRef_Event(string eventName)
			{
				return m_eventParamList.DecRef(eventName);
			}

			public static bool IncRef_Switch(string switchGroupName, string eventName)
			{
				return m_switchGroupParamList.IncRef(switchGroupName, eventName);
			}

			public static bool DecRef_Switch(string switchGroupName, string eventName)
			{
				return m_switchGroupParamList.DecRef(switchGroupName, eventName);
			}

			public SoundPrepareManager()
			{
			}

			static SoundPrepareManager()
			{
				m_eventParamList = new EventParamList();
				m_switchGroupParamList = new SwitchGroupParamList();
			}
		}

		public static string WwiseGlobalObjectName = "WwiseGlobalObject";
		public static string AudioListenerObjectName = "AudioListenerObject";
		private static GameObject s_WwiseGlobalObject = null;
		private static GameObject s_audioListenerObject = null;
		public static void Init(GameObject WwiseGlobalObject)
		{
			s_WwiseGlobalObject = WwiseGlobalObject;
			s_audioListenerObject = s_WwiseGlobalObject.transform.Find(AudioListenerObjectName).gameObject;
		}

		public static GameObject GetWwiseGlobalObject()
		{
			if (s_WwiseGlobalObject)
			{
				return s_WwiseGlobalObject;
			}

			return GameObject.Find(WwiseGlobalObjectName);
		}

		public static GameObject GetAudioListenerObject()
		{
			if (s_audioListenerObject)
			{
				return s_audioListenerObject;
			}

			GameObject globalObject = GetWwiseGlobalObject();
			if (globalObject)
			{
				return globalObject.transform.Find(AudioListenerObjectName).gameObject;
			}

			return null;
		}

		public static void SetLanguage(Language.Voices language)
		{
			string languageName;
			if (language == Language.Voices.Japanese)
			{
				languageName = "Japanese";
			}
			else if (language == Language.Voices.English)
			{
				languageName = "English";
			}
			else
			{
				languageName = "Japanese";
			}

			AkSoundEngine.SetCurrentLanguage(languageName);
		}

		public static AKRESULT PrepareEventAsync(string eventName, out SoundSystem.ResultSoundLoad resultSoundLoad)
		{
			string[] eventNameArray = new string[1]
			{
				eventName
			};
			return PrepareEventAsync(eventNameArray, out resultSoundLoad);
		}

		public static AKRESULT PrepareEventAsync(string[] eventNameArray, out SoundSystem.ResultSoundLoad resultSoundLoad)
		{
			string[] nameArray = CalcPrepareEventNameArray(eventNameArray);
			resultSoundLoad = new SoundSystem.ResultSoundLoad();
			if (nameArray.Length != 0)
			{
				AkCallbackManager.BankCallback bankCallback = new AkCallbackManager.BankCallback(SoundSystem.ResultSoundLoad.LoadAsyncCallback);
				return AkSoundEngine.PrepareEvent(AkPreparationType.Preparation_Load, nameArray, (uint)nameArray.Length, bankCallback, resultSoundLoad);
			}

			resultSoundLoad.SetStatus(SoundSystem.ResultSoundLoad.Status.Success);
			return AKRESULT.AK_BankAlreadyLoaded;
		}

		private static string[] CalcPrepareEventNameArray(string[] eventNameArray)
		{
			List<string> list = new List<string>();
			foreach (string eventName in eventNameArray)
			{
				if (SoundPrepareManager.IncRef_Event(eventName))
				{
					list.Add(eventName);
				}
			}

			return list.ToArray();
		}

		public static void UnprepareEvent(string[] eventNameArray)
		{
			string[] eventNames = CalcUnprepareEventNameArray(eventNameArray);
			AkSoundEngine.PrepareEvent(AkPreparationType.Preparation_Unload, eventNames, (uint)eventNames.Length);
		}

		private static string[] CalcUnprepareEventNameArray(string[] eventNameArray)
		{
			List<string> list = new List<string>();
			foreach (string eventName in eventNameArray)
			{
				if (SoundPrepareManager.DecRef_Event(eventName))
				{
					list.Add(eventName);
				}
			}

			return list.ToArray();
		}

		public static AKRESULT PrepareSwitchAsync(string switchGroupName, string switchName, out SoundSystem.ResultSoundLoad resultSoundLoad)
		{
			string[] gameSyncNameArray = new string[1]
			{
				switchName
			};
			return PrepareSwitchAsync(switchGroupName, gameSyncNameArray, out resultSoundLoad);
		}

		public static AKRESULT PrepareSwitchAsync(string switchGroupName, string[] switchNameArray, out SoundSystem.ResultSoundLoad resultSoundLoad)
		{
			return PrepareGameSyncAsync(AkGroupType.AkGroupType_Switch, switchGroupName, switchNameArray, out resultSoundLoad);
		}

		private static AKRESULT PrepareGameSyncAsync(AkGroupType groupType, string gameSyncGroupName, string[] gameSyncNameArray, out SoundSystem.ResultSoundLoad resultSoundLoad)
		{
			string[] prepareNameArray = CalcPrepareGameSyncNameArray(groupType, gameSyncGroupName, gameSyncNameArray);
			resultSoundLoad = new SoundSystem.ResultSoundLoad();
			if (prepareNameArray.Length != 0)
			{
				return AkSoundEngine.PrepareGameSyncs(AkPreparationType.Preparation_Load, groupType, gameSyncGroupName, prepareNameArray, (uint)prepareNameArray.Length, new AkCallbackManager.BankCallback(SoundSystem.ResultSoundLoad.LoadAsyncCallback), resultSoundLoad);
			}

			resultSoundLoad.SetStatus(SoundSystem.ResultSoundLoad.Status.Success);
			return AKRESULT.AK_BankAlreadyLoaded;
		}

		private static string[] CalcPrepareGameSyncNameArray(AkGroupType groupType, string gameSyncGroupName, string[] gameSyncNameArray)
		{
			List<string> list = new List<string>();
			if (groupType == AkGroupType.AkGroupType_Switch)
			{
				foreach (string gameSyncName in gameSyncNameArray)
				{
					if (SoundPrepareManager.IncRef_Switch(gameSyncGroupName, gameSyncName))
					{
						list.Add(gameSyncName);
					}
				}
			}
			else
			{
				foreach (string gameSyncName in gameSyncNameArray)
				{
				}
			}

			return list.ToArray();
		}

		public static void UnprepareSwitch(string switchGroupName, string switchName)
		{
			string[] gameSyncNameArray = new string[1];
			gameSyncNameArray[0] = switchName;
			string[] switchNameArray = CalcUnprepareGameSyncNameArray(AkGroupType.AkGroupType_Switch, switchGroupName, gameSyncNameArray);
			ClearPrepareSwitch(switchGroupName, switchNameArray);
		}

		public static void UnprepareSwitch(string switchGroupName, string[] switchNameArray)
		{
			string[] names = CalcUnprepareGameSyncNameArray(AkGroupType.AkGroupType_Switch, switchGroupName, switchNameArray);
			ClearPrepareSwitch(switchGroupName, names);
		}

		public static void ClearPrepareSwitch(string switchGroupName, string[] switchNameArray)
		{
			AkSoundEngine.PrepareGameSyncs(AkPreparationType.Preparation_Unload, AkGroupType.AkGroupType_Switch, switchGroupName, switchNameArray, (uint)switchNameArray.Length);
		}

		private static string[] CalcUnprepareGameSyncNameArray(AkGroupType groupType, string gameSyncGroupName, string[] gameSyncNameArray)
		{
			List<string> list = new List<string>();
			if (groupType == AkGroupType.AkGroupType_Switch)
			{
				foreach (string gameSyncName in gameSyncNameArray)
				{
					if (SoundPrepareManager.DecRef_Switch(gameSyncGroupName, gameSyncName))
					{
						list.Add(gameSyncName);
					}
				}
			}
			else
			{
				foreach (string gameSyncName in gameSyncNameArray)
				{
				}
			}

			return list.ToArray();
		}

		public static bool IsEventLoaded(string eventName)
		{
			AkObjectInfoArray objectInfoArray = new AkObjectInfoArray(1);
			uint count = 0;
			AKRESULT result = AkSoundEngine.QueryAudioObjectIDs(eventName, ref count, objectInfoArray);
			return result != AKRESULT.AK_IDNotFound;
		}

		public static uint PostEvent(string eventName, GameObject gameObject, uint flag, AkCallbackManager.EventCallback callback, object cookie)
		{
			return AkSoundEngine.PostEvent(eventName, gameObject, flag | 1, callback, cookie);
		}

		public static void StopSoundOnEvent(string eventName, int msec, GameObject gameObject, uint playingId)
		{
			AkSoundEngine.ExecuteActionOnEvent(eventName, AkActionOnEventType.AkActionOnEventType_Stop, gameObject, msec, AkCurveInterpolation.AkCurveInterpolation_Linear, playingId);
		}

		public static void PauseSoundOnEvent(string eventName, int msec, GameObject gameObject, uint playingId)
		{
			AkSoundEngine.ExecuteActionOnEvent(eventName, AkActionOnEventType.AkActionOnEventType_Pause, gameObject, msec, AkCurveInterpolation.AkCurveInterpolation_Linear, playingId);
		}

		public static void SetVolume(float vol, GameObject gameObject)
		{
			if (gameObject == GetWwiseGlobalObject())
			{
				return;
			}

			AkSoundEngine.SetGameObjectOutputBusVolume(gameObject, GetAudioListenerObject(), vol);
		}

		public static bool GetState(string stateGroupName, out uint value)
		{
			value = 0;
			if (string.IsNullOrEmpty(stateGroupName))
			{
				return false;
			}

			return AkSoundEngine.GetState(stateGroupName, out value) == AKRESULT.AK_Success;
		}

		public static bool GetGameParameter(string paramName, out float value)
		{
			int valueType = 0;
			value = 0f;
			if (string.IsNullOrEmpty(paramName))
			{
				return false;
			}

			valueType = 1;
			return AkSoundEngine.GetRTPCValue(paramName, null, 0, out value, ref valueType) == AKRESULT.AK_Success;
		}

		public static bool SetState(string stateGroupName, string stateName)
		{
			if (!string.IsNullOrEmpty(stateGroupName) && !string.IsNullOrEmpty(stateName))
			{
				return AkSoundEngine.SetState(stateGroupName, stateName) == AKRESULT.AK_Success;
			}

			return false;
		}

		public static bool SetSwitch(string switchGroupName, string switchName, GameObject gameObjectId)
		{
			if (!string.IsNullOrEmpty(switchGroupName) && !string.IsNullOrEmpty(switchName))
			{
				return AkSoundEngine.SetSwitch(switchGroupName, switchName, gameObjectId) == AKRESULT.AK_Success;
			}

			return false;
		}

		public static bool SetGameParameter(string paramName, float value, int msec)
		{
			if (string.IsNullOrEmpty(paramName))
			{
				return false;
			}

			return AkSoundEngine.SetRTPCValue(paramName, value, null, msec) == AKRESULT.AK_Success;
		}

		public static bool SetGameParameter(string paramName, float value, GameObject gameObjectId, int msec)
		{
			if (string.IsNullOrEmpty(paramName))
			{
				return false;
			}

			return AkSoundEngine.SetRTPCValue(paramName, value, gameObjectId, msec) == AKRESULT.AK_Success;
		}

		public static bool ResetGameParameter(string paramName, int msec)
		{
			if (string.IsNullOrEmpty(paramName))
			{
				return false;
			}

			return AkSoundEngine.ResetRTPCValue(paramName, null, msec) == AKRESULT.AK_Success;
		}

		public static void SetAudioListenerPosistion(Vector3 listenerPos)
		{
			GameObject exists = GetAudioListenerObject();
			if (exists)
			{
				exists.transform.position = listenerPos;
			}
		}

		public static void SetAudioListenerRotation(Quaternion listenerRot)
		{
			GameObject exists = GetAudioListenerObject();
			if (exists)
			{
				exists.transform.rotation = listenerRot;
			}
		}

		public SoundWwise()
		{
		}

		static SoundWwise()
		{
			WwiseGlobalObjectName = "WwiseGlobalObject";
			AudioListenerObjectName = "AudioListenerObject";
			s_WwiseGlobalObject = null;
			s_audioListenerObject = null;
		}
	}
}
