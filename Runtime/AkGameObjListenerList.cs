// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AkGameObjListenerList : AkAudioListener.BaseListenerList
{
	[NonSerialized]
	private AkGameObj akGameObj;
	[SerializeField]
	public List<AkAudioListener> initialListenerList;
	[SerializeField]
	public bool useDefaultListeners;
	public AkGameObjListenerList()
{}}
