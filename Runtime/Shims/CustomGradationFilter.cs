// Placeholder for the game's custom URP volume component (dump.cs TypeDefIndex 5431). Field names and types as
// shipped so ripped volume profiles keep their values. Defaults copied from the shipped .ctor (ghidra 0x2A4B840).
// Nothing renders it in stock URP.
using System;

namespace UnityEngine.Rendering.Universal.Custom
{
	[Serializable]
	[VolumeComponentMenu("Custom/GradationFilter")]
	public sealed class CustomGradationFilter : VolumeComponent, IPostProcessComponent
	{
		public ColorParameter color = new ColorParameter(Color.white, false, false, true);
		public ClampedFloatParameter alpha = new ClampedFloatParameter(0f, 0f, 1f);
		public Vector2Parameter vignetteCenter = new Vector2Parameter(new Vector2(0.5f, 0.5f));
		public ClampedFloatParameter vignetteIntensity = new ClampedFloatParameter(0f, 0f, 1f);
		public ClampedFloatParameter vignetteSmoothness = new ClampedFloatParameter(0.2f, 0.01f, 1f);

		public bool IsActive()
		{
			return alpha.value > 0f;
		}

		public bool IsTileCompatible()
		{
			return false;
		}
	}
}
