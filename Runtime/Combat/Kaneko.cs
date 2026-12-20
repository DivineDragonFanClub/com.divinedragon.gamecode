using System.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using App;
using UniRx;
using UnityEngine;

namespace Combat
{
	public static class Kaneko
	{
		public class DummyDisposable : IDisposable
		{
			public void Dispose()
			{
			}

			public DummyDisposable()
			{
			}
		}

		public const float Epsilon = 1.192093E-07f;
		public static DummyDisposable s_DummyDisposable = new DummyDisposable();
		public static Transform FindInChildren(this Transform self, string name)
		{
			Transform found = self.Find(name);
			if (found)
			{
				return found;
			}

			for (int index = 0; index < self.childCount; index++)
			{
				found = self.GetChild(index).FindInChildren(name);
				if (found)
				{
					return found;
				}
			}

			return null;
		}

		public static void SetPositionAndForward(this Transform t, Vector3 position, Vector3 forward)
		{
			t.SetPositionAndRotation(position, Quaternion.LookRotation(forward));
		}

		public static void Startup()
		{
		}

		public static void Shutdown()
		{
		}

		public static void Destroy(this UnityEngine.Object obj)
		{
			if (obj == null)
			{
				return;
			}

			Framework.AddDestroy(obj);
		}

		public static void DestroyComponent(this Component obj)
		{
			if (obj == null)
			{
				return;
			}

			Framework.AddDestroy(obj);
		}

		public static bool IsDestroyed(this UnityEngine.Object obj)
		{
			if ((object)obj != null)
			{
				return obj == null;
			}

			return false;
		}

		public static T SelectOne<T>(params T[] args)
		{
			return args[UnityEngine.Random.Range(0, args.Length)];
		}

		public static void ShuffleSelf<T>(this T[] array)
		{
			for (int i = array.Length - 1; i >= 0; i--)
			{
				int index = App.Random.Combat.GetValue(i + 1);
				T temp = array[i];
				array[i] = array[index];
				array[index] = temp;
			}
		}

		public static Quaternion QuaternionFromNormal(in Vector3 Yaxis)
		{
			Vector3 x = Vector3.Cross(Yaxis, Vector3.forward);
			Vector3 z = Vector3.Cross(x, Yaxis);
			Matrix4x4 m = default(Matrix4x4);
			m.m00 = x.x;
			m.m10 = x.y;
			m.m20 = x.z;
			m.m30 = 0f;
			m.m01 = Yaxis.x;
			m.m11 = Yaxis.y;
			m.m21 = Yaxis.z;
			m.m31 = 0f;
			m.m02 = z.x;
			m.m12 = z.y;
			m.m22 = z.z;
			m.m32 = 0f;
			m.m03 = 0f;
			m.m13 = 0f;
			m.m23 = 0f;
			m.m33 = 1f;
			return m.rotation;
		}

		public static Subject<T> CompleteDispose<T>(this Subject<T> subject)
		{
			if (subject != null)
			{
				subject.Dispose();
			}

			return null;
		}

		public static IDisposable DoLater(float delayTime, Action func)
		{
			if (delayTime <= 0f)
			{
				func();
				return s_DummyDisposable;
			}

			return Observable.Timer(TimeSpan.FromSeconds(delayTime)).Subscribe(_ => func());
		}

		public static IDisposable DoOnceOnLateUpdate(this Character CP, Action func)
		{
			if (CP.Joint?.IsLateUpdate == false)
			{
				return Observable.EveryLateUpdate().FirstOrDefault().Subscribe(_ => func()).AddTo(CP.gameObject);
			}

			func();
			return s_DummyDisposable;
		}

		public static IDisposable Coroutine(Func<IEnumerator> func)
		{
			return Observable.FromMicroCoroutine(func, false, FrameCountType.Update).Subscribe(delegate (UniRx.Unit _)
			{
			});
		}

		public static float fixedTime(this AnimatorStateInfo stateInfo)
		{
			return stateInfo.normalizedTime * stateInfo.fixedLength();
		}

		public static float fixedLength(this AnimatorStateInfo stateInfo)
		{
			float length = stateInfo.length;
			if (!float.IsInfinity(length))
			{
				length = length * (stateInfo.speed * stateInfo.speedMultiplier);
			}

			return length;
		}

		public static float timeLength(this AnimationCurve c)
		{
			if (c != null && c.length > 0)
			{
				return c.keys[c.length - 1].time;
			}

			return 0f;
		}

		public static bool IsNull(this string s)
		{
			return string.IsNullOrEmpty(s);
		}

		public static bool IsNotNull(this string s)
		{
			return !string.IsNullOrEmpty(s);
		}

