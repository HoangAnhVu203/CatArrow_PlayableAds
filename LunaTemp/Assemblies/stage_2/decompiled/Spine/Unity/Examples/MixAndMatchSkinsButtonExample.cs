using UnityEngine;
using UnityEngine.UI;

namespace Spine.Unity.Examples
{
	public class MixAndMatchSkinsButtonExample : MonoBehaviour
	{
		public SkeletonDataAsset skeletonDataAsset;

		public MixAndMatchSkinsExample skinsSystem;

		[SpineSkin("", "skeletonDataAsset", true, false, false)]
		public string itemSkin;

		public MixAndMatchSkinsExample.ItemType itemType;

		private void Start()
		{
			Button button = GetComponent<Button>();
			button.onClick.AddListener(delegate
			{
				skinsSystem.Equip(itemSkin, itemType);
			});
		}
	}
}
