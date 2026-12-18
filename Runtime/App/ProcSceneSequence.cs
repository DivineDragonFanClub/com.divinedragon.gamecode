using UnityEngine.SceneManagement;

namespace App
{
	public abstract class ProcSceneSequence<T> : SingletonProcInst<T> where T : ProcSceneSequence<T>
	{
	}
}
