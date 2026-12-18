// Signature-only stub generated from the decomp. Bodies are not part of the viewer path.
using System;
using UnityEngine;

namespace AK.Wwise
{
	[Serializable]
	public abstract class BaseType
	{
		[SerializeField]
		[HideInInspector]
		private int idInternal;
		[HideInInspector]
		[SerializeField]
		private byte[] valueGuidInternal;
		public abstract WwiseObjectReference ObjectReference { get; set; }
		public abstract WwiseObjectType WwiseObjectType { get; }
		public override string ToString()
{throw null;}
		protected BaseType()
{}	}
}
