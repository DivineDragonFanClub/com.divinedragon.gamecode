namespace Combat
{
	internal abstract class Deco_Rod : Decorator
	{

		public override void OnEnter()
		{
			UseOnEnemyDamage();
		}

		protected Deco_Rod()
		{
		}
	}
}
