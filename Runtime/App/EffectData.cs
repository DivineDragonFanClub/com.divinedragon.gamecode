using Combat;
using UnityEngine;

namespace App
{
	public class EffectData : StructData<EffectData>
	{
		public enum Modes
		{
			Bmap,
			Combat,
			Num
		}

		public enum Types
		{
			Once,
			Endless
		}

		public enum Residents
		{
			None,
			Map,
			Combat,
			Both
		}

		public string Eid { get; private set; }
		public string FilePath { get; private set; }
		public string SoundLabel { get; private set; }
		public Types Type { get; private set; }
		public float DelayTime { get; private set; }
		public float WaitTime { get; private set; }
		public float ShakeTime { get; private set; }
		public float ShakeMagnitude { get; private set; }
		public Residents Resident { get; private set; }

		private string[] m_FilePaths;
		private static BindHolder s_Binder = new BindHolder();
		public static void Load()
		{
			StructData<EffectData>.Load("Effect", "エフェクト一覧", null);
		}

		public override void OnBuild()
		{
			m_FilePaths = new string[2];
			m_FilePaths[0] = FilePath?.Replace("Combat", "BMap");
			m_FilePaths[1] = FilePath?.Replace("BMap", "Combat");
		}

		public string GetPath(Modes mode)
		{
			return m_FilePaths[(int)mode];
		}

		public ResourceObject PlayBmap(GameObject parent)
		{
			return Play(Modes.Bmap, parent);
		}

		public ResourceObject Play(Modes mode, GameObject parent, float delayTime = 0f)
		{
			string path = m_FilePaths[(int)mode];
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}

			ResourceObject resourceObject = ResourceObject.CreateAsync(path, parent);
			if (resourceObject == null)
			{
				return resourceObject;
			}

			if (!string.IsNullOrEmpty(SoundLabel) && !Fade.IsFadeOut() && (mode != Modes.Bmap || !SingletonProcInst<CombatSequence>.Instance))
			{
				resourceObject.SetSound(SoundLabel);
			}

			if (ShakeTime > 0f)
			{
				resourceObject.SetStartCallback(delegate
				{
					MapCamera.EffectShake(ShakeTime, ShakeMagnitude);
				});
			}

			if (Type == Types.Once)
			{
				resourceObject.SetLife(10f);
			}

			resourceObject.SetDelayTime(DelayTime + delayTime);
			resourceObject.TryBind(s_Binder, WaitTime);
			return resourceObject;
		}

		public EffectData()
		{
		}
	}
}
