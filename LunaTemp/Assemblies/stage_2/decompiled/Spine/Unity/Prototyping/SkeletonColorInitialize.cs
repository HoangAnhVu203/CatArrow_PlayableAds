using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Prototyping
{
	public class SkeletonColorInitialize : MonoBehaviour
	{
		[Serializable]
		public class SlotSettings
		{
			[SpineSlot("", "", false, true, false)]
			public string slot = string.Empty;

			public Color color = Color.white;
		}

		public Color skeletonColor = Color.white;

		public List<SlotSettings> slotSettings = new List<SlotSettings>();

		private void Start()
		{
			ApplySettings();
		}

		private void ApplySettings()
		{
			ISkeletonComponent skeletonComponent = GetComponent<ISkeletonComponent>();
			if (skeletonComponent == null)
			{
				return;
			}
			Skeleton skeleton = skeletonComponent.Skeleton;
			skeleton.SetColor(skeletonColor);
			foreach (SlotSettings s in slotSettings)
			{
				skeleton.FindSlot(s.slot)?.SetColor(s.color);
			}
		}
	}
}
