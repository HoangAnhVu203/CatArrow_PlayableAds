using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyTargetController : MonoBehaviour
	{
		public SkeletonAnimation skeletonAnimation;

		[SpineBone("", "skeletonAnimation", true, false)]
		public string boneName;

		public Camera cam;

		private Bone bone;

		private void OnValidate()
		{
			if (skeletonAnimation == null)
			{
				skeletonAnimation = GetComponent<SkeletonAnimation>();
			}
		}

		private void Start()
		{
			bone = skeletonAnimation.Skeleton.FindBone(boneName);
		}

		private void Update()
		{
			Vector3 mousePosition = Input.mousePosition;
			Vector3 worldMousePosition = cam.ScreenToWorldPoint(mousePosition);
			Vector3 skeletonSpacePoint = skeletonAnimation.transform.InverseTransformPoint(worldMousePosition);
			skeletonSpacePoint.x *= skeletonAnimation.Skeleton.ScaleX;
			skeletonSpacePoint.y *= skeletonAnimation.Skeleton.ScaleY;
			bone.SetLocalPosition(skeletonSpacePoint);
		}
	}
}
