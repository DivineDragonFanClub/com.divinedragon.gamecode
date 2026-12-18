using System;
using System.Collections.Generic;
using Combat;
using UnityEngine;

namespace App
{
	public class SoundSystem
	{
		public interface ISoundLoad
		{
			void Load(string name);
			void LoadAsync(string name);
			bool IsLoading();
			bool IsLoading(string name);
			bool IsLoaded(string name);
			void Unload(string name);
			void UnloadAll();
			void ReloadBySetLanguage(Language.Voices language);
			bool PrepareEvent(string eventName);
			bool PrepareEvent(string[] eventNameArray);
			bool PrepareEventAsync(string eventName, out ResultSoundLoad resultSoundLoad);
			bool PrepareEventAsync(string[] eventNameArray, out ResultSoundLoad resultSoundLoad);
			void UnprepareEvent(string eventNameArray);
			void UnprepareEvent(string[] eventNameArray);
			bool PrepareSwitch(string switchGroupName, string switchName);
			bool PrepareSwitch(string switchGroupName, string[] switchNameArray);
			bool PrepareSwitchAsync(string switchGroupName, string switchName, out ResultSoundLoad resultSoundLoad);
			bool PrepareSwitchAsync(string switchGroupName, string[] switchNameArray, out ResultSoundLoad resultSoundLoad);
			void UnprepareSwitch(string switchGroupName, string switchNameArray);
			void UnprepareSwitch(string switchGroupName, string[] switchNameArray);
			void ClearPrepare();
		}

		public interface ISoundParam
		{
			float GetMasterBgmVolume();
			float GetMasterSeVolume();
			float GetMasterEnvVolume();
			float GetMasterVoiceVolume();
			void SetMasterBgmVolume(float vol, int fadeMsec);
			void SetMasterSeVolume(float vol, int fadeMsec);
			void SetMasterEnvVolume(float vol, int fadeMsec);
			void SetMasterVoiceVolume(float vol, int fadeMsec);
			void ResetMasterBgmVolume(int fadeMsec);
			void ResetMasterSeVolume(int fadeMsec);
			void ResetMasterEnvVolume(int fadeMsec);
			void ResetMasterVoiceVolume(int fadeMsec);
			float GetConfigBgmVolume();
			float GetConfigSeVolume();
			float GetConfigEnvVolume();
			float GetConfigVoiceVolume();
			void SetConfigBgmVolume(float vol, int fadeMsec);
			void SetConfigSeVolume(float vol, int fadeMsec);
			void SetConfigEnvVolume(float vol, int fadeMsec);
			void SetConfigVoiceVolume(float vol, int fadeMsec);
			void SetVolume(float vol, GameObject gameObject);
			bool GetValue(string valueName, bool isGlobal, out uint value);
			bool GetValue(string valueName, GameObject gameObject, bool isGlobal, out uint value);
			bool GetValue(string valueName, out float value);
			bool GetValue(string valueName, GameObject gameObject, out float value);
			bool SetValue(string valueName, bool isGlobal, string value);
			bool SetValue(string valueName, bool isGlobal, uint value);
			bool SetValue(string valueName, bool isGlobal, string value, GameObject gameObject);
			bool SetValue(string valueName, bool isGlobal, uint value, GameObject gameObject);
			bool SetValue(string valueName, float value);
			bool SetValue(string valueName, float value, GameObject gameObject);
			bool SetPosition(Vector3 pos, Vector3 foward, Vector3 up, GameObject gameObject);
			GameObject GetAudioListenerObject();
			Vector3 GetAudioListenerPosistion();
			Quaternion GetAudioListenerRotation();
			void SetAudioListenerPosition(Vector3 listenerPos);
			void SetAudioListenerRotation(Quaternion listenerRot);
		}

		public interface ISoundPlay
		{
			GameObject PopTemporaryGameObject();
			bool IsEventLoaded(string eventName);
			SoundHandle PostEvent(string name, bool isGetPosition);
			SoundHandle PostEvent(string name, GameObject gameObject, bool isGetPosition);
			SoundHandle PostEventWithTemporaryGameObject(string name, GameObject temporaryGameObject, bool isGetPosition);
			void PostEventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo);
			void StopSoundOnEvent(string eventName, int fadeMsec);
			void StopSoundOnEvent(string eventName, int fadeMsec, GameObject gameObject);
			void PauseSoundOnEvent(string eventName, int fadeMsec);
			void PauseSoundOnEvent(string eventName, int fadeMsec, GameObject gameObject);
			void ResumeSoundOnEvent(string eventName, int fadeMsec);
			void ResumeSoundOnEvent(string eventName, int fadeMsec, GameObject gameObject);
			void StopByPlayingId(uint playingId, int fadeMsec);
			int GetPlayPosition(uint playingId, int positionOffset);
		}

		public class SoundHandle
		{
			public SoundHandle()
			{
				SoundHandleCount++;
			}

			public virtual GameObject GetGameObject()
			{
				return null;
			}

			public virtual string GetEventName()
			{
				return null;
			}

			public virtual uint GetEventId()
			{
				return 0;
			}

			public virtual uint GetPlayingId()
			{
				return 0;
			}

			public virtual bool IsEnable()
			{
				return false;
			}

			public virtual bool IsPlaying()
			{
				return false;
			}

