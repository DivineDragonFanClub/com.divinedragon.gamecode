using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace App
{
	public class ResourceObject : MonoBehaviour
	{
		public delegate void Callback(GameObject go);
		public delegate IEnumerator Coroutine(GameObject go);
		private enum Sequence
		{
			Start,
			Tick,
			End
		}

		[Flags]
		private enum Flags
		{
			DoneStart = 1,
			DoneEnd = 2,
			Endless = 4,
			Binding = 8,
			CanSkip = 0x10
		}

		private ResourceGameObject m_Handle;
		private Callback m_StartCallback;
		private Callback m_TickCallback;
		private Callback m_EndCallback;
		private Coroutine m_Coroutine;
		private ProcInst m_BindProc;
		private BindHolder m_BindHolder;
		private Sequence m_Sequence;
		private Flags m_Flags;
		private float m_DelayTime;
		private float m_BindTime;
		private float m_LifeTime;
		private string m_SoundLabel;
		private void Update()
		{
			while (Tick())
			{
			}
		}

		private void OnDestroy()
		{
			Release();
		}

		private void Create()
		{
			GameObject go = m_Handle.Instantiate(base.gameObject);
			if ((m_Flags & Flags.Endless) == 0)
			{
				Ut.SetOneShotParticle(go);
			}

			if ((m_Flags & Flags.DoneStart) == 0)
			{
				if (m_StartCallback != null)
				{
					m_StartCallback(base.gameObject);
				}

				m_Flags |= Flags.DoneStart;
				if (m_Coroutine != null)
				{
					StartCoroutine(m_Coroutine(base.gameObject));
				}
			}
		}

		private void Release()
		{
			bool binding;
			if ((m_Flags & (Flags.DoneStart | Flags.DoneEnd)) == Flags.DoneStart)
			{
				if (m_EndCallback != null)
				{
					m_EndCallback(base.gameObject);
				}

				m_Flags |= Flags.DoneEnd;
				binding = (m_Flags & Flags.Binding) != 0;
			}
			else
			{
				binding = (m_Flags & Flags.Binding) != 0;
			}

			if (!binding)
			{
				m_Handle.Release();
				return;
			}

			if (m_BindProc != null)
			{
				m_BindProc.Unbind();
				m_BindProc = null;
			}

			if (m_BindHolder != null)
			{
				m_BindHolder.Unbind();
				m_BindHolder = null;
			}

			m_Flags &= ~Flags.Binding;
			m_Handle.Release();
		}

		private bool Tick()
		{
			switch (m_Sequence)
			{
				case Sequence.End:
					Release();
					Destroy();
					break;
				case Sequence.Tick:
					if (IsTerminated())
					{
						m_Sequence = Sequence.End;
						return true;
					}

					TickBind();
					if (m_TickCallback != null)
					{
						m_TickCallback(base.gameObject);
					}

					break;
				case Sequence.Start:
					if (m_DelayTime <= 0f)
					{
						if (!m_Handle.IsLoading())
						{
							if (!string.IsNullOrEmpty(m_SoundLabel) && !Fade.IsFadeOut())
							{
								GameSound.PostEvent(m_SoundLabel, base.gameObject);
							}

							Create();
							m_Sequence = Sequence.Tick;
							return true;
						}
					}
					else
					{
						m_DelayTime = Mathf.Max(m_DelayTime - GameTime.DeltaTime, 0f);
						if ((m_Flags & (Flags.Endless | Flags.CanSkip)) == Flags.CanSkip && GameSkip.IsBlackOut())
						{
							m_Sequence = Sequence.End;
							return false;
						}
					}

					break;
			}

			return false;
		}

		private void TickBind()
		{
			if ((m_Flags & Flags.Binding) != 0 && 0f <= m_BindTime)
			{
				m_BindTime = Mathf.Max(m_BindTime - GameTime.DeltaTime, 0f);
				if (m_BindTime == 0f && (m_Flags & Flags.Binding) != 0)
				{
					if (m_BindProc != null)
					{
						m_BindProc.Unbind();
						m_BindProc = null;
					}

					if (m_BindHolder != null)
					{
						m_BindHolder.Unbind();
						m_BindHolder = null;
					}

					m_Flags &= ~Flags.Binding;
				}
			}
		}

		private bool IsTerminated()
		{
			if ((m_Flags & Flags.Endless) == 0)
			{
				if (base.transform.childCount == 0 || GameSkip.IsBlackOut())
				{
					return true;
				}

				if (0f < m_LifeTime)
				{
					m_LifeTime = Mathf.Max(m_LifeTime - GameTime.DeltaTime, 0f);
					if (m_LifeTime == 0f)
					{
						return true;
					}
				}
			}

			return false;
		}

		public void LoadAsync<T>(string path)
			where T : UnityEngine.Object
		{
			m_Handle.LoadAsync<T>(path);
		}

		public ResourceObject SetStartCallback(Callback callback)
		{
			m_StartCallback = callback;
			return this;
		}

		public ResourceObject SetPosition(Vector3 position)
		{
			base.transform.localPosition = position;
			return this;
		}

		public ResourceObject SetRotation(Quaternion rotation)
		{
			base.transform.localRotation = rotation;
			return this;
		}

		public ResourceObject SetSound(string soundLabel)
		{
			m_SoundLabel = soundLabel;
			return this;
		}

		public ResourceObject SetEndless(bool enable)
		{
			if (enable)
			{
				m_Flags |= Flags.Endless;
			}
			else
			{
				m_Flags &= ~Flags.Endless;
			}

			return this;
		}

		public ResourceObject SetCanSkip(bool enable)
		{
			if (enable)
			{
				m_Flags |= Flags.CanSkip;
			}
			else
			{
				m_Flags &= ~Flags.CanSkip;
			}

			return this;
		}

		public ResourceObject SetLife(float time)
		{
			m_LifeTime = time;
			return this;
		}

		public void Destroy()
		{
			if ((m_Flags & Flags.Endless) != 0)
			{
				if (base.transform.childCount > 0)
				{
					List<GameObject> children = new List<GameObject>();
					if (base.transform.childCount > 0)
					{
						int i = 0;
						do
						{
							children.Add(base.transform.GetChild(i).gameObject);
							i++;
						}
						while (i < base.transform.childCount);
					}

					foreach (GameObject child in children)
					{
						UnityEngine.Object.Destroy(child);
					}
				}

				if (base.transform.childCount > 0)
				{
					m_Flags &= ~Flags.Endless;
					return;
				}
			}

			UnityEngine.Object.Destroy(base.gameObject);
		}

		public ResourceObject SetDelayTime(float time)
		{
			m_DelayTime = time;
			return this;
		}

		public ResourceObject TryBind(BindHolder binder, float time)
		{
			if (time != 0f && m_BindHolder == null && binder != null)
			{
				m_BindHolder = binder;
				m_BindTime = time;
				m_BindHolder.Bind();
				m_Flags |= Flags.Binding;
			}

			return this;
		}

		private static ResourceObject CreateObjectImpl(Transform parent, string name, ProcInst super)
		{
			GameObject gameObject = new GameObject(name, typeof(ResourceObject));
			if (parent != null)
			{
				gameObject.transform.SetParent(parent, false);
			}

			ResourceObject resourceObject = gameObject.GetComponent<ResourceObject>();
			if (resourceObject != null)
			{
				if (super != null && resourceObject.m_BindProc == null)
				{
					resourceObject.m_BindProc = super;
					resourceObject.m_BindTime = -1f;
					resourceObject.m_BindProc.Bind();
					resourceObject.m_Flags |= Flags.Binding;
				}
			}

			return resourceObject;
		}

		public static ResourceObject CreateAsync(string path, GameObject parent, [Optional] ProcInst super)
		{
			Transform parentTransform;
			if (parent != null)
			{
				parentTransform = parent.transform;
			}
			else
			{
				parentTransform = null;
				super = null;
			}

			return CreateAsync(path, parentTransform, super);
		}

		public static ResourceObject CreateAsync(string path, Transform parent, [Optional] ProcInst super)
		{
			string name = System.IO.Path.GetFileNameWithoutExtension(path);
			ResourceObject resourceObject = CreateObjectImpl(parent, name, super);
			if (resourceObject != null)
			{
				resourceObject.LoadAsync<GameObject>(path);
			}

			return resourceObject;
		}

		public static implicit operator GameObject(ResourceObject res)
		{
			if (res != null)
			{
				return res.gameObject;
			}

			return null;
		}

		public ResourceObject()
		{
			m_Handle = new ResourceGameObject();
		}
	}
}