		public static bool IsNull<T>(this IReadOnlyCollection<T> c)
		{
			if (c == null)
			{
				return true;
			}

			return c.Count == 0;
		}

		public static bool IsNotNull<T>(this IReadOnlyCollection<T> l)
		{
			return !l.IsNull<T>();
		}

		public static string GetOnlyOne(this List<string> l)
		{
			if (l != null && l.Count == 1)
			{
				return l[0];
			}

			return "";
		}

		public static bool IsZero(this in Vector3 v)
		{
			return Mathf.Abs(v.x) <= 1.192093E-07f && Mathf.Abs(v.y) <= 1.192093E-07f && Mathf.Abs(v.z) <= 1.192093E-07f;
		}

		public static bool IsNotZero(this in Vector3 v)
		{
			return !(UnityEngine.Mathf.Abs(v.x) <= Epsilon && UnityEngine.Mathf.Abs(v.y) <= Epsilon && UnityEngine.Mathf.Abs(v.z) <= Epsilon);
		}

		public static T GetOrAddComponent<T>(this Component t)
			where T : Component
		{
			T exists = t.GetComponent<T>();
			if (exists)
			{
				return exists;
			}

			return t.gameObject.AddComponent<T>();
		}

		public static T GetOrAddComponent<T>(this GameObject t)
			where T : Component
		{
			T exists = t.GetComponent<T>();
			if (exists)
			{
				return exists;
			}

			return t.AddComponent<T>();
		}

		public static float RoundupTime(float time)
		{
			float smoothDeltaTime = CombatTimespace.SmoothDeltaTime;
			return smoothDeltaTime * UnityEngine.Mathf.Ceil(time / smoothDeltaTime);
		}

		public static IDisposable ManualTween(this Character chr, float duration, Func<float, bool> onTick, [Optional] Action onFinish)
		{
			float time = 0f;
			IDisposable disposable = null;
			IObservable<long> source = Observable.EveryUpdate();
			if (onFinish != null)
			{
				source = source.Finally(onFinish);
			}

			disposable = source.Subscribe(delegate (long _)
			{
				time += chr ? chr.Timespace.DeltaTime : UnityEngine.Time.deltaTime;
				bool finished = duration <= time;
				if (finished)
				{
					time = duration;
				}

				if (onTick(time / duration) && !finished)
				{
					return;
				}

				disposable.Dispose();
			});
			if (chr)
			{
				disposable.AddTo(chr);
			}

			return disposable;
		}

		public static IDisposable DoLater(this Character chr, float delayTime, Action func)
		{
			if (chr == null || delayTime <= 0f)
			{
				func();
				return s_DummyDisposable;
			}

			IDisposable disposable = null;
			float time = 0f;
			disposable = Observable.EveryUpdate().Subscribe(_ =>
			{
				if (chr == null)
				{
					disposable.Dispose();
					return;
				}

				time += chr.Timespace.DeltaTime;
				if (time > delayTime)
				{
					func();
					disposable.Dispose();
				}
			}).AddTo(chr);
			return disposable;
		}

		public static Vector3 LimitGroundNormal(Vector3 nrm)
		{
			if (nrm.y < 0.9063078f)
			{
				nrm.y = 0f;
				nrm.Normalize();
				nrm = Vector3.Slerp(nrm, Vector3.up, 0.7222222f);
			}

			return nrm;
		}

		public static float GetFov(Component cam)
		{
			while (true)
			{
				if ((object)cam != null)
				{
					if (cam is UnityEngine.Camera camera)
					{
						return camera.fieldOfView;
					}

					if (cam is Cinemachine.CinemachineVirtualCamera virtualCamera)
					{
						return virtualCamera.m_Lens.FieldOfView;
					}

					if (cam is Cinemachine.CinemachineFreeLook freeLook)
					{
						return freeLook.m_Lens.FieldOfView;
					}
				}

				UnityEngine.Camera childCamera = cam.GetComponent<UnityEngine.Camera>();
				if (childCamera != null)
				{
					cam = childCamera;
					continue;
				}

				Cinemachine.CinemachineVirtualCamera childVirtual = cam.GetComponent<Cinemachine.CinemachineVirtualCamera>();
				if (childVirtual != null)
				{
					cam = childVirtual;
					continue;
				}

				Cinemachine.CinemachineFreeLook childFreeLook = cam.GetComponent<Cinemachine.CinemachineFreeLook>();
				if (childFreeLook != null)
				{
					cam = childFreeLook;
					continue;
				}

				return 40f;
			}
		}

		static Kaneko()
		{
			s_DummyDisposable = new DummyDisposable();
		}
	}
}
