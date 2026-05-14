using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SkeletonUtilityKinematicShadow : MonoBehaviour
	{
		private struct TransformPair
		{
			public Transform dest;

			public Transform src;
		}

		public enum PhysicsSystem
		{
			Physics2D,
			Physics3D
		}

		[Tooltip("If checked, the hinge chain can inherit your root transform's velocity or position/rotation changes.")]
		public bool detachedShadow = false;

		public Transform parent;

		public bool hideShadow = true;

		public PhysicsSystem physicsSystem = PhysicsSystem.Physics3D;

		private GameObject shadowRoot;

		private readonly List<TransformPair> shadowTable = new List<TransformPair>();

		private void Start()
		{
			shadowRoot = UnityEngine.Object.Instantiate(base.gameObject);
			UnityEngine.Object.Destroy(shadowRoot.GetComponent<SkeletonUtilityKinematicShadow>());
			Transform shadowRootTransform = shadowRoot.transform;
			shadowRootTransform.position = base.transform.position;
			shadowRootTransform.rotation = base.transform.rotation;
			Vector3 scaleRef = base.transform.TransformPoint(Vector3.right);
			float scale = Vector3.Distance(base.transform.position, scaleRef);
			shadowRootTransform.localScale = Vector3.one;
			if (!detachedShadow)
			{
				if (parent == null)
				{
					shadowRootTransform.parent = base.transform.root;
				}
				else
				{
					shadowRootTransform.parent = parent;
				}
			}
			if (hideShadow)
			{
				shadowRoot.hideFlags = HideFlags.HideInHierarchy;
			}
			Joint[] shadowJoints = shadowRoot.GetComponentsInChildren<Joint>();
			Joint[] array = shadowJoints;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].connectedAnchor *= scale;
			}
			SkeletonUtilityBone[] bones = GetComponentsInChildren<SkeletonUtilityBone>();
			SkeletonUtilityBone[] shadowBones = shadowRoot.GetComponentsInChildren<SkeletonUtilityBone>();
			SkeletonUtilityBone[] array2 = bones;
			foreach (SkeletonUtilityBone b in array2)
			{
				if (b.gameObject == base.gameObject)
				{
					continue;
				}
				Type checkType = ((physicsSystem == PhysicsSystem.Physics2D) ? typeof(Rigidbody2D) : typeof(Rigidbody));
				SkeletonUtilityBone[] array3 = shadowBones;
				foreach (SkeletonUtilityBone sb in array3)
				{
					if (sb.GetComponent(checkType) != null && sb.boneName == b.boneName)
					{
						shadowTable.Add(new TransformPair
						{
							dest = b.transform,
							src = sb.transform
						});
						break;
					}
				}
			}
			Component[] components = shadowBones;
			DestroyComponents(components);
			components = GetComponentsInChildren<Joint>();
			DestroyComponents(components);
			components = GetComponentsInChildren<Rigidbody>();
			DestroyComponents(components);
			components = GetComponentsInChildren<Collider>();
			DestroyComponents(components);
		}

		private static void DestroyComponents(Component[] components)
		{
			int i = 0;
			for (int j = components.Length; i < j; i++)
			{
				UnityEngine.Object.Destroy(components[i]);
			}
		}

		private void FixedUpdate()
		{
			if (physicsSystem == PhysicsSystem.Physics2D)
			{
				Rigidbody2D shadowRootRigidbody = shadowRoot.GetComponent<Rigidbody2D>();
				shadowRootRigidbody.MovePosition(base.transform.position);
				shadowRootRigidbody.MoveRotation(base.transform.rotation.eulerAngles.z);
			}
			else
			{
				Rigidbody shadowRootRigidbody2 = shadowRoot.GetComponent<Rigidbody>();
				shadowRootRigidbody2.MovePosition(base.transform.position);
				shadowRootRigidbody2.MoveRotation(base.transform.rotation);
			}
			int i = 0;
			for (int j = shadowTable.Count; i < j; i++)
			{
				TransformPair pair = shadowTable[i];
				pair.dest.localPosition = pair.src.localPosition;
				pair.dest.localRotation = pair.src.localRotation;
			}
		}
	}
}
