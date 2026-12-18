using UnityEngine;

namespace RootMotion
{
	public class SolverManager : MonoBehaviour
	{
		public bool fixTransforms;
		private Animator animator;
		private Animation legacy;
		private bool updateFrame;
		private bool componentInitiated;
		private bool skipSolverUpdate;
		private bool animatePhysics
		{
			get
			{
				if (animator != null)
				{
					return animator.updateMode == AnimatorUpdateMode.AnimatePhysics;
				}

				if (legacy != null)
				{
					return legacy.animatePhysics;
				}

				return false;
			}
		}

		private bool isAnimated
		{
			get
			{
				return animator != null || legacy != null;
			}
		}

		protected virtual void InitiateSolver()
		{
		}

		protected virtual void UpdateSolver()
		{
		}

		protected virtual void FixTransforms()
		{
		}

		private void OnDisable()
		{
			if (Application.isPlaying)
			{
				Initiate();
			}
		}

		private void Start()
		{
			Initiate();
		}

		private void Initiate()
		{
			if (!componentInitiated)
			{
				FindAnimatorRecursive(base.transform, true);
				InitiateSolver();
				componentInitiated = true;
			}
		}

		private void Update()
		{
			if (!skipSolverUpdate && !animatePhysics && fixTransforms)
			{
				FixTransforms();
			}
		}

		private void FindAnimatorRecursive(Transform t, bool findInChildren)
		{
			if (isAnimated)
			{
				return;
			}

			animator = t.GetComponent<Animator>();
			legacy = t.GetComponent<Animation>();
			if (isAnimated)
			{
				return;
			}

			if (animator == null && findInChildren)
			{
				animator = t.GetComponentInChildren<Animator>();
			}

			if (legacy == null && findInChildren)
			{
				legacy = t.GetComponentInChildren<Animation>();
			}

			if (!isAnimated && t.parent != null)
			{
				FindAnimatorRecursive(t.parent, false);
			}
		}

		private void FixedUpdate()
		{
			if (skipSolverUpdate)
			{
				skipSolverUpdate = false;
			}

			updateFrame = true;
			if (animatePhysics && fixTransforms)
			{
				FixTransforms();
			}
		}

		private void LateUpdate()
		{
			if (skipSolverUpdate)
			{
				return;
			}

			if (animatePhysics)
			{
				if (!updateFrame)
				{
					return;
				}
			}
			else
			{
				updateFrame = true;
			}

			updateFrame = false;
			UpdateSolver();
		}

		public SolverManager()
		{
			fixTransforms = true;
		}
	}
}
