using App;
using UnityEngine;

namespace Combat
{
	internal static class SkillDataEx
	{
		public static bool HasSkillEffect(this SkillData skill)
		{
			if (skill == null)
			{
				return false;
			}

			if (skill.GetCombatActiveEffect().IsNotNull())
			{
				return true;
			}

			return skill.GetCombatHitEffect().IsNotNull();
		}

		public static GameObject GetActivateEffectPrefab(this SkillData skill)
		{
			if (skill != null)
			{
				string path = skill.GetCombatActiveEffect();
				if (!path.IsNull())
				{
					return SingletonMonoBehaviour<AdhocAssetLoader>.Instance[path];
				}
			}

			return null;
		}

		public static GameObject GetHitEffectPrefab(this SkillData skill)
		{
			if (skill != null)
			{
				string path = skill.GetCombatHitEffect();
				if (!path.IsNull())
				{
					return SingletonMonoBehaviour<AdhocAssetLoader>.Instance[path];
				}
			}

			return null;
		}

		public static void PreloadForAdhocAssetLoader(this SkillData skill)
		{
			if (skill == null)
			{
				return;
			}

			string activePath = skill.GetCombatActiveEffect();
			if (activePath.IsNotNull())
			{
				SingletonMonoBehaviour<AdhocAssetLoader>.Instance.Add(activePath);
			}

			string hitPath = skill.GetCombatHitEffect();
			if (hitPath.IsNotNull())
			{
				SingletonMonoBehaviour<AdhocAssetLoader>.Instance.Add(hitPath);
			}
		}
	}
}
