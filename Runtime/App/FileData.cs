using System;

namespace App
{
	public class FileData : FileCommon, IDisposable
	{
		public State m_State;
		public string m_Path;
		public byte[] m_Data;
		public BindHolder m_Refer;

		public int GetSize()
		{
			return (m_Data != null) ? m_Data.Length : 0;
		}

		public void Dispose()
		{
			if (m_State != State.None)
			{
				OnDispose();
				m_Path = null;
				m_Data = null;
				m_State = State.None;
			}
		}

		public FileData()
		{
			m_Refer = new BindHolder();
		}

		public virtual void OnBuild()
		{
		}

		public virtual void OnDispose()
		{
		}
	}
}
