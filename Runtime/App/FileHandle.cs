using System;

namespace App
{
	public class FileHandle<T> : FileCommon, IDisposable where T : FileData, new()
	{
		private FileData m_Data;
		public bool Load(string path)
		{
			Unload();
			lock (s_LockObject)
			{
				string fullPath = GetFullPath(path);
				FileData value;
				if (!s_Dictionary.TryGetValue(fullPath, out value))
				{
					value = new T();
					m_Data = value;
					m_Data.m_Path = fullPath;
					m_Data.m_Data = ReadAllBytes(fullPath);
					m_Data.m_State = State.Done;
					m_Data.OnBuild();
					s_Dictionary.Add(fullPath, m_Data);
				}
				else
				{
					m_Data = value;
				}

				m_Data.m_Refer.Bind();
				return m_Data.m_Data != null;
			}
		}

		public void LoadAsync(string path)
		{
			Unload();
			lock (s_LockObject)
			{
				string fullPath = GetFullPath(path);
				FileData value;
				if (!s_Dictionary.TryGetValue(fullPath, out value))
				{
					value = new T();
					m_Data = value;
					m_Data.m_Path = fullPath;
					m_Data.m_Data = null;
					m_Data.m_State = State.Async;
					s_PreAsyncList.Add(m_Data);
					s_Dictionary.Add(fullPath, m_Data);
				}
				else
				{
					m_Data = value;
				}

				m_Data.m_Refer.Bind();
			}
		}

		public void Unload()
		{
			lock (s_LockObject)
			{
				if (m_Data != null)
				{
					if (m_Data.m_Refer.Unbind())
					{
						s_Dictionary.Remove(m_Data.m_Path);
						m_Data.Dispose();
					}

					m_Data = null;
				}
			}
		}

		public byte[] GetData()
		{
			lock (s_LockObject)
			{
				if (m_Data == null)
				{
					return null;
				}

				return m_Data.m_Data;
			}
		}

		public int GetSize()
		{
			lock (s_LockObject)
			{
				if (m_Data == null)
				{
					return 0;
				}

				return m_Data.GetSize();
			}
		}

		public void Dispose()
		{
			Unload();
		}

		public FileHandle()
		{
		}
	}
}
