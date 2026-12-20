using UnityEngine;

namespace Combat
{
	[DisallowMultipleComponent]
	public sealed class CharacterMove : MonoBehaviour
	{
		public enum StartMode
		{
			FromStart,
			FromLoop,
			FromMaxSpeed
		}

		private enum State
		{
			Waiting,
			Running,
			Braking,
			Jumping
		}

		private Character _cp;
		[Header("デフォルト最高速度(km/h)")]
		public float MaxRunSpeedKMPS;
		[Header("最高速度になるまでにかかる秒数")]
		public float TimeToMaxSpeed;
		[Header("最高速度から完全停止までにかかる秒数")]
		public float TimeToZero;
		[Header("高さの追従を滑らかにする比率（大きいほど滑らか）")]
		[Range(0f, 0.99f)]
		public float HeightSmoothRatio;
		[Header("段差移動で補間が効く最大高さ")]
		public float StairInterpolationLimit;
		public float MaxRunSpeed { get; private set; }

		private State m_State;
		private FXZ m_Goal;
		private float m_Velocity;
		private float m_PrevY;
		private CharacterJump m_Jump;
		private Character CP
		{
			get
			{
				if (_cp == null)
				{
					_cp = GetComponent<Character>();
				}

				return _cp;
			}
		}

		public float Acceleration
		{
			get
			{
				return MaxRunSpeed / TimeToMaxSpeed;
			}
		}

		public float Deceleration
		{
			get
			{
				return MaxRunSpeed / TimeToZero;
			}
		}

		public void SetMaxRunSpeed(float value)
		{
			MaxRunSpeed = value;
		}

		public void Stabilize()
		{
			m_PrevY = float.MaxValue;
		}

		private void Awake()
		{
			m_PrevY = float.MaxValue;
			MaxRunSpeed = MaxRunSpeedKMPS * 0.2777778f;
			m_Jump = new CharacterJump();
		}

		private void LateUpdate()
		{
			UpdateMoving();
			if (m_State != State.Jumping)
			{
				Vector3 pos = CP.Pos3D;
				float y = pos.y;
				float prevY = m_PrevY;
				float target = Mathf.Abs(prevY - y) > StairInterpolationLimit ? y : prevY;
				if (y != target)
				{
					y = Mathf.LerpUnclamped(y, target, HeightSmoothRatio);
				}

				pos.y = y;
				transform.position = pos;
				m_PrevY = y;
			}
		}

		public void WarpTo(FXZ goal)
		{
			m_State = State.Waiting;
			m_Goal.x = goal.x;
			m_Goal.z = goal.z;
			transform.position = CP.ToXHZ(goal);
		}

		public void RunTo(FXZ goal, StartMode mode = StartMode.FromStart)
		{
			if (m_State != State.Running)
			{
				m_State = State.Running;
				if (mode == StartMode.FromStart)
				{
					m_Velocity = 0f;
					CP.Play(-1943034120, (PlayFlags)0, -1f, -1f);
				}
				else
				{
					m_Velocity = MaxRunSpeed;
					if (mode == StartMode.FromMaxSpeed)
					{
						CP.PlayInstant(-1691075338);
					}
					else if (mode == StartMode.FromLoop)
					{
						CP.Play(-1691075338, (PlayFlags)0, -1f, -1f);
					}
				}

				CP.SetAnimatorParameter(Hash.IsRunning, true);
			}

			m_Goal.x = goal.x;
			m_Goal.z = goal.z;
		}

		public void RunTo(FXZ goal, bool fromMaxSpeed)
		{
			RunTo(goal, fromMaxSpeed ? StartMode.FromMaxSpeed : StartMode.FromStart);
		}

		public void JumpTo(Vector3 goal, float duration, bool isGrounding)
		{
			m_State = State.Jumping;
			m_Jump.JumpTo(CP, goal, 0f, duration, isGrounding);
		}

		public void JumpTo(Transform target, AnimationEvent ev)
		{
			if (m_State != State.Jumping)
			{
				m_State = State.Jumping;
				m_Jump.JumpTo(CP, target, -ev.JumpLandingPoint(), ev.JumpLandingTimeAfter(), ev.JumpIsGrounding());
			}
		}

