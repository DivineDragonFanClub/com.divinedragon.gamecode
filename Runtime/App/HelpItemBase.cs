using UnityEngine;

namespace App
{
	public abstract class HelpItemBase : MonoBehaviour
	{

		public abstract void SetContents(HelpParamSetter setter);
		public abstract bool IsValid();
	}
}
