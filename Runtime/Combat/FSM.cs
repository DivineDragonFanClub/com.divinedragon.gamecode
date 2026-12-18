using System;
using System.Collections.Generic;

namespace Combat
{
	public class FSM : IDisposable
	{
		public LinkedList<State> StateList;
		public State CurrentState
		{
			get
			{
				LinkedListNode<State> first = StateList.First;
				if (first != null)
				{
					return first.Value;
				}

				return null;
			}
		}

		public FSM()
		{
			StateList = new LinkedList<State>();
		}

		public void Dispose()
		{
			foreach (State state in StateList)
			{
				state.Dispose();
			}

			StateList.Clear();
		}

		public void Update()
		{
			UpdateCore(st => st.OnUpdate());
		}

		private void UpdateCore(Action<State> updateFunc)
		{
			while (true)
			{
				LinkedListNode<State> first = StateList.First;
				if (first == null)
				{
					return;
				}

				State state = first.Value;
				if (state == null)
				{
					return;
				}

				if (state.progress == StateProgress.End || state.progress == StateProgress.Skip)
				{
					state.OnExit();
					state.Dispose();
					StateList.RemoveFirst();
					continue;
				}

				if (state.progress == StateProgress.Waiting)
				{
					state.OnEnter();
					if (state.progress != StateProgress.Skip)
					{
						state.progress = StateProgress.Running;
						return;
					}

					State current = StateList.First.Value;
					if (current != null)
					{
						current.Dispose();
					}

					StateList.RemoveFirst();
					continue;
				}

				if (state.progress == StateProgress.Running)
				{
					updateFunc.Invoke(state);
				}

				if (((int)state.progress & -2) != 2)
				{
					return;
				}

				state.OnExit();
				state.Dispose();
				StateList.RemoveFirst();
				return;
			}
		}

		public void Add(State state)
		{
			StateList.AddLast(state);
		}

		public void AddFirst(State state)
		{
			LinkedListNode<State> first = StateList.First;
			if (first != null && first.Value != null)
			{
				State current = first.Value;
				if (!current.AbortByInterrupt)
				{
					current.progress = StateProgress.Waiting;
				}
				else
				{
					current.OnExit();
					current.Dispose();
					StateList.RemoveFirst();
				}
			}

			StateList.AddFirst(state);
		}

		public void Clear()
		{
			LinkedListNode<State> first = StateList.First;
			if (first != null && first.Value != null && first.Value.progress == StateProgress.Running)
			{
				first.Value.OnExit();
				first.Value.Dispose();
			}

			StateList.Clear();
		}

		public override string ToString()
		{
			StrOpe text = StrOpe.i;
			foreach (State state in StateList)
			{
				text = text + state.Name;
				text = text + "(";
				text = text + to_s(state.progress);
				text = text + ")";
				if (state != StateList.Last.Value)
				{
					text = text + "→";
				}
			}

			return text;
			static string to_s(StateProgress prog)
			{
				switch (prog)
				{
					case StateProgress.Waiting:
						return "W";
					case StateProgress.Running:
						return "R";
					case StateProgress.End:
						return "E";
					case StateProgress.Skip:
						return "S";
					default:
						return "?";
				}
			}
		}
	}
}
