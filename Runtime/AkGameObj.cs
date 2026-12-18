// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class AkGameObj : MonoBehaviour
{
	[SerializeField]
	private AkGameObjListenerList m_listeners;
	public bool isEnvironmentAware;
	[SerializeField]
	private bool isStaticObject;
	private Collider m_Collider;
	private AkGameObjEnvironmentData m_envData;
	private AkGameObjPositionData m_posData;
	public AkGameObjPositionOffsetData m_positionOffsetData;
	private bool isRegistered;
	[SerializeField]
	[HideInInspector]
	private AkGameObjPosOffsetData m_posOffsetData;
	private const int AK_NUM_LISTENERS = 8;
	[HideInInspector]
	[SerializeField]
	private int listenerMask;
	private void Awake()
{}
	private void OnEnable()
{}
	private void OnDestroy()
{}
	private void Update()
{}
	private void OnTriggerEnter(Collider other)
{}
	private void OnTriggerExit(Collider other)
{}
	public AkGameObj()
{}}
