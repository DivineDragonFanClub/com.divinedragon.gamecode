using System;
using System.Runtime.InteropServices;
using UniRx;
using UnityEngine;

namespace Combat
{
	internal static class CombatWorldDisposer
	{
		public static CompositeDisposable CompositeDisposable;
		public static IDisposable AddToWorldDisposer(this IDisposable d, [Optional] GameObject go)
		{
			if (d != null)
			{
				if (CompositeDisposable == null)
				{
					if (go != null)
					{
						d.AddTo(go);
					}
				}
				else
				{
					CompositeDisposable.Add(d);
				}
			}

			return d;
		}

		public static void Dispose()
		{
			if (CompositeDisposable != null)
			{
				CompositeDisposable.Dispose();
			}
		}

		public static void Shutdown()
		{
			if (CompositeDisposable != null)
			{
				CompositeDisposable.Dispose();
			}

			CompositeDisposable = null;
		}
	}
}
