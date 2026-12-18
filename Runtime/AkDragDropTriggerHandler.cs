// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using AK.Wwise;
using UnityEngine;

[ExecuteInEditMode]
public abstract class AkDragDropTriggerHandler : AkTriggerHandler
{
	protected abstract BaseType WwiseType { get; }

	protected override void Awake()
{}
	protected override void Start()
{}
	protected override void OnDestroy()
{}
	protected AkDragDropTriggerHandler()
{}}
