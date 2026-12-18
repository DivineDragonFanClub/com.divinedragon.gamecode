// No-op stand-in generated from the decomp. The viewer does not use the game's rendering customizations, so members do nothing or return default.
using System;
using UnityEngine;
using UnityEngine.Rendering.Universal.Custom;

namespace App
{
	[ExecuteInEditMode]
	public abstract class MapEnvironment : SingletonMonoBehaviour<MapEnvironment>
	{
		[Serializable]
		public class Param
		{
			public Color color;
			public float start;
			public float end;
			public bool useDefaultShadowPreset;
			public CustomShadowData overrideShadowPresetData;
			public Param()
{}		}

		public Param Bmap;
		public Param Combat;
		private void Start()
{}
		public void SetTransition(float transition)
{}
}
}
