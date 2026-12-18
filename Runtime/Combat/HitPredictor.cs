using UnityEngine;

namespace Combat
{
	internal static class HitPredictor
	{
		public static float CalcLocalHitTimeFromAttackStart(Character chr, SkillStack skills, float animTime)
		{
			float num;
			WeaponStyle weaponStyle = chr.WeaponStyle;
			if (weaponStyle == WeaponStyle.Magic)
			{
				num = PredictMagic(chr, animTime);
			}
			else if (weaponStyle == WeaponStyle.Shoot)
			{
				num = PredictShoot(chr, animTime);
			}
			else if (weaponStyle == WeaponStyle.Hit)
			{
				num = PredictHit(chr, animTime);
			}
			else
			{
				num = 0f;
			}

			if (skills != null && !Deco_Skill.IsSubspace(chr))
			{
				num += skills.CalcFreezeDuration();
			}

			return num;
		}

		private static float PredictHit(Character chr, float startTime)
		{
			PrefetchedSignal playingStore = chr.PlayingStore;
			return Kaneko.RoundupTime(chr.Timespace.CalcTimespanInRealtime(playingStore, startTime, playingStore.HitTime));
		}

		private static float PredictShoot(Character chr, float startTime)
		{
			PrefetchedSignal playingStore = chr.PlayingStore;
			float num = Kaneko.RoundupTime(chr.Timespace.CalcTimespanInRealtime(playingStore, startTime, playingStore.ShootTime));
			return num + Kaneko.RoundupTime(chr.Launcher.FlyingTime);
		}

		private static float PredictMagic(Character chr, float startTime)
		{
			PrefetchedSignal playingStore = chr.PlayingStore;
			Magic magic = chr.Magic;
			if (magic == null)
			{
				return 0f;
			}

			(AnimationEvent, MagicSignal) pair = FindMagicSignalPair(playingStore, magic);
			if (pair.Item1 != null && pair.Item2 != null)
			{
				float num = Kaneko.RoundupTime(pair.Item1.time - startTime);
				float num2 = Kaneko.RoundupTime(pair.Item2.Time);
				float num3 = Kaneko.RoundupTime(magic.FlyingTime);
				return num + num2 + num3;
			}

			return 0f;
		}

		public static (AnimationEvent, MagicSignal) FindMagicSignalPair(PrefetchedSignal store, Magic magic)
		{
			AnimationEvent item = null;
			MagicSignal magicSignal = magic.Track魔法動作3処理.Find(MagicCommand.魔弾発射);
			if (magicSignal == null)
			{
				magicSignal = magic.Track魔法動作2処理.Find(MagicCommand.魔弾発射);
				if (magicSignal != null)
				{
					item = store.Clip.events.FindByName("魔法動作2");
				}
			}
			else
			{
				item = store.Clip.events.FindByName("魔法動作3");
			}

			return (item, magicSignal);
		}
	}
}
