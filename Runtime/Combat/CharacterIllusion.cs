using System;
using UniRx;
using UnityEngine;

namespace Combat
{
	public sealed class CharacterIllusion : MonoBehaviour
	{
		public int NumIllusions;
		public float Interval;
		private Character _cp;
		private BakedMesh[][] illusionHistory;
		private int index;
		private float freqency;
		private GameObject[] illusionGOs;
		private SkinnedMeshRenderer[] srcSkinnedMeshRenderers;
		private MeshFilter[] srcMeshFilters;
		private MeshRenderer[] srcMeshRenderers;
		private bool initialized;
		private IDisposable updateDisposable;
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

		public void On()
		{
			if (!initialized)
			{
				initialized = true;
				srcSkinnedMeshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
				srcMeshFilters = GetComponentsInChildren<MeshFilter>();
				srcMeshRenderers = GetComponentsInChildren<MeshRenderer>();
				srcSkinnedMeshRenderers = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(srcSkinnedMeshRenderers, (SkinnedMeshRenderer x) => x.name != "Mesh" && !x.name.StartsWith("Shadow")));
				illusionGOs = new GameObject[NumIllusions];
				int meshCount = srcSkinnedMeshRenderers.Length + srcMeshRenderers.Length;
				illusionHistory = new BakedMesh[NumIllusions][];
				for (int i = 0; i < NumIllusions; i++)
				{
					illusionHistory[i] = new BakedMesh[meshCount];
					GameObject gameObject = new GameObject("Illusion");
					gameObject.transform.SetParent(transform.root);
					illusionGOs[i] = gameObject;
					for (int j = 0; j < meshCount; j++)
					{
						illusionHistory[i][j] = BakedMesh.Create(gameObject.transform);
					}
				}
			}

			updateDisposable = UniRx.Triggers.ObservableTriggerExtensions.UpdateAsObservable(this).Subscribe(delegate
			{
				MyUpdate();
			});
			freqency = 0f;
			GameObject[] array = illusionGOs;
			for (int k = 0; k < array.Length; k++)
			{
				array[k].SetActive(true);
			}
		}

		public void Off()
		{
			freqency = 3.4028235E+38f;
			Kaneko.DoLater((Interval + 0.01f) * (float)NumIllusions, delegate
			{
				if (freqency > 1f)
				{
					if (updateDisposable != null)
					{
						updateDisposable.Dispose();
					}

					updateDisposable = null;
					if (illusionGOs != null)
					{
						GameObject[] array = illusionGOs;
						foreach (GameObject gameObject in array)
						{
							if (gameObject)
							{
								gameObject.SetActive(false);
							}
						}
					}
				}
			}).AddToWorldDisposer(base.gameObject);
		}

		public void Stop()
		{
			OnDisable();
		}

		private void OnDisable()
		{
			if (illusionGOs == null)
			{
				return;
			}

			for (int i = 0; i < illusionGOs.Length; i++)
			{
				Kaneko.Destroy(illusionGOs[i]);
				illusionGOs[i] = null;
			}

			illusionGOs = null;
		}

		private void MyUpdate()
		{
			freqency -= CP.Timespace.DeltaTime;
			if (!(freqency > 0f))
			{
				Capture(illusionHistory[index]);
				index = (index + 1) % NumIllusions;
				freqency = Interval;
			}
		}

		private void Capture(BakedMesh[] dstMeshes)
		{
			int meshIndex = 0;
			for (int i = 0; i < srcSkinnedMeshRenderers.Length; i++)
			{
				dstMeshes[meshIndex].BakeFrom(srcSkinnedMeshRenderers[i], false);
				meshIndex++;
			}

			for (int i = 0; i < srcMeshRenderers.Length; i++)
			{
				dstMeshes[meshIndex + i].BakeFrom(srcMeshFilters[i], srcMeshRenderers[i]);
			}
		}

		public CharacterIllusion()
		{
			NumIllusions = 4;
			Interval = 0.03f;
		}
	}
}
