using System;
using System.Collections.Generic;

namespace Spine.Unity.Examples
{
	public class AnimationMatchModifierAsset : SkeletonDataModifierAsset
	{
		public static class AnimationTools
		{
			public static void MatchAnimationTimelines(IEnumerable<Animation> animations, SkeletonData skeletonData)
			{
				if (animations == null)
				{
					return;
				}
				if (skeletonData == null)
				{
					throw new ArgumentNullException("skeletonData", "Timelines can't be matched without a SkeletonData source.");
				}
				Dictionary<int, Timeline> timelineDictionary = new Dictionary<int, Timeline>();
				foreach (Animation animation2 in animations)
				{
					foreach (Timeline timeline2 in animation2.Timelines)
					{
						if (!(timeline2 is EventTimeline))
						{
							int propertyID2 = timeline2.PropertyId;
							if (!timelineDictionary.ContainsKey(propertyID2))
							{
								timelineDictionary.Add(propertyID2, GetFillerTimeline(timeline2, skeletonData));
							}
						}
					}
				}
				List<int> idsToMatch = new List<int>(timelineDictionary.Keys);
				HashSet<int> currentAnimationIDs = new HashSet<int>();
				foreach (Animation animation in animations)
				{
					currentAnimationIDs.Clear();
					foreach (Timeline timeline in animation.Timelines)
					{
						if (!(timeline is EventTimeline))
						{
							currentAnimationIDs.Add(timeline.PropertyId);
						}
					}
					ExposedList<Timeline> animationTimelines = animation.Timelines;
					foreach (int propertyID in idsToMatch)
					{
						if (!currentAnimationIDs.Contains(propertyID))
						{
							animationTimelines.Add(timelineDictionary[propertyID]);
						}
					}
				}
				timelineDictionary.Clear();
				timelineDictionary = null;
				idsToMatch.Clear();
				idsToMatch = null;
				currentAnimationIDs.Clear();
				currentAnimationIDs = null;
			}

			private static Timeline GetFillerTimeline(Timeline timeline, SkeletonData skeletonData)
			{
				if (timeline is RotateTimeline)
				{
					return GetFillerTimeline((RotateTimeline)timeline, skeletonData);
				}
				if (timeline is TranslateTimeline)
				{
					return GetFillerTimeline((TranslateTimeline)timeline, skeletonData);
				}
				if (timeline is ScaleTimeline)
				{
					return GetFillerTimeline((ScaleTimeline)timeline, skeletonData);
				}
				if (timeline is ShearTimeline)
				{
					return GetFillerTimeline((ShearTimeline)timeline, skeletonData);
				}
				if (timeline is AttachmentTimeline)
				{
					return GetFillerTimeline((AttachmentTimeline)timeline, skeletonData);
				}
				if (timeline is ColorTimeline)
				{
					return GetFillerTimeline((ColorTimeline)timeline, skeletonData);
				}
				if (timeline is TwoColorTimeline)
				{
					return GetFillerTimeline((TwoColorTimeline)timeline, skeletonData);
				}
				if (timeline is DeformTimeline)
				{
					return GetFillerTimeline((DeformTimeline)timeline, skeletonData);
				}
				if (timeline is DrawOrderTimeline)
				{
					return GetFillerTimeline((DrawOrderTimeline)timeline, skeletonData);
				}
				if (timeline is IkConstraintTimeline)
				{
					return GetFillerTimeline((IkConstraintTimeline)timeline, skeletonData);
				}
				if (timeline is TransformConstraintTimeline)
				{
					return GetFillerTimeline((TransformConstraintTimeline)timeline, skeletonData);
				}
				if (timeline is PathConstraintPositionTimeline)
				{
					return GetFillerTimeline((PathConstraintPositionTimeline)timeline, skeletonData);
				}
				if (timeline is PathConstraintSpacingTimeline)
				{
					return GetFillerTimeline((PathConstraintSpacingTimeline)timeline, skeletonData);
				}
				if (timeline is PathConstraintMixTimeline)
				{
					return GetFillerTimeline((PathConstraintMixTimeline)timeline, skeletonData);
				}
				return null;
			}

			private static RotateTimeline GetFillerTimeline(RotateTimeline timeline, SkeletonData skeletonData)
			{
				RotateTimeline t = new RotateTimeline(1);
				t.BoneIndex = timeline.BoneIndex;
				t.SetFrame(0, 0f, 0f);
				return t;
			}

			private static TranslateTimeline GetFillerTimeline(TranslateTimeline timeline, SkeletonData skeletonData)
			{
				TranslateTimeline t = new TranslateTimeline(1);
				t.BoneIndex = timeline.BoneIndex;
				t.SetFrame(0, 0f, 0f, 0f);
				return t;
			}

			private static ScaleTimeline GetFillerTimeline(ScaleTimeline timeline, SkeletonData skeletonData)
			{
				ScaleTimeline t = new ScaleTimeline(1);
				t.BoneIndex = timeline.BoneIndex;
				t.SetFrame(0, 0f, 0f, 0f);
				return t;
			}

