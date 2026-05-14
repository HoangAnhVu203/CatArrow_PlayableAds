using UnityEngine;

namespace Spine.Unity.Examples
{
	public class OutlineSkeletonGraphic : MonoBehaviour
	{
		public SkeletonGraphic skeletonGraphic;

		public Material materialWithoutOutline;

		public Material materialWithOutline;

		private void OnEnable()
		{
			if (skeletonGraphic == null)
			{
				skeletonGraphic = GetComponent<SkeletonGraphic>();
			}
		}

		public void EnableOutlineRendering()
		{
			skeletonGraphic.material = materialWithOutline;
		}

		public void DisableOutlineRendering()
		{
			skeletonGraphic.material = materialWithoutOutline;
		}
	}
}
