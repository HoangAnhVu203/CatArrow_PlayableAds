using UnityEngine;

namespace Spine.Unity.Examples
{
	[DisallowMultipleComponent]
	public class SetRigidbodySolverIterations : MonoBehaviour
	{
		public int solverIterations = 30;

		private void Awake()
		{
			Rigidbody[] rigidbodies = GetComponentsInChildren<Rigidbody>();
			Rigidbody[] array = rigidbodies;
			foreach (Rigidbody rb in array)
			{
				rb.solverIterations = solverIterations;
			}
		}
	}
}
