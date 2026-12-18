#if UNITY_EDITOR
// Viewer adaptation of Combat.RuntimeEditorPrefs (empty in the shipped build). Backed by PlayerPrefs so the
// per-character slider values of CharacterConfig persist between viewer runs.
#endif
namespace Combat
{
	internal static class RuntimeEditorPrefs
	{
#if UNITY_EDITOR
		private static string Key(string key, int suffix)
		{
			return suffix == int.MinValue ? "Iron19." + key : "Iron19." + key + "." + suffix;
		}

#endif
#if UNITY_EDITOR
#else
#endif

		public static void SetFloat(string key, float value, int suffix = int.MinValue)
		{
#if UNITY_EDITOR
			UnityEngine.PlayerPrefs.SetFloat(Key(key, suffix), value);
#endif
		}
	}
}
