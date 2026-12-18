using UnityEngine;

namespace App
{
	[DisallowMultipleComponent]
	public class UnitSignal : MonoBehaviour
	{
		public delegate void Func(UnitSignal signal);
		private UnitModel m_Model;
		private Func m_HitCallback;
		private Func m_ShootCallback;
		private Func m_AvoidCallback;
		private object m_Arg;
		public UnitSignal SetModel(UnitModel model)
		{
			m_Model = model;
			return this;
		}

		public UnitSignal()
		{
		}
	}
}
