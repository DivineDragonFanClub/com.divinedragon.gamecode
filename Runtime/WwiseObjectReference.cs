// Signature-only stub generated from the decomp. Bodies are not part of the viewer path.
using System;
using UnityEngine;

public abstract class WwiseObjectReference : ScriptableObject
{
	[AkShowOnly]
	[SerializeField]
	private string objectName;
	[AkShowOnly]
	[SerializeField]
	private uint id;
	[SerializeField]
	[AkShowOnly]
	private string guid;

	public abstract WwiseObjectType WwiseObjectType { get; }

	protected WwiseObjectReference()
{}}
