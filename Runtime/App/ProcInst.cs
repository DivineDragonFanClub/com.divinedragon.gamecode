using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace App
{
	public class ProcInst
	{
		[Flags]
		private enum State
		{
			Dead = 1,
			ParentBind = 2,
			Executed = 4,
			Continue = 8,
			Yield = 0x10
		}

		private ProcDesc[] m_Descs;
		private int m_DescIndex;
		private string m_Name;
		private int m_HashCode;
		private ProcInst m_Super;
		private ProcInst m_Child;
		private ProcInst m_Prev;
		private ProcInst m_Next;
		private ProcVoidMethod m_Persistent;
		private State m_State;
		private int m_Suspend;
		private float m_WaitTime;
		private float m_TickTime;
		private RawValueStack m_Stack;

		public string Name
		{
			get
			{
				return m_Name;
			}
		}

		public int DescIndex
		{
			get
			{
				return m_DescIndex;
			}
		}

		protected virtual bool CanWaitSkip
		{
			get
			{
				return false;
			}
		}

		public ProcInst()
		{
		}

		private ProcDesc[] GetNoDesc()
		{
			ProcDesc[] descs = new ProcDesc[2];
			descs[0] = new ProcDescMTick(OnTick);
			descs[1] = new ProcDescEnd();
			return descs;
		}

		public ProcInst CreateNoDesc(ProcInst super)
		{
			return CreateInternal(super, GetNoDesc(), null, false);
		}

		public ProcInst CreateBindNoDesc(ProcInst super)
		{
			return CreateInternal(super, GetNoDesc(), null, true);
		}

		public ProcInst Create(ProcInst super, ProcDesc[] descs, [Optional] string name)
		{
			return CreateInternal(super, descs, name, false);
		}

		public ProcInst CreateRoot(string name)
		{
			ProcDesc[] descs = new ProcDesc[2];
			descs[0] = new ProcDescMTick(OnTick);
			descs[1] = new ProcDescEnd();
			return CreateInternal(descs, name);
		}

		public void RecursiveTick()
		{
			ProcInst inst = this;
			while (inst.m_Descs != null)
			{
				if (inst.m_Next != null)
				{
					inst.m_Next.RecursiveTick();
				}

				if ((inst.m_State & State.Executed) == 0)
				{
					inst.m_State |= State.Executed;
					inst.OnStart();
				}

				if ((inst.m_State & State.Dead) == 0)
				{
					while (inst.m_Suspend == 0)
					{
						if ((inst.m_State & State.Yield) != 0)
						{
							inst.m_State &= ~State.Yield;
							break;
						}

						if (0f < inst.m_WaitTime)
						{
							inst.m_WaitTime -= GameTime.DeltaTime;
							if (inst.CanWaitSkip)
							{
								if (GameConfig.IsFast())
								{
									inst.m_WaitTime -= GameTime.DeltaTime;
								}

								if (GameSkip.IsBlackOut())
								{
									inst.m_WaitTime = 0f;
									break;
								}
							}

							if (inst.m_WaitTime <= 0f)
							{
								inst.m_WaitTime = 0f;
							}

							break;
						}

						inst.m_State &= ~State.Continue;
						inst.m_TickTime += GameTime.DeltaTime;
						ProcDesc desc = inst.m_Descs[inst.m_DescIndex];
						bool exit = false;
						switch (desc.Execute(inst))
						{
							default:
								if ((inst.m_State & State.Dead) == 0)
								{
									inst.MarkingDeath(true);
								}

								exit = true;
								break;
							case ProcDesc.Result.Keep:
							case ProcDesc.Result.CalledNext:
								exit = true;
								break;
							case ProcDesc.Result.Next:
								inst.m_DescIndex++;
								inst.m_TickTime = 0f;
								exit = true;
								break;
							case ProcDesc.Result.NextImm:
								inst.m_DescIndex++;
								inst.m_TickTime = 0f;
								break;
							case ProcDesc.Result.CalledNextImm:
								break;
							case ProcDesc.Result.Jump:
								inst.Jump(desc.Label);
								break;
							case ProcDesc.Result.Push:
								inst.PushJump(desc.Label);
								break;
							case ProcDesc.Result.Pop:
								inst.PopJump();
								break;
						}

						if (exit || (inst.m_State & State.Dead) != 0)
						{
							break;
						}
					}
				}

				if ((inst.m_State & State.Dead) != 0)
				{
					return;
				}

				inst = inst.m_Child;
				if (inst == null)
				{
					return;
				}
			}
		}

		public void RecursivePersistentTask()
		{
			ProcInst inst = this;
			do
			{
				if (inst.m_Next != null)
				{
					inst.m_Next.RecursivePersistentTask();
				}

				if ((inst.m_State & State.Dead) != 0)
				{
					return;
				}

				if ((inst.m_State & State.Executed) != 0 && inst.m_Persistent != null)
				{
					inst.m_Persistent();
				}

				inst = inst.m_Child;
			}
			while (inst != null);
		}

		public void RecursiveRemove()
		{
			if (m_Next != null)
			{
				m_Next.RecursiveRemove();
			}

			if (m_Child != null)
			{
				m_Child.RecursiveRemove();
			}

			if ((m_State & State.Dead) != 0)
			{
				Disconnect();
			}
		}

		public ProcInst GetChild()
		{
			return m_Child;
		}

		public bool IsDead()
		{
			return (m_State & State.Dead) != 0;
		}

		public bool IsContinueExecute()
		{
			return (m_State & State.Continue) != 0;
		}

		public void Delete()
		{
			if ((m_State & State.Dead) == 0)
			{
				MarkingDeath(true);
			}
		}

		public void NextImm()
		{
			if (m_Descs != null && m_Descs[m_DescIndex].DescType != ProcDesc.Type.End)
			{
				m_DescIndex++;
			}

			m_State |= State.Continue;
		}

		public void Jump(int label)
		{
			for (int i = 0; i < m_Descs.Length; i++)
			{
				ProcDesc desc = m_Descs[i];
				if (desc.DescType == ProcDesc.Type.Label && desc.Label == label)
				{
					m_DescIndex = i;
					return;
				}
			}
		}

		public void PushJump(int label)
		{
			if (m_Stack == null)
			{
				m_Stack = new RawValueStack(8);
			}

			m_Stack.Push(m_DescIndex);
			Jump(label);
		}

		public void PopJump()
		{
			if (m_Stack != null && m_Stack.Count > 0)
			{
				m_DescIndex = (int)m_Stack.Pop() + 1;
			}
		}

		public ProcInst FindNext(bool isFirst = true)
		{
			ProcInst inst = this;
			while (true)
			{
				ProcInst found = null;
				if (isFirst)
				{
					found = inst.m_Child;
				}

				if (found == null)
				{
					found = inst.m_Next;
					if (found == null)
					{
						inst = inst.m_Super;
						isFirst = false;
						if (inst == null)
						{
							return null;
						}

						continue;
					}
				}

				inst = found;
				isFirst = true;
				if ((inst.m_State & State.Dead) == 0)
				{
					return inst;
				}
			}
		}

		private ProcInst CreateInternal(ProcInst super, ProcDesc[] descs, string name, bool isBind)
		{
			if (name == null)
			{
				name = GetType().FullName;
			}

			Connect(super);
			CreateInternal(descs, name);
			if (isBind)
			{
				m_State |= State.ParentBind;
				if (m_Super.m_Suspend == 0)
				{
					m_Super.OnBind();
				}

				m_Super.m_Suspend++;
			}

			return this;
		}

		private ProcInst CreateInternal(ProcDesc[] descs, string name)
		{
			m_Name = name;
			m_HashCode = m_Name.GetHashCode();
			m_Persistent = OnPersistent;
			m_Descs = descs;
			m_DescIndex = 0;
			OnSingletonCreate();
			OnCreate();
			return this;
		}

		private void Connect(ProcInst super)
		{
			if (super != null)
			{
				if (super.m_Child != null)
				{
					super.m_Child.m_Prev = this;
					m_Next = super.m_Child;
				}

				super.m_Child = this;
				m_Super = super;
			}
		}

		private void Disconnect()
		{
			if (m_Super != null && m_Super.m_Child == this)
			{
				m_Super.m_Child = m_Next;
			}

			if (m_Prev != null)
			{
				m_Prev.m_Next = m_Next;
			}

			if (m_Next != null)
			{
				m_Next.m_Prev = m_Prev;
			}

			m_Descs = null;
			m_Super = null;
			m_Child = null;
			m_Prev = null;
			m_Next = null;
		}

		public void Bind()
		{
			if (m_Suspend == 0)
			{
				OnBind();
			}

			m_Suspend++;
		}

		public void Unbind()
		{
			m_Suspend--;
			if (m_Suspend == 0)
			{
				OnUnbind();
			}
		}

		private void MarkingDeath(bool isFirst)
		{
			if (!isFirst && m_Next != null)
			{
				m_Next.MarkingDeath(false);
			}

			if (m_Child != null)
			{
				m_Child.MarkingDeath(false);
			}

			if ((m_State & State.ParentBind) != 0)
			{
				m_Super.m_Suspend--;
				if (m_Super.m_Suspend == 0)
				{
					m_Super.OnUnbind();
				}

				m_State &= ~State.ParentBind;
			}

			if ((m_State & State.Dead) == 0)
			{
				m_State |= State.Dead;
				OnDispose();
				OnSingletonDispose();
			}
		}

		protected virtual void OnStart()
		{
		}

		protected virtual void OnTick()
		{
		}

		protected virtual void OnPersistent()
		{
		}

		protected virtual void OnCreate()
		{
		}

		protected virtual void OnDispose()
		{
		}

		protected virtual void OnBind()
		{
		}

		protected virtual void OnUnbind()
		{
		}

		protected virtual void OnSingletonCreate()
		{
		}

		protected virtual void OnSingletonDispose()
		{
		}
	}
}
