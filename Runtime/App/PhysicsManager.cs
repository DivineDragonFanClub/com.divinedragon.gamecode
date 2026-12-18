using System;
using UnityEngine;

namespace App
{
	public class PhysicsManager
	{
		public struct Scope : IDisposable
		{
			private bool m_Enable;
			public Scope(bool enable)
			{
				m_Enable = IsEnable();
				SetEnable(enable);
			}

			public void Dispose()
			{
				SetEnable(m_Enable);
			}
		}

		public static void SetEnable(bool enable)
		{
			Physics.autoSimulation = enable;
		}

		public static bool IsEnable()
		{
			return Physics.autoSimulation;
		}

		public PhysicsManager()
		{
		}
	}
}
