// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System.Collections.Generic;
using UnityEngine;

public class AkAmbient : AkEvent
{
	public static Dictionary<uint, AkMultiPosEvent> multiPosEventTree ;
	public AkMultiPositionType MultiPositionType;
	public MultiPositionTypeLabel multiPositionTypeLabel;
	public AkAmbientLargeModePositioner[] LargeModePositions;
	private static uint EmitterPosCountMax ;
	private Vector3[] EmitterPosArray;
	private Vector3[] EmitterFowardArray;
	private Vector3[] EmitterUpArray;
	private AkPositionArray PositionArray;
	private List<AkAmbientLargeModePositioner> ValidPositionList;
	[HideInInspector]
	[SerializeField]
	public List<Vector3> multiPositionArray;
	public override void OnEnable()
{}
	protected override void Start()
{}
	private void OnDisable()
{}
	public override void HandleEvent(GameObject in_gameObject)
{}
	private void Update()
{}
	public AkAmbient()
{}}
