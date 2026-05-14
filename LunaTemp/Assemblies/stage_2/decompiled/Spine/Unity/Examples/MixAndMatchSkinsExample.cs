using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class MixAndMatchSkinsExample : MonoBehaviour
	{
		public enum ItemType
		{
			Cloth,
			Pants,
			Bag,
			Hat
		}

		[SpineSkin("", "", true, false, false)]
		public string baseSkin = "skin-base";

		[SpineSkin("", "", true, false, false)]
		public string eyelidsSkin = "eyelids/girly";

		[SpineSkin("", "", true, false, false)]
		public string[] hairSkins = new string[5] { "hair/brown", "hair/blue", "hair/pink", "hair/short-red", "hair/long-blue-with-scarf" };

		public int activeHairIndex = 0;

		[SpineSkin("", "", true, false, false)]
		public string[] eyesSkins = new string[3] { "eyes/violet", "eyes/green", "eyes/yellow" };

		public int activeEyesIndex = 0;

		[SpineSkin("", "", true, false, false)]
		public string[] noseSkins = new string[2] { "nose/short", "nose/long" };

		public int activeNoseIndex = 0;

		[SpineSkin("", "", true, false, false)]
		public string clothesSkin = "clothes/hoodie-orange";

		[SpineSkin("", "", true, false, false)]
		public string pantsSkin = "legs/pants-jeans";

		[SpineSkin("", "", true, false, false)]
		public string bagSkin = "";

		[SpineSkin("", "", true, false, false)]
		public string hatSkin = "accessories/hat-red-yellow";

		private SkeletonAnimation skeletonAnimation;

		private Skin characterSkin;

		public Material runtimeMaterial;

		public Texture2D runtimeAtlas;

		private void Awake()
		{
			skeletonAnimation = GetComponent<SkeletonAnimation>();
		}

		private void Start()
		{
			UpdateCharacterSkin();
			UpdateCombinedSkin();
		}

		public void NextHairSkin()
		{
			activeHairIndex = (activeHairIndex + 1) % hairSkins.Length;
			UpdateCharacterSkin();
			UpdateCombinedSkin();
		}

		public void PrevHairSkin()
		{
			activeHairIndex = (activeHairIndex + hairSkins.Length - 1) % hairSkins.Length;
			UpdateCharacterSkin();
			UpdateCombinedSkin();
		}

		public void NextEyesSkin()
		{
			activeEyesIndex = (activeEyesIndex + 1) % eyesSkins.Length;
			UpdateCharacterSkin();
			UpdateCombinedSkin();
		}

		public void PrevEyesSkin()
		{
			activeEyesIndex = (activeEyesIndex + eyesSkins.Length - 1) % eyesSkins.Length;
			UpdateCharacterSkin();
			UpdateCombinedSkin();
		}

		public void NextNoseSkin()
		{
			activeNoseIndex = (activeNoseIndex + 1) % noseSkins.Length;
			UpdateCharacterSkin();
			UpdateCombinedSkin();
		}

		public void PrevNoseSkin()
		{
			activeNoseIndex = (activeNoseIndex + noseSkins.Length - 1) % noseSkins.Length;
			UpdateCharacterSkin();
			UpdateCombinedSkin();
		}

		public void Equip(string itemSkin, ItemType itemType)
		{
			switch (itemType)
			{
			case ItemType.Cloth:
				clothesSkin = itemSkin;
				break;
			case ItemType.Pants:
				pantsSkin = itemSkin;
				break;
			case ItemType.Bag:
				bagSkin = itemSkin;
				break;
			case ItemType.Hat:
				hatSkin = itemSkin;
				break;
			}
			UpdateCombinedSkin();
		}

		public void OptimizeSkin()
		{
			Skin previousSkin = skeletonAnimation.Skeleton.Skin;
			if ((bool)runtimeMaterial)
			{
				Object.Destroy(runtimeMaterial);
			}
			if ((bool)runtimeAtlas)
			{
				Object.Destroy(runtimeAtlas);
			}
			Skin repackedSkin = previousSkin.GetRepackedSkin("Repacked skin", skeletonAnimation.SkeletonDataAsset.atlasAssets[0].PrimaryMaterial, out runtimeMaterial, out runtimeAtlas);
			previousSkin.Clear();
			skeletonAnimation.Skeleton.Skin = repackedSkin;
			skeletonAnimation.Skeleton.SetSlotsToSetupPose();
			skeletonAnimation.AnimationState.Apply(skeletonAnimation.Skeleton);
			AtlasUtilities.ClearCache();
			Resources.UnloadUnusedAssets();
		}

		private void UpdateCharacterSkin()
		{
			Skeleton skeleton = skeletonAnimation.Skeleton;
			SkeletonData skeletonData = skeleton.Data;
			characterSkin = new Skin("character-base");
			characterSkin.AddSkin(skeletonData.FindSkin(baseSkin));
			characterSkin.AddSkin(skeletonData.FindSkin(noseSkins[activeNoseIndex]));
			characterSkin.AddSkin(skeletonData.FindSkin(eyelidsSkin));
			characterSkin.AddSkin(skeletonData.FindSkin(eyesSkins[activeEyesIndex]));
			characterSkin.AddSkin(skeletonData.FindSkin(hairSkins[activeHairIndex]));
		}

		private void AddEquipmentSkinsTo(Skin combinedSkin)
		{
			Skeleton skeleton = skeletonAnimation.Skeleton;
			SkeletonData skeletonData = skeleton.Data;
			combinedSkin.AddSkin(skeletonData.FindSkin(clothesSkin));
			combinedSkin.AddSkin(skeletonData.FindSkin(pantsSkin));
			if (!string.IsNullOrEmpty(bagSkin))
			{
				combinedSkin.AddSkin(skeletonData.FindSkin(bagSkin));
			}
			if (!string.IsNullOrEmpty(hatSkin))
			{
				combinedSkin.AddSkin(skeletonData.FindSkin(hatSkin));
			}
		}

		private void UpdateCombinedSkin()
		{
			Skeleton skeleton = skeletonAnimation.Skeleton;
			Skin resultCombinedSkin = new Skin("character-combined");
			resultCombinedSkin.AddSkin(characterSkin);
			AddEquipmentSkinsTo(resultCombinedSkin);
			skeleton.SetSkin(resultCombinedSkin);
			skeleton.SetSlotsToSetupPose();
		}
	}
}
