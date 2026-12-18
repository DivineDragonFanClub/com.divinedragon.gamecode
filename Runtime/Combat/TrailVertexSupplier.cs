using UnityEngine;

namespace Combat
{
	public sealed class TrailVertexSupplier
	{
		private const int NumElements = 256;
		private const float MaxBufferingDuration = 1f / 3f;
		private const float DecayRate = -6f;
		private Character CP;
		private TrailTrack m_Track;
		private float m_ClipLength;
		private TrailVertex[] m_Vertices;
		public float Alpha { get; private set; }

		private float m_DeltaAlpha;
		public Vector3 m_WeaponRootOffset;
		public Vector3 m_WeaponTipOffset;
		private int m_HandIndex;
		private Transform m_HandTransform;
		private float m_ElapsedTime;
		public void Clear()
		{
			if (!(CP == null) && CP.Observable != null)
			{
				Alpha = 0f;
				m_DeltaAlpha = 0f;
			}
		}

		public TrailVertexSupplier(Character chr, int hand)
		{
			CP = chr;
			if (CP.Observable != null)
			{
				m_Vertices = new TrailVertex[256];
				Alpha = 0f;
				m_DeltaAlpha = 0f;
				m_HandIndex = hand;
				System.IObservable<Character> source;
				System.IObservable<Character> source2;
				if (hand == 0)
				{
					source = CP.Signal.Subject武器軌跡始; // Ghidra: Combat.TrailVertexSupplier$$.ctor reads CharacterSignal+0x118 (Subject武器軌跡始)
					source2 = CP.Signal.Subject武器軌跡終; // Ghidra: Combat.TrailVertexSupplier$$.ctor reads CharacterSignal+0x120 (Subject武器軌跡終)
				}
				else
				{
					source = CP.Signal.Subject左手軌跡始; // Ghidra: Combat.TrailVertexSupplier$$.ctor reads CharacterSignal+0x128 (Subject左手軌跡始)
					source2 = CP.Signal.Subject左手軌跡終; // Ghidra: Combat.TrailVertexSupplier$$.ctor reads CharacterSignal+0x130 (Subject左手軌跡終)
				}
				GameObject go = CP.gameObject;
				UniRx.ObservableExtensions.Subscribe<Character>(source, delegate (Character c)
				{
					if (m_Track != null)
					{
						Alpha = 1f;
						m_DeltaAlpha = 0f;
						m_ElapsedTime = 0f;
					}
				}).AddToWorldDisposer(go);
				UniRx.ObservableExtensions.Subscribe<Character>(source2, delegate (Character c)
				{
					m_DeltaAlpha = -6f;
				}).AddToWorldDisposer(go);
				UniRx.ObservableExtensions.Subscribe<int>(CP.Observable.OnAnimChanged, delegate (int i)
				{
					Alpha = 0f;
					m_DeltaAlpha = 0f;
					PrefetchedSignal store = CP.PlayingStore;
					m_ClipLength = store.ClipLength;
					PrefetchedCurve curves = store.Curves;
					if (curves == null)
					{
						m_Track = null;
						return;
					}

					if (m_HandIndex == 1)
					{
						m_Track = curves.LeftHand;
					}
					else if (m_HandIndex == 0)
					{
						m_Track = curves.RightHand;
					}
				}).AddToWorldDisposer(go);
				SetupWeaponLengthOffset();
			}
		}

		private void SetupWeaponLengthOffset()
		{
			m_HandTransform = null;
			if (m_HandIndex == 1)
			{
				m_HandTransform = CP.Joint.l_wpn1_loc;
			}
			else if (m_HandIndex == 0)
			{
				m_HandTransform = CP.Joint.r_wpn1_loc;
			}

			if (m_HandTransform)
			{
				UnityEngine.Transform root = m_HandTransform.FindInChildren("TrailRoot");
				if (root)
				{
					m_WeaponRootOffset = root.localPosition;
				}

				UnityEngine.Transform tip = m_HandTransform.FindInChildren("TrailTip");
				if (tip)
				{
					m_WeaponTipOffset = tip.localPosition - UnityEngine.Vector3.forward;
				}
			}
		}

