using UnityEngine;

namespace App
{
	public class TextAssetBundle : IRawAssetBundle<TextAsset>
	{
		public byte[] Bytes { get; private set; }

		public TextAssetBundle(string path) : base(path)
		{
		}

		protected override void OnLoad()
		{
			if (Asset.bytes != null)
			{
				Bytes = Asset.bytes;
			}
		}

		protected override void OnUnload()
		{
			Bytes = null;
		}
	}
}
