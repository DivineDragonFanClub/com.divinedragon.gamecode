using System;
using UnityEngine;
using UnityEngine.UI;

namespace App
{
	[Serializable]
	public class ForceTextureSetter
	{
		public Image m_image;
		public Sprite m_playerTexture;
		public Sprite m_enemyTexture;
		public Sprite m_allyTexture;
		public Sprite m_f4thTexture;
		public void SetTexture(Force.Type type)
		{
			if (m_image == null)
			{
				return;
			}

			switch (type)
			{
				case Force.Type.Player:
					m_image.sprite = m_playerTexture;
					break;
				case Force.Type.Enemy:
					m_image.sprite = m_enemyTexture;
					break;
				case Force.Type.Ally:
				{
					MapSituation instance = SingletonClass<MapSituation>.Instance;
					Force.Type? group = null;
					if (instance != null)
					{
						group = instance.GetGroup(Force.Type.Ally);
					}

					if (group.HasValue && group.GetValueOrDefault() == Force.Type.Player)
					{
						m_image.sprite = m_allyTexture;
					}
					else
					{
						m_image.sprite = m_f4thTexture;
					}

					break;
				}
			}
		}

		public ForceTextureSetter()
		{
		}
	}
}