		public void Update(float dt, in Vector3 in_rootPos, in Vector3 in_tipPos)
		{
			if (0f < Alpha)
			{
				Alpha = Alpha + m_DeltaAlpha * dt;
				if (m_Track != null)
				{
					m_ElapsedTime += dt;
					float step = UnityEngine.Mathf.Min(m_ElapsedTime, 0.33333334f);
					UnityEngine.Transform trs = CP.transform;
					UnityEngine.AnimatorStateInfo info = CP.GetAnimatorStateInfo();
					float time = info.normalizedTime * m_ClipLength;
					m_Vertices[0].PosR = in_rootPos;
					m_Vertices[0].PosT = in_tipPos;
					float rootOffset = m_WeaponRootOffset.z;
					float tipOffset = m_WeaponTipOffset.z + 1f;
					UnityEngine.Vector3 localRoot = new UnityEngine.Vector3(m_Track.RootX.Evaluate(time), m_Track.RootY.Evaluate(time), m_Track.RootZ.Evaluate(time));
					UnityEngine.Vector3 localTip = new UnityEngine.Vector3(m_Track.TipX.Evaluate(time), m_Track.TipY.Evaluate(time), m_Track.TipZ.Evaluate(time));
					UnityEngine.Vector3 tip0 = trs.TransformPoint(localTip);
					UnityEngine.Vector3 root0 = trs.TransformPoint(localRoot);
					UnityEngine.Vector3 dir0 = tip0 - root0;
					for (int i = 1; i < 256; i++)
					{
						time -= step * 0.00390625f;
						UnityEngine.Vector3 lr = new UnityEngine.Vector3(m_Track.RootX.Evaluate(time), m_Track.RootY.Evaluate(time), m_Track.RootZ.Evaluate(time));
						UnityEngine.Vector3 lt = new UnityEngine.Vector3(m_Track.TipX.Evaluate(time), m_Track.TipY.Evaluate(time), m_Track.TipZ.Evaluate(time));
						UnityEngine.Vector3 tip = trs.TransformPoint(lt);
						UnityEngine.Vector3 root = trs.TransformPoint(lr);
						UnityEngine.Vector3 dir = tip - root;
						m_Vertices[i].PosR = new UnityEngine.Vector3((in_rootPos.x - (root0.x + rootOffset * dir0.x)) + root.x + rootOffset * dir.x, (in_rootPos.y - (root0.y + rootOffset * dir0.y)) + root.y + rootOffset * dir.y, (in_rootPos.z - (root0.z + rootOffset * dir0.z)) + root.z + rootOffset * dir.z);
						m_Vertices[i].PosT = new UnityEngine.Vector3((in_tipPos.x - (root0.x + tipOffset * dir0.x)) + root.x + tipOffset * dir.x, (in_tipPos.y - (root0.y + tipOffset * dir0.y)) + root.y + tipOffset * dir.y, (in_tipPos.z - (root0.z + tipOffset * dir0.z)) + root.z + tipOffset * dir.z);
					}
				}
			}
		}

		public void SendToMesh(Vector3[] PosR, Vector3[] PosT)
		{
			int count = PosR.Length;
			int step = 0;
			if (count != 0)
			{
				step = NumElements / count;
			}

			for (int i = 0; i < PosR.Length; i++)
			{
				float position = (float)step * (float)i;
				int index = (int)position;
				float t = position - (float)index;
				TrailVertex from = m_Vertices[index];
				TrailVertex to = m_Vertices[index + 1];
				PosR[i] = from.PosR + t * (to.PosR - from.PosR);
				PosT[i] = from.PosT + t * (to.PosT - from.PosT);
			}
		}
	}
}