			private static ShearTimeline GetFillerTimeline(ShearTimeline timeline, SkeletonData skeletonData)
			{
				ShearTimeline t = new ShearTimeline(1);
				t.BoneIndex = timeline.BoneIndex;
				t.SetFrame(0, 0f, 0f, 0f);
				return t;
			}

			private static AttachmentTimeline GetFillerTimeline(AttachmentTimeline timeline, SkeletonData skeletonData)
			{
				AttachmentTimeline t = new AttachmentTimeline(1);
				t.SlotIndex = timeline.SlotIndex;
				SlotData slotData = skeletonData.Slots.Items[t.SlotIndex];
				t.SetFrame(0, 0f, slotData.AttachmentName);
				return t;
			}

			private static ColorTimeline GetFillerTimeline(ColorTimeline timeline, SkeletonData skeletonData)
			{
				ColorTimeline t = new ColorTimeline(1);
				t.SlotIndex = timeline.SlotIndex;
				SlotData slotData = skeletonData.Slots.Items[t.SlotIndex];
				t.SetFrame(0, 0f, slotData.R, slotData.G, slotData.B, slotData.A);
				return t;
			}

			private static TwoColorTimeline GetFillerTimeline(TwoColorTimeline timeline, SkeletonData skeletonData)
			{
				TwoColorTimeline t = new TwoColorTimeline(1);
				t.SlotIndex = timeline.SlotIndex;
				SlotData slotData = skeletonData.Slots.Items[t.SlotIndex];
				t.SetFrame(0, 0f, slotData.R, slotData.G, slotData.B, slotData.A, slotData.R2, slotData.G2, slotData.B2);
				return t;
			}

			private static DeformTimeline GetFillerTimeline(DeformTimeline timeline, SkeletonData skeletonData)
			{
				DeformTimeline t = new DeformTimeline(1);
				t.SlotIndex = timeline.SlotIndex;
				t.Attachment = timeline.Attachment;
				if (t.Attachment.IsWeighted())
				{
					t.SetFrame(0, 0f, new float[t.Attachment.Vertices.Length]);
				}
				else
				{
					t.SetFrame(0, 0f, t.Attachment.Vertices.Clone() as float[]);
				}
				return t;
			}

			private static DrawOrderTimeline GetFillerTimeline(DrawOrderTimeline timeline, SkeletonData skeletonData)
			{
				DrawOrderTimeline t = new DrawOrderTimeline(1);
				t.SetFrame(0, 0f, null);
				return t;
			}

			private static IkConstraintTimeline GetFillerTimeline(IkConstraintTimeline timeline, SkeletonData skeletonData)
			{
				IkConstraintTimeline t = new IkConstraintTimeline(1);
				IkConstraintData ikConstraintData = skeletonData.IkConstraints.Items[timeline.IkConstraintIndex];
				t.SetFrame(0, 0f, ikConstraintData.Mix, ikConstraintData.Softness, ikConstraintData.BendDirection, ikConstraintData.Compress, ikConstraintData.Stretch);
				return t;
			}

			private static TransformConstraintTimeline GetFillerTimeline(TransformConstraintTimeline timeline, SkeletonData skeletonData)
			{
				TransformConstraintTimeline t = new TransformConstraintTimeline(1);
				TransformConstraintData data = skeletonData.TransformConstraints.Items[timeline.TransformConstraintIndex];
				t.SetFrame(0, 0f, data.RotateMix, data.TranslateMix, data.ScaleMix, data.ShearMix);
				return t;
			}

			private static PathConstraintPositionTimeline GetFillerTimeline(PathConstraintPositionTimeline timeline, SkeletonData skeletonData)
			{
				PathConstraintPositionTimeline t = new PathConstraintPositionTimeline(1);
				PathConstraintData data = skeletonData.PathConstraints.Items[timeline.PathConstraintIndex];
				t.SetFrame(0, 0f, data.Position);
				return t;
			}

			private static PathConstraintSpacingTimeline GetFillerTimeline(PathConstraintSpacingTimeline timeline, SkeletonData skeletonData)
			{
				PathConstraintSpacingTimeline t = new PathConstraintSpacingTimeline(1);
				PathConstraintData data = skeletonData.PathConstraints.Items[timeline.PathConstraintIndex];
				t.SetFrame(0, 0f, data.Spacing);
				return t;
			}

			private static PathConstraintMixTimeline GetFillerTimeline(PathConstraintMixTimeline timeline, SkeletonData skeletonData)
			{
				PathConstraintMixTimeline t = new PathConstraintMixTimeline(1);
				PathConstraintData data = skeletonData.PathConstraints.Items[timeline.PathConstraintIndex];
				t.SetFrame(0, 0f, data.RotateMix, data.TranslateMix);
				return t;
			}
		}

		public bool matchAllAnimations = true;

		public override void Apply(SkeletonData skeletonData)
		{
			if (matchAllAnimations)
			{
				AnimationTools.MatchAnimationTimelines(skeletonData.Animations, skeletonData);
			}
		}
	}
}
