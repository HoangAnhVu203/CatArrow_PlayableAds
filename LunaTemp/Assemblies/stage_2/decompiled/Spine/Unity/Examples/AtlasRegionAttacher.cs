using System;
using System.Collections.Generic;
using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class AtlasRegionAttacher : MonoBehaviour
	{
		[Serializable]
		public class SlotRegionPair
		{
			[SpineSlot("", "", false, true, false)]
			public string slot;

			[SpineAtlasRegion("")]
			public string region;
		}

		[SerializeField]
		protected SpineAtlasAsset atlasAsset;

		[SerializeField]
		protected bool inheritProperties = true;

		[SerializeField]
		protected List<SlotRegionPair> attachments = new List<SlotRegionPair>();

		private Atlas atlas;

		private void Awake()
		{
			SkeletonRenderer skeletonRenderer = GetComponent<SkeletonRenderer>();
			skeletonRenderer.OnRebuild += Apply;
			if (skeletonRenderer.valid)
			{
				Apply(skeletonRenderer);
			}
		}

		private void Apply(SkeletonRenderer skeletonRenderer)
		{
			if (!base.enabled)
			{
				return;
			}
			atlas = atlasAsset.GetAtlas();
			if (atlas == null)
			{
				return;
			}
			float scale = skeletonRenderer.skeletonDataAsset.scale;
			foreach (SlotRegionPair entry in attachments)
			{
				Slot slot = skeletonRenderer.Skeleton.FindSlot(entry.slot);
				Attachment originalAttachment = slot.Attachment;
				AtlasRegion region = atlas.FindRegion(entry.region);
				if (region == null)
				{
					slot.Attachment = null;
				}
				else if (!inheritProperties || originalAttachment == null)
				{
					RegionAttachment newRegionAttachment = (RegionAttachment)(slot.Attachment = region.ToRegionAttachment(region.name, scale));
				}
				else
				{
					slot.Attachment = originalAttachment.GetRemappedClone(region, true, true, scale);
				}
			}
		}
	}
}
