using System.Collections;
using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class MixAndMatch : MonoBehaviour
	{
		[SpineSkin("", "", true, false, false)]
		public string templateAttachmentsSkin = "base";

		public Material sourceMaterial;

		[Header("Visor")]
		public Sprite visorSprite;

		[SpineSlot("", "", false, true, false)]
		public string visorSlot;

		[SpineAttachment(true, false, false, "visorSlot", "", "baseSkinName", true, false)]
		public string visorKey = "goggles";

		[Header("Gun")]
		public Sprite gunSprite;

		[SpineSlot("", "", false, true, false)]
		public string gunSlot;

		[SpineAttachment(true, false, false, "gunSlot", "", "baseSkinName", true, false)]
		public string gunKey = "gun";

		[Header("Runtime Repack")]
		public bool repack = true;

		public BoundingBoxFollower bbFollower;

		[Header("Do not assign")]
		public Texture2D runtimeAtlas;

		public Material runtimeMaterial;

		private Skin customSkin;

		private void OnValidate()
		{
			if (sourceMaterial == null)
			{
				SkeletonAnimation skeletonAnimation = GetComponent<SkeletonAnimation>();
				if (skeletonAnimation != null)
				{
					sourceMaterial = skeletonAnimation.SkeletonDataAsset.atlasAssets[0].PrimaryMaterial;
				}
			}
		}

		private IEnumerator Start()
		{
			yield return new WaitForSeconds(1f);
			Apply();
		}

		private void Apply()
		{
			SkeletonAnimation skeletonAnimation = GetComponent<SkeletonAnimation>();
			Skeleton skeleton = skeletonAnimation.Skeleton;
			customSkin = customSkin ?? new Skin("custom skin");
			Skin templateSkin = skeleton.Data.FindSkin(templateAttachmentsSkin);
			int visorSlotIndex = skeleton.FindSlotIndex(visorSlot);
			Attachment templateAttachment = templateSkin.GetAttachment(visorSlotIndex, visorKey);
			Attachment newAttachment = templateAttachment.GetRemappedClone(visorSprite, sourceMaterial, true, true, false, false);
			customSkin.SetAttachment(visorSlotIndex, visorKey, newAttachment);
			int gunSlotIndex = skeleton.FindSlotIndex(gunSlot);
			Attachment templateGun = templateSkin.GetAttachment(gunSlotIndex, gunKey);
			Attachment newGun = templateGun.GetRemappedClone(gunSprite, sourceMaterial, true, true, false, false);
			if (newGun != null)
			{
				customSkin.SetAttachment(gunSlotIndex, gunKey, newGun);
			}
			if (repack)
			{
				Skin repackedSkin = new Skin("repacked skin");
				repackedSkin.AddAttachments(skeleton.Data.DefaultSkin);
				repackedSkin.AddAttachments(customSkin);
				if ((bool)runtimeMaterial)
				{
					Object.Destroy(runtimeMaterial);
				}
				if ((bool)runtimeAtlas)
				{
					Object.Destroy(runtimeAtlas);
				}
				repackedSkin = repackedSkin.GetRepackedSkin("repacked skin", sourceMaterial, out runtimeMaterial, out runtimeAtlas);
				skeleton.SetSkin(repackedSkin);
				if (bbFollower != null)
				{
					bbFollower.Initialize(true);
				}
			}
			else
			{
				skeleton.SetSkin(customSkin);
			}
			skeleton.SetSlotsToSetupPose();
			skeletonAnimation.Update(0f);
			AtlasUtilities.ClearCache();
			Resources.UnloadUnusedAssets();
		}
	}
}
