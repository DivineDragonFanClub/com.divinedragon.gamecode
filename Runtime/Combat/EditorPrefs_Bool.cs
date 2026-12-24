#if UNITY_EDITOR || !UNITY_SWITCH
// Viewer adaptation of Combat.EditorPrefs_Bool. The shipped build returns false and ignores writes (editor-only prefs).
// Backed by PlayerPrefs here so viewer toggles such as the shared debug canvas work and persist.
#endif
namespace Combat
{
	public class EditorPrefs_Bool
	{
		private readonly string key;
		private readonly bool defaultValue;
		public bool Value
		{
			get
			{
#if UNITY_EDITOR || !UNITY_SWITCH
				return UnityEngine.PlayerPrefs.GetInt(key, defaultValue ? 1 : 0) != 0;
#else
				return false;
#endif
			}

			set
			{
#if UNITY_EDITOR || !UNITY_SWITCH
				UnityEngine.PlayerPrefs.SetInt(key, value ? 1 : 0);
#endif
			}
		}

		public EditorPrefs_Bool(string name, bool dv = false)
		{
			key = name;
			defaultValue = dv;
		}
	}
}
