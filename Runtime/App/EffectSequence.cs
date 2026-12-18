using UnityEngine;

namespace App
{
	public class EffectSequence : StructData<EffectSequence>
	{
		public enum Kind
		{
			Active,
			Shoot,
			Hit,
			Num
		}

		public string Sequence { get; private set; }
		public string Active { get; private set; }
		public string Shoot { get; private set; }
		public string Hit { get; private set; }

		private EffectData[] m_Effects;
		public static void Load()
		{
			StructData<EffectSequence>.Load("Effect", "シーケンス一覧", null);
		}

		public EffectData GetData(Kind kind)
		{
			return m_Effects[(int)kind];
		}

		public void PlaySequence(EffectData.Modes mode, GameObject parent, Vector3 position, Quaternion rotation)
		{
			float delayTime = 0f;
			EffectData effect = m_Effects[0];
			if (effect != null)
			{
				ResourceObject resourceObject = effect.Play(mode, parent, 0f)?.SetCanSkip(true);
				delayTime = effect.DelayTime + effect.WaitTime + 0f;
				resourceObject?.SetPosition(position)?.SetRotation(rotation);
			}

			effect = m_Effects[1];
			if (effect != null)
			{
				ResourceObject resourceObject = effect.Play(mode, parent, delayTime)?.SetCanSkip(true);
				delayTime = delayTime + effect.DelayTime + effect.WaitTime;
				resourceObject?.SetPosition(position)?.SetRotation(rotation);
			}

			effect = m_Effects[2];
			if (effect != null)
			{
				effect.Play(mode, parent, delayTime)?.SetCanSkip(true)?.SetPosition(position)?.SetRotation(rotation);
			}
		}

		public void PlayShoot(EffectData.Modes mode, GameObject parent)
		{
			float delayTime = 0f;
			EffectData effect = m_Effects[0];
			if (effect != null)
			{
				effect.Play(mode, parent, 0f)?.SetCanSkip(true);
				delayTime = effect.DelayTime + effect.WaitTime + 0f;
			}

			effect = m_Effects[1];
			if (effect != null)
			{
				effect.Play(mode, parent, delayTime)?.SetCanSkip(true);
			}
		}

		private EffectData TryGetData(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				EffectData effectData = StructData<EffectData>.TryGet(name);
				if (effectData != null)
				{
					return effectData;
				}
			}

			return null;
		}

		public override void OnBuild()
		{
			m_Effects = new EffectData[3];
			m_Effects[0] = TryGetData(Active);
			m_Effects[1] = TryGetData(Shoot);
			m_Effects[2] = TryGetData(Hit);
		}

		public EffectSequence()
		{
		}
	}
}
