using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class UnitInfo : SingletonProcInst<UnitInfo>
	{
		public enum Mode
		{
			Simple,
			Hide,
			ModelOnly,
			Num
		}

		private class Window
		{
			private Stack<Mode> m_ModeStack;
			private Unit m_Unit;
			private GodUnit m_God;
			private int m_UnitX;
			private int m_UnitZ;
			private UnitInfoWindow m_UnitInfoWindowSimple;
			private UnitInfoWindowCharaModel m_UnitInfoWindowCharaModel;
			private bool m_IsVisible;
			private bool m_IsDuplicateRenderTexture;
			private bool m_IsReverse;
			private bool m_IsHideStatus;
			public Window(Stack<Mode> modeStack, Unit unit, bool isDuplicateRenderTexture, bool isReverse, bool isHideStatus)
			{
				m_ModeStack = modeStack;
				m_Unit = unit;
				m_God = null;
				m_IsReverse = isReverse;
				m_IsHideStatus = isHideStatus;
				m_IsDuplicateRenderTexture = isDuplicateRenderTexture;
			}

			public void Destroy()
			{
				m_UnitInfoWindowSimple.Destroy();
				m_UnitInfoWindowCharaModel.Destroy();
			}
		}

		private const int InvalidUnitXZ = int.MinValue;
		public const float c_TransitionDuration = 0.4f;
		private Stack<Mode> m_ModeStack;
		private Window[] m_Windows;
		private static bool m_bUpdateSight;
		private static GameObject m_LookAtObj;
		private UnitInfo()
		{
			Construct(null, null);
		}

		private void Construct(Unit leftUnit, Unit rightUnit)
		{
			m_ModeStack = new Stack<Mode>(16);
			m_ModeStack.Push(Mode.Hide);
			m_Windows = new Window[2];
			m_Windows[0] = new Window(m_ModeStack, leftUnit, false, false, false);
			m_Windows[1] = new Window(m_ModeStack, rightUnit, true, true, true);
		}

		protected override void OnDispose()
		{
			if (m_LookAtObj)
			{
				UnityEngine.Object.Destroy(m_LookAtObj);
			}

			foreach (Window window in m_Windows)
			{
				window.Destroy();
			}

			base.OnDispose();
		}
	}
}
