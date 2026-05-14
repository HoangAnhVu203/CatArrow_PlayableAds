using System.Collections;
using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class MixAndMatchGraphic : MonoBehaviour
	{
		[SpineSkin("", "", true, false, false)]
		public string baseSkinName = "base";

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

		[Header("Runtime Repack Required!!")]
		public bool repack = true;

		[Header("Do not assign")]
		public Texture2D runtimeAtlas;

		public Material runtimeMaterial;

		private Skin customSkin;

		private void OnValidate()
		{
			if (sourceMaterial == null)
			{
				SkeletonGraphic skeletonGraphic = GetComponent<SkeletonGraphic>();
				if (skeletonGraphic != null)
				{
					sourceMaterial = skeletonGraphic.SkeletonDataAsset.atlasAssets[0].PrimaryMaterial;
				}
			}
		}

		private IEnumerator Start()
		{
			yield return new WaitForSeconds(1f);
			Apply();
		}

		[ContextMenu("Apply")]
		private void Apply()
		{
			SkeletonGraphic skeletonGraphic = GetComponent<SkeletonGraphic>();
			Skeleton skeleton = skeletonGraphic.Skeleton;
			customSkin = customSkin ?? new Skin("custom skin");
			Skin baseSkin = skeleton.Data.FindSkin(baseSkinName);
			int visorSlotIndex = skeleton.FindSlotIndex(visorSlot);
			Attachment baseAttachment = baseSkin.GetAttachment(visorSlotIndex, visorKey);
			Attachment newAttachment = baseAttachment.GetRemappedClone(visorSprite, sourceMaterial);
			customSkin.SetAttachment(visorSlotIndex, visorKey, newAttachment);
			int gunSlotIndex = skeleton.FindSlotIndex(gunSlot);
			Attachment baseGun = baseSkin.GetAttachment(gunSlotIndex, gunKey);
			Attachment newGun = baseGun.GetRemappedClone(gunSprite, sourceMaterial);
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
			}
			else
			{
				skeleton.SetSkin(customSkin);
			}
			skeleton.SetToSetupPose();
			skeletonGraphic.Update(0f);
			skeletonGraphic.OverrideTexture = runtimeAtlas;
			AtlasUtilities.ClearCache();
			Resources.UnloadUnusedAssets();
		}
	}
}
