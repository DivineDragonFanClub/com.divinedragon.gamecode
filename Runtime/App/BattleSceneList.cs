using System.Runtime.CompilerServices;

namespace App
{
	public class BattleSceneList : Pool.List<BattleScene>
	{
		public BattleSceneList(BattleInfo info) : base(512)
{}	}
}
