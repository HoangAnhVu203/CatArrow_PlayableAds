using System.Collections.Generic;
using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpriteAttacher : MonoBehaviour
	{
		public const string DefaultPMAShader = "Spine/Skeleton";

		public const string DefaultStraightAlphaShader = "Sprites/Default";

		public bool attachOnStart = true;

		public bool overrideAnimation = true;

		public Sprite sprite;

		[SpineSlot("", "", false, true, false)]
		public string slot;

		private RegionAttachment attachment;

		private Slot spineSlot;

		private bool applyPMA;

		private static Dictionary<Texture, AtlasPage> atlasPageCache;

		private static AtlasPage GetPageFor(Texture texture, Shader shader)
		{
			if (atlasPageCache == null)
			{
				atlasPageCache = new Dictionary<Texture, AtlasPage>();
			}
			atlasPageCache.TryGetValue(texture, out var atlasPage);
			if (atlasPage == null)
			{
				Material newMaterial = new Material(shader);
				atlasPage = newMaterial.ToSpineAtlasPage();
				atlasPageCache[texture] = atlasPage;
			}
			return atlasPage;
		}

		private void Start()
		{
			Initialize(false);
			if (attachOnStart)
			{
				Attach();
			}
		}

		private void AnimationOverrideSpriteAttach(ISkeletonAnimation animated)
		{
			if (overrideAnimation && base.isActiveAndEnabled)
			{
				Attach();
			}
		}

		public void Initialize(bool overwrite = true)
		{
			if (!overwrite && attachment != null)
			{
				return;
			}
			ISkeletonComponent skeletonComponent = GetComponent<ISkeletonComponent>();
			SkeletonRenderer skeletonRenderer = skeletonComponent as SkeletonRenderer;
			if (skeletonRenderer != null)
			{
				applyPMA = skeletonRenderer.pmaVertexColors;
			}
			else
			{
				SkeletonGraphic skeletonGraphic = skeletonComponent as SkeletonGraphic;
				if (skeletonGraphic != null)
				{
					applyPMA = skeletonGraphic.MeshGenerator.settings.pmaVertexColors;
				}
			}
			if (overrideAnimation && skeletonComponent is ISkeletonAnimation animatedSkeleton)
			{
				animatedSkeleton.UpdateComplete -= AnimationOverrideSpriteAttach;
				animatedSkeleton.UpdateComplete += AnimationOverrideSpriteAttach;
			}
			spineSlot = spineSlot ?? skeletonComponent.Skeleton.FindSlot(slot);
			Shader attachmentShader = (applyPMA ? Shader.Find("Spine/Skeleton") : Shader.Find("Sprites/Default"));
			if (sprite == null)
			{
				attachment = null;
			}
			else
			{
				attachment = (applyPMA ? sprite.ToRegionAttachmentPMAClone(attachmentShader) : sprite.ToRegionAttachment(GetPageFor(sprite.texture, attachmentShader)));
			}
		}

		private void OnDestroy()
		{
			ISkeletonAnimation animatedSkeleton = GetComponent<ISkeletonAnimation>();
			if (animatedSkeleton != null)
			{
				animatedSkeleton.UpdateComplete -= AnimationOverrideSpriteAttach;
			}
		}

		public void Attach()
		{
			if (spineSlot != null)
			{
				spineSlot.Attachment = attachment;
			}
		}
	}
}
