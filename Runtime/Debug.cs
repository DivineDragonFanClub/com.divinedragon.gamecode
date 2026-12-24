// Viewer adaptation of the global Debug class (decomp: Assembly-CSharp/Debug.cs). In the editor everything forwards to
// UnityEngine.Debug; outside it the bodies are the shipped empty stubs (the release game swallows every log).
using System;
using UnityEngine;

public class Debug
{

#if UNITY_EDITOR || !UNITY_SWITCH
	public static void LogWarning(object message) { UnityEngine.Debug.LogWarning(message); }
	public static void Log(object message) { UnityEngine.Debug.Log(message); }
	public static void Log(object message, UnityEngine.Object context) { UnityEngine.Debug.Log(message, context); }
	public static void LogError(object message) { UnityEngine.Debug.LogError(message); }
	public static void LogError(object message, UnityEngine.Object context) { UnityEngine.Debug.LogError(message, context); }
	public static void LogException(Exception exception) { UnityEngine.Debug.LogException(exception); }

#else
#endif
	public Debug() { }
}