			public virtual Character GetCharacter()
			{
				return null;
			}

			public virtual EventCharacterMouthController GetEventCharacterMouthController()
			{
				return null;
			}

			public virtual string GetLipSyncDataFileName()
			{
				return null;
			}

			public virtual void SetCharacter(Character character)
			{
				return;
			}

			public virtual void SetEventCharacterMouthController(EventCharacterMouthController eventCharacterMouthController)
			{
				return;
			}

			public virtual void Stop(int fadeMsec)
			{
				return;
			}

			public virtual void Pause(int fadeMsec)
			{
				return;
			}
		}

		public class LipSyncData
		{
		}

		public class LipSyncDataFile
		{
			private const int LoadDirectoryMax = 5;
			private bool m_isExpandFileData;
			private List<LipSyncData> m_lipSyncDataList;
			private RawFileHandle[] m_rawFileHandle;
			private static string GetLipSyncFilePath(string fileName, int patchIndex = -1)
			{
				string voice = Language.GetVoice() != 0 ? "EN" : "JP";
				string relativePath = GetLipSyncFileRelativePath(fileName);
				if (relativePath == null)
				{
					return null;
				}

				string.Concat(new string[] { "LipSync/", voice, "/", relativePath, "/", fileName });
				string path;
				if ((uint)patchIndex < 4u)
				{
					path = string.Format("Patch/Patch{0}/LipSync/{1}/{2}/{3}", patchIndex, voice, relativePath, fileName);
				}
				else
				{
					path = string.Concat(new string[] { "LipSync/", voice, "/", relativePath, "/", fileName });
				}

				return path + ".bin";
			}

			private static string GetLipSyncFileRelativePath(string fileName)
			{
				if (!fileName.StartsWith("V_"))
				{
					return null;
				}

				string name = fileName.Substring("V_".Length);
				string prefix;
				string folder;
				if (name.StartsWith("Reliance/"))
				{
					name = name.Substring("Reliance/".Length);
					int index = name.IndexOf('_');
					if (index < 1)
					{
						return null;
					}

					folder = name.Substring(0, index);
					prefix = "Reliance/";
				}
				else if (name.StartsWith("GodReliance/"))
				{
					name = name.Substring("GodReliance/".Length);
					int index = name.IndexOf('_');
					if (index < 1)
					{
						return null;
					}

					folder = name.Substring(0, index);
					prefix = "GodReliance/";
				}
				else
				{
					int index = name.IndexOf('_');
					if (index < 1)
					{
						return null;
					}

					return name.Substring(0, index);
				}

				return string.Concat(prefix, folder);
			}

			public LipSyncDataFile()
			{
				m_rawFileHandle[0] = new RawFileHandle();
				m_rawFileHandle[1] = new RawFileHandle();
				m_rawFileHandle[2] = new RawFileHandle();
				m_rawFileHandle[3] = new RawFileHandle();
				m_rawFileHandle[4] = new RawFileHandle();
			}

			public void LoadAsync(string fileName)
			{
				string path = GetLipSyncFilePath(fileName, -1);
				FileHandle<FileData> handle = m_rawFileHandle[0];
				handle.LoadAsync(path);
				path = GetLipSyncFilePath(fileName, 0);
				handle = m_rawFileHandle[1];
				handle.LoadAsync(path);
				path = GetLipSyncFilePath(fileName, 1);
				handle = m_rawFileHandle[2];
				handle.LoadAsync(path);
				path = GetLipSyncFilePath(fileName, 2);
				handle = m_rawFileHandle[3];
				handle.LoadAsync(path);
				path = GetLipSyncFilePath(fileName, 3);
				handle = m_rawFileHandle[4];
				handle.LoadAsync(path);
			}

			public void Unload()
			{
				m_lipSyncDataList.Clear();
			}
		}

		public class ResultSoundLoad
		{
			public enum Status
			{
				Load,
				Success,
				Fault
			}

			private Status m_status;
			public ResultSoundLoad()
			{
			}

			public void SetStatus(Status status)
			{
				m_status = status;
			}

			public bool IsLoading()
			{
				return m_status == Status.Load;
			}

			public bool IsLoadFault()
			{
				return m_status == Status.Fault;
			}

			public static void LoadAsyncCallback(uint bankID, IntPtr pInMemoryBankPtr, AKRESULT loadResult, object cookie)
			{
				ResultSoundLoad result = (ResultSoundLoad)cookie;
				result.m_status = loadResult == AKRESULT.AK_Success ? Status.Success : Status.Fault;
			}
		}

		public class ResultSoundLoadList
		{
			private List<ResultSoundLoad> m_resultList;
			public ResultSoundLoadList()
			{
				m_resultList = new List<ResultSoundLoad>();
			}

			public void Add(ResultSoundLoad result)
			{
				m_resultList.Add(result);
			}

			public bool IsLoading()
			{
				foreach (ResultSoundLoad result in m_resultList)
				{
					if (result.IsLoading())
					{
						return true;
					}
				}

				return false;
			}

			public bool IsLoadSuccess()
			{
				if (IsLoading())
				{
					return false;
				}

				foreach (ResultSoundLoad result in m_resultList)
				{
					if (result.IsLoadFault())
					{
						return false;
					}
				}

				return true;
			}
		}

		public static int SoundHandleCount;
		public SoundSystem()
		{
		}
	}
}
