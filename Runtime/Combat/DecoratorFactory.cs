using System.Runtime.InteropServices;

namespace Combat
{
	internal static class DecoratorFactory
	{
		public static Decorators CreateDecorators(DecoratorArgs arg)
		{
			Decorators ret = null;
			if (Deco_RodHeal.IsAvailable(arg))
			{
				AddDeco<Deco_RodHeal>();
			}

			if (Deco_RodCollapse.IsAvailable(arg))
			{
				AddDeco<Deco_RodCollapse>();
			}

			if (Deco_RodWarp.IsAvailable(arg))
			{
				AddDeco<Deco_RodWarp>();
			}

			if (Deco_RodWeak.IsAvailable(arg))
			{
				AddDeco<Deco_RodWeak>();
			}

			if (CombatWorld.Instance.Characters[arg.m_Phase.AttackSide].GameStatus.RodUseType == App.ItemData.UseTypes.Creation)
			{
				AddDeco<Deco_RodBlock>();
			}

			if (Deco_自爆.IsAvailable(arg))
			{
				AddDeco<Deco_自爆>();
			}

			SkillStack skills = arg.m_Phase.Skills;
			if (skills != null)
			{
				foreach (SkillStack.Packet pair in skills)
				{
					if (pair.Data.HasSkillEffect())
					{
						pair.Data.PreloadForAdhocAssetLoader();
						AddDecoSkill(pair);
					}
				}
			}

			return ret;
			void AddDeco<T>()
				where T : Decorator, new()
			{
				if (ret == null)
				{
					ret = new Decorators();
				}

				ret.Add(new T());
			}

			void AddDecoSkill(SkillStack.Packet pair)
			{
				if (ret == null)
				{
					ret = new Decorators();
				}

				Deco_Skill deco = new Deco_Skill();
				deco.Pair = pair;
				ret.Add(deco);
			}
		}
	}
}
