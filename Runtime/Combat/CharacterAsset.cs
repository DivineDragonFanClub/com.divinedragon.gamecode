using System;
using UnityEngine;

namespace Combat
{
	[Serializable]
	public sealed class CharacterAsset : CharacterAssetT<UnityEngine.Object>
	{
		public CharacterAsset(AssetType assetType) : base(assetType)
		{
		}

		public CharacterAsset(CharacterAsset rhs)
		{
			if (rhs != null && rhs != this)
			{
				Dispose();
				Name = rhs.Name;
				m_AddrPath = rhs.m_AddrPath;
				if (IsLoadable)
				{
					LoadAsync(null);
				}
			}
		}

		public void ChangeNML(char mode)
		{
			if (Name.IsNull())
			{
				return;
			}

			string aoc = Name;
			Name = AnimsetName.ChangeNML(aoc, mode);
			m_AddrPath = "";
			if (Name == aoc)
			{
				return;
			}

			if (FileExists())
			{
				Dispose();
				m_AddrPath = null;
			}
			else
			{
				Name = aoc;
				m_AddrPath = "";
			}
		}
	}
}
