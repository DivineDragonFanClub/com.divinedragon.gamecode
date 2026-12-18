using App;
using UnityEngine;

namespace Combat
{
	internal static class DamageSound
	{
		public static void Play(Character attacker, Character damager, Phase phase, AnimationEvent ev)
		{
			string sound = "";
			int damageHash = phase.DamageHash;
			string voice;
			if (RuntimeAnimUtil.IsEvasion(damageHash))
			{
				voice = "V_Avoid";
			}
			else if (RuntimeAnimUtil.IsParry(damageHash))
			{
				voice = "V_Parry";
			}
			else if (phase.IsHeal())
			{
				voice = sound;
			}
			else if (RuntimeAnimUtil.IsGuard(damageHash))
			{
				voice = sound;
			}
			else
			{
				sound = "Damage";
				if (ev.HitIsDummy())
				{
					voice = "V_Damage_L";
				}
				else if (!phase.IsDeadDamager() || phase.detail.All((Phase.Detail)0x1010) || phase.detail.All((Phase.Detail)0x2010))
				{
					voice = damageHash == 0x5a9948eb ? "V_Damage_H" : "V_Damage_L";
				}
				else
				{
					CombatRecord record = CombatWorld.Instance.Record;
					if (phase.detail.Any(Phase.Detail.StandingDie) && record.CombatStyle.Any(CombatStyle.Training))
					{
						voice = "V_Arena_Lose";
					}
					else if (record.FinishStyle.IsSlow())
					{
						voice = "V_Die";
					}
					else
					{
						voice = phase.detail.Any(Phase.Detail.StandingDie) ? "V_Damage_H" : "V_Die";
					}
				}

				SoundManager soundManager = SingletonMonoBehaviour<SoundManager>.Instance;
				bool hasManager = soundManager != null;
				string attackType = "";
				if (hasManager)
				{
					switch (ev.HitSlashType(attacker))
					{
						case SlashType.Slash:
							attackType = "Slash";
							break;
						case SlashType.Sting:
							attackType = "Sting";
							break;
						case SlashType.Blow:
							attackType = "Blow";
							break;
						case SlashType.Undisplay:
							sound = "";
							break;
						case SlashType.Magic:
							attackType = "Magic";
							break;
					}

					if (attackType.IsNotNull())
					{
						soundManager.SetEnumParam("AttackType", attackType, damager.gameObject);
					}
				}

				string damageLevel = "";
				switch (phase.DamageEffectLevel)
				{
					case 2:
						damageLevel = "Damage_H";
						break;
					case 1:
						damageLevel = "Damage_M";
						break;
					case 0:
						damageLevel = "Damage_L";
						break;
				}

				if (hasManager && damageLevel.IsNotNull())
				{
					soundManager.SetEnumParam("DamageLevel", damageLevel, damager.gameObject);
				}

				if (hasManager)
				{
					soundManager.SetEnumParam("UnitMaterial", damager.Builder.Appearance.Sound.MaterialID, damager.gameObject);
				}
			}

			if (sound.IsNotNull())
			{
				damager.Sound.Play(sound);
			}

			if (voice.IsNotNull())
			{
				damager.Sound.PlayVoice(voice);
			}
		}
	}
}
