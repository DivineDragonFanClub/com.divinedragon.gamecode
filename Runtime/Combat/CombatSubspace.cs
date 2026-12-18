using App;
using UniRx;

namespace Combat
{
	internal abstract class CombatSubspace : ProcInst
	{
		protected static ResourceHandle s_SpaceHandle = new ResourceHandle();
		public const Fade.Layer FadeLayer = Fade.Layer.Combat;
		public const float FadeTime = 0.125f;
		public Subject<UniRx.Unit> OnTripFinished;

		protected CombatSubspace()
		{
			OnTripFinished = new Subject<UniRx.Unit>();
		}
	}
}
