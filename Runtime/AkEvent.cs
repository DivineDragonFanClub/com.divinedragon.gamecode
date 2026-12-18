// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;
using System.Collections.Generic;
using AK.Wwise;
using UnityEngine;

public class AkEvent : AkDragDropTriggerHandler
{
	[Serializable]
	public class CallbackData
	{
		public CallbackFlags Flags;
		public string FunctionName;
		public GameObject GameObject;
		public CallbackData()
{}	}

	public AkActionOnEventType actionOnEventType;
	public AkCurveInterpolation curveInterpolation;
	public bool enableActionOnEvent;
	public AK.Wwise.Event data;
	public bool useCallbacks;
	public List<CallbackData> Callbacks;
	public uint playingId;
	public GameObject soundEmitterObject;
	public float transitionDuration;
	private AkEventCallbackMsg EventCallbackMsg;
	[HideInInspector]
	[SerializeField]
	private int eventIdInternal;
	[SerializeField]
	[HideInInspector]
	private byte[] valueGuidInternal;
	[SerializeField]
	[HideInInspector]
	private AkEventCallbackData m_callbackDataInternal;
	protected override BaseType WwiseType
	{
		get
{return default;}}

	protected override void Start()
{}
	private void Callback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
{}
	public override void HandleEvent(GameObject in_gameObject)
{}
	public AkEvent()
{}}