		public void Brake()
		{
			if (m_State == State.Running)
			{
				m_State = State.Braking;
				CP.SetAnimatorParameter(Hash.IsRunning, false);
				int playingHash = CP.PlayingHash;
				if (playingHash == -1691075338 || playingHash == -1943034120)
				{
					CP.Play(1432961145, (PlayFlags)0, -1f, -1f);
				}
			}
		}

		public void Stop()
		{
			m_State = State.Waiting;
			CP.SetAnimatorParameter(Hash.IsRunning, false);
			m_Jump.Stop();
			if (CP.PlayingHash == -1943034120)
			{
				CP.Play(1432961145, (PlayFlags)0, -1f, -1f);
			}
		}

		private void UpdateMoving()
		{
			if (m_State == State.Running)
			{
				if (FXZ.SqrDistance(CP.Pos2D, m_Goal) < 0.25f)
				{
					Brake();
				}

				UpdateRun();
			}
			else if (m_State == State.Braking)
			{
				UpdateRunBrake();
			}
			else if (m_State == State.Jumping)
			{
				UpdateJump();
			}
		}

		private void UpdateRun()
		{
			float dt = AdvanceTimeAndGetDT();
			float maxRunSpeed = MaxRunSpeed;
			float velocity = m_Velocity + dt * Acceleration;
			if (velocity > maxRunSpeed)
			{
				velocity = maxRunSpeed;
			}

			m_Velocity = velocity;
			transform.position += transform.forward * (dt * m_Velocity);
		}

		private void UpdateRunBrake()
		{
			Character cp = CP;
			CharacterTimespace timespace = cp.Timespace;
			float dt;
			if (UnityEngine.Time.timeScale == 0f)
			{
				dt = 0f;
			}
			else
			{
				dt = timespace.PlaybackRate * UnityEngine.Time.smoothDeltaTime;
			}

			m_Velocity -= dt * (MaxRunSpeed / TimeToZero);
			if (m_Velocity <= 0f)
			{
				Stop();
			}

			UnityEngine.Transform trans = transform;
			UnityEngine.Vector3 position = trans.position;
			UnityEngine.Vector3 forward = transform.forward;
			float distance = dt * m_Velocity;
			trans.position = new UnityEngine.Vector3(position.x + forward.x * distance, position.y + forward.y * distance, position.z + forward.z * distance);
		}

		private float AdvanceTimeAndGetDT()
		{
			CharacterTimespace timespace = CP.Timespace;
			if (Time.timeScale == 0f)
			{
				return 0f;
			}

			return timespace.PlaybackRate * Time.smoothDeltaTime;
		}

		private void UpdateJump()
		{
			m_Jump.Update(AdvanceTimeAndGetDT());
			if (m_Jump.IsEnd)
			{
				m_State = State.Waiting;
			}
		}

		public float CalcTimeToArrive(float dist, bool runMaxSpeed = false)
		{
			float time = 0f;
			float remaining = Mathf.Clamp(dist, 0f, 20f);
			if (runMaxSpeed)
			{
				return remaining / MaxRunSpeed;
			}

			if (!(remaining > 0f))
			{
				return -0.033333335f;
			}

			float maxSpeed = MaxRunSpeed;
			float velocity = m_Velocity;
			do
			{
				float next = velocity + maxSpeed / TimeToMaxSpeed * 0.033333335f;
				time += 0.033333335f;
				velocity = maxSpeed;
				if (!(next > maxSpeed))
				{
					velocity = next;
				}

				remaining -= velocity * 0.033333335f;
			}
			while (0f < remaining);
			return time + -0.033333335f;
		}

		public CharacterMove()
		{
			MaxRunSpeedKMPS = 30f;
			TimeToMaxSpeed = 0.6666667f;
			TimeToZero = 0.2f;
			HeightSmoothRatio = 0.8f;
			StairInterpolationLimit = 0.8f;
		}
	}
}
