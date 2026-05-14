using System;
using System.Collections.Generic;
using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class EquipSystemExample : MonoBehaviour, IHasSkeletonDataAsset
	{
		[Serializable]
		public class EquipHook
		{
			public EquipType type;

			[SpineSlot("", "", false, true, false)]
			public string slot;

			[SpineSkin("", "", true, false, false)]
			public string templateSkin;

			[SpineAttachment(true, false, false, "", "", "templateSkin", true, false)]
			public string templateAttachment;
		}

		public enum EquipType
		{
			Gun,
			Goggles
		}

		public SkeletonDataAsset skeletonDataAsset;

		public Material sourceMaterial;

		public bool applyPMA = true;

		public List<EquipHook> equippables = new List<EquipHook>();

		public EquipsVisualsComponentExample target;

		public Dictionary<EquipAssetExample, Attachment> cachedAttachments = new Dictionary<EquipAssetExample, Attachment>();

		SkeletonDataAsset IHasSkeletonDataAsset.SkeletonDataAsset => skeletonDataAsset;

		public void Equip(EquipAssetExample asset)
		{
			EquipType equipType = asset.equipType;
			EquipHook howToEquip = equippables.Find((EquipHook x) => x.type == equipType);
			SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(true);
			int slotIndex = skeletonData.FindSlotIndex(howToEquip.slot);
			Attachment attachment = GenerateAttachmentFromEquipAsset(asset, slotIndex, howToEquip.templateSkin, howToEquip.templateAttachment);
			target.Equip(slotIndex, howToEquip.templateAttachment, attachment);
		}

		private Attachment GenerateAttachmentFromEquipAsset(EquipAssetExample asset, int slotIndex, string templateSkinName, string templateAttachmentName)
		{
			cachedAttachments.TryGetValue(asset, out var attachment);
			if (attachment == null)
			{
				SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(true);
				Skin templateSkin = skeletonData.FindSkin(templateSkinName);
				Attachment templateAttachment = templateSkin.GetAttachment(slotIndex, templateAttachmentName);
				attachment = templateAttachment.GetRemappedClone(asset.sprite, sourceMaterial, applyPMA);
				cachedAttachments.Add(asset, attachment);
			}
			return attachment;
		}

		public void Done()
		{
			target.OptimizeSkin();
		}
	}
}
