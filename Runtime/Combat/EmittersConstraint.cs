using System;
using System.Collections.Generic;
using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	public abstract class EmittersConstraint : MonoBehaviour
	{
		[Serializable]
		public class Pair
		{
			public ParticleSystem ParticleSystem;
			public Transform AttachTransform;
			public string TargetBoneName;
			public Pair()
			{
			}
		}

		[HideInInspector]
		public List<Pair> m_Pairs;
		private void Start()
		{
		}

		public void Remap(Character CP)
		{
			foreach (Pair pair in m_Pairs)
			{
				if (!string.IsNullOrEmpty(pair.TargetBoneName))
				{
					Transform transform = CP.Joint[pair.TargetBoneName];
					if (transform != null)
					{
						pair.AttachTransform = transform;
					}
				}
			}
		}

		private void LateUpdate()
		{
			if (m_Pairs == null)
			{
				return;
			}

			foreach (Pair pair in m_Pairs)
			{
				if (pair.ParticleSystem != null && pair.AttachTransform != null)
				{
					Transform source = pair.AttachTransform.transform;
					Transform target = pair.ParticleSystem.transform;
					target.position = source.position;
					target.rotation = source.rotation;
					target.localScale = source.localScale;
				}
			}
		}

		protected EmittersConstraint()
		{
			m_Pairs = new List<Pair>();
		}
	}
}
