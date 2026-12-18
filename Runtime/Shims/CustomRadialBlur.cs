// Stand-in for the game's custom URP volume component (Unity.RenderPipelines.Universal.Runtime, namespace
// UnityEngine.Rendering.Universal.Custom, TypeDefIndex 5434). Same serialized fields and defaults as the
// shipped .ctor (ghidra 0x2A4D860) so ripped volume profiles keep their values. Nothing renders it in stock URP.
using System;

namespace UnityEngine.Rendering.Universal.Custom
{
	[Serializable]
	[VolumeComponentMenu("Custom/RadialBlur")]
	public sealed class CustomRadialBlur : VolumeComponent, IPostProcessComponent
	{
		public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);
		public ClampedFloatParameter centerU = new ClampedFloatParameter(0.5f, 0f, 1f);
		public ClampedFloatParameter centerV = new ClampedFloatParameter(0.5f, 0f, 1f);
		public ClampedFloatParameter beginAlpha = new ClampedFloatParameter(1f, 0f, 1f);
		public ClampedFloatParameter endAlpha = new ClampedFloatParameter(0f, 0f, 1f);
		public ClampedIntParameter sampleCount = new ClampedIntParameter(4, 2, 16);

		public bool IsActive()
		{
			return intensity.value > 0f;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
