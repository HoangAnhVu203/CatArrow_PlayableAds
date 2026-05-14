using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(SkeletonRenderer))]
	public class SkeletonRagdoll : MonoBehaviour
	{
		public class LayerFieldAttribute : PropertyAttribute
		{
		}

		private static Transform parentSpaceHelper;

		[Header("Hierarchy")]
		[SpineBone("", "", true, false)]
		public string startingBoneName = "";

		[SpineBone("", "", true, false)]
		public List<string> stopBoneNames = new List<string>();

		[Header("Parameters")]
		public bool applyOnStart;

		[Tooltip("Warning! You will have to re-enable and tune mix values manually if attempting to remove the ragdoll system.")]
		public bool disableIK = true;

		public bool disableOtherConstraints = false;

		[Space(18f)]
		[Tooltip("Set RootRigidbody IsKinematic to true when Apply is called.")]
		public bool pinStartBone;

		[Tooltip("Enable Collision between adjacent ragdoll elements (IE: Neck and Head)")]
		public bool enableJointCollision;

		public bool useGravity = true;

		[Tooltip("If no BoundingBox Attachment is attached to a bone, this becomes the default Width or Radius of a Bone's ragdoll Rigidbody")]
		public float thickness = 0.125f;

		[Tooltip("Default rotational limit value. Min is negative this value, Max is this value.")]
		public float rotationLimit = 20f;

		public float rootMass = 20f;

		[Tooltip("If your ragdoll seems unstable or uneffected by limits, try lowering this value.")]
		[Range(0.01f, 1f)]
		public float massFalloffFactor = 0.4f;

		[Tooltip("The layer assigned to all of the rigidbody parts.")]
		public int colliderLayer = 0;

		[Range(0f, 1f)]
		public float mix = 1f;

		public bool oldRagdollBehaviour = true;

		private ISkeletonAnimation targetSkeletonComponent;

		private Skeleton skeleton;

		private Dictionary<Bone, Transform> boneTable = new Dictionary<Bone, Transform>();

		private Transform ragdollRoot;

		private Vector3 rootOffset;

		private bool isActive;

		public Rigidbody RootRigidbody { get; private set; }

		public Bone StartingBone { get; private set; }

		public Vector3 RootOffset => rootOffset;

		public bool IsActive => isActive;

		public Rigidbody[] RigidbodyArray
		{
			get
			{
				if (!isActive)
				{
					return new Rigidbody[0];
				}
				Rigidbody[] rigidBodies = new Rigidbody[boneTable.Count];
				int i = 0;
				foreach (Transform t in boneTable.Values)
				{
					rigidBodies[i] = t.GetComponent<Rigidbody>();
					i++;
				}
				return rigidBodies;
			}
		}

		public Vector3 EstimatedSkeletonPosition => RootRigidbody.position - rootOffset;

		private IEnumerator Start()
		{
			if (parentSpaceHelper == null)
			{
				parentSpaceHelper = new GameObject("Parent Space Helper").transform;
				parentSpaceHelper.hideFlags = HideFlags.HideInHierarchy;
			}
			targetSkeletonComponent = GetComponent<SkeletonRenderer>() as ISkeletonAnimation;
			if (targetSkeletonComponent == null)
			{
				Debug.LogError("Attached Spine component does not implement ISkeletonAnimation. This script is not compatible.");
			}
			skeleton = targetSkeletonComponent.Skeleton;
			if (applyOnStart)
			{
				yield return null;
				Apply();
			}
		}

		public void Apply()
		{
			isActive = true;
			mix = 1f;
			StartingBone = skeleton.FindBone(startingBoneName);
			RecursivelyCreateBoneProxies(StartingBone);
			RootRigidbody = boneTable[StartingBone].GetComponent<Rigidbody>();
			RootRigidbody.isKinematic = pinStartBone;
			RootRigidbody.mass = rootMass;
			List<Collider> boneColliders = new List<Collider>();
			foreach (KeyValuePair<Bone, Transform> pair in boneTable)
			{
				Bone b = pair.Key;
				Transform t = pair.Value;
				boneColliders.Add(t.GetComponent<Collider>());
				Transform parentTransform;
				if (b == StartingBone)
				{
					ragdollRoot = new GameObject("RagdollRoot").transform;
					ragdollRoot.SetParent(base.transform, false);
					if (b == skeleton.RootBone)
					{
						ragdollRoot.localPosition = new Vector3(b.WorldX, b.WorldY, 0f);
						ragdollRoot.localRotation = Quaternion.Euler(0f, 0f, GetPropagatedRotation(b));
					}
					else
					{
						ragdollRoot.localPosition = new Vector3(b.Parent.WorldX, b.Parent.WorldY, 0f);
						ragdollRoot.localRotation = Quaternion.Euler(0f, 0f, GetPropagatedRotation(b.Parent));
					}
					parentTransform = ragdollRoot;
					rootOffset = t.position - base.transform.position;
				}
				else
				{
					parentTransform = boneTable[b.Parent];
				}
				Rigidbody rbParent = parentTransform.GetComponent<Rigidbody>();
				if (rbParent != null)
				{
					HingeJoint joint = t.gameObject.AddComponent<HingeJoint>();
					joint.connectedBody = rbParent;
					Vector3 localPos = parentTransform.InverseTransformPoint(t.position);
					localPos.x *= 1f;
					joint.connectedAnchor = localPos;
					joint.axis = Vector3.forward;
					joint.GetComponent<Rigidbody>().mass = joint.connectedBody.mass * massFalloffFactor;
					joint.limits = new JointLimits
					{
						min = 0f - rotationLimit,
						max = rotationLimit
					};
					joint.useLimits = true;
					joint.enableCollision = enableJointCollision;
				}
			}
			for (int x = 0; x < boneColliders.Count; x++)
			{
				for (int y = 0; y < boneColliders.Count; y++)
				{
					if (x != y)
					{
						Physics.IgnoreCollision(boneColliders[x], boneColliders[y]);
					}
				}
			}
			SkeletonUtilityBone[] utilityBones = GetComponentsInChildren<SkeletonUtilityBone>();
			if (utilityBones.Length != 0)
			{
				List<string> destroyedUtilityBoneNames = new List<string>();
				SkeletonUtilityBone[] array = utilityBones;
				foreach (SkeletonUtilityBone ub in array)
				{
					if (ub.mode == SkeletonUtilityBone.Mode.Override)
					{
						destroyedUtilityBoneNames.Add(ub.gameObject.name);
						Object.Destroy(ub.gameObject);
					}
				}
				if (destroyedUtilityBoneNames.Count > 0)
				{
					string msg = "Destroyed Utility Bones: ";
					for (int l = 0; l < destroyedUtilityBoneNames.Count; l++)
					{
						msg += destroyedUtilityBoneNames[l];
						if (l != destroyedUtilityBoneNames.Count - 1)
						{
							msg += ",";
						}
					}
					Debug.LogWarning(msg);
				}
			}
			if (disableIK)
			{
				ExposedList<IkConstraint> ikConstraints = skeleton.IkConstraints;
				int k = 0;
				for (int n2 = ikConstraints.Count; k < n2; k++)
				{
					ikConstraints.Items[k].Mix = 0f;
				}
			}
			if (disableOtherConstraints)
			{
				ExposedList<TransformConstraint> transformConstraints = skeleton.TransformConstraints;
				int j = 0;
				for (int n = transformConstraints.Count; j < n; j++)
				{
					transformConstraints.Items[j].RotateMix = 0f;
					transformConstraints.Items[j].ScaleMix = 0f;
					transformConstraints.Items[j].ShearMix = 0f;
					transformConstraints.Items[j].TranslateMix = 0f;
				}
				ExposedList<PathConstraint> pathConstraints = skeleton.PathConstraints;
				int i = 0;
				for (int m = pathConstraints.Count; i < m; i++)
				{
					pathConstraints.Items[i].RotateMix = 0f;
					pathConstraints.Items[i].TranslateMix = 0f;
				}
			}
			targetSkeletonComponent.UpdateWorld += UpdateSpineSkeleton;
		}

		public Coroutine SmoothMix(float target, float duration)
		{
			return StartCoroutine(SmoothMixCoroutine(target, duration));
		}

		private IEnumerator SmoothMixCoroutine(float target, float duration)
		{
			float startTime = Time.time;
			float startMix = mix;
			while (mix > 0f)
			{
				skeleton.SetBonesToSetupPose();
				mix = Mathf.SmoothStep(startMix, target, (Time.time - startTime) / duration);
				yield return null;
			}
		}

		public void SetSkeletonPosition(Vector3 worldPosition)
		{
			if (!isActive)
			{
				Debug.LogWarning("Can't call SetSkeletonPosition while Ragdoll is not active!");
				return;
			}
			Vector3 offset = worldPosition - base.transform.position;
			base.transform.position = worldPosition;
			foreach (Transform value in boneTable.Values)
			{
				value.position -= offset;
			}
			UpdateSpineSkeleton(null);
			skeleton.UpdateWorldTransform();
		}

		public void Remove()
		{
			isActive = false;
			foreach (Transform t in boneTable.Values)
			{
				Object.Destroy(t.gameObject);
			}
			Object.Destroy(ragdollRoot.gameObject);
			boneTable.Clear();
			targetSkeletonComponent.UpdateWorld -= UpdateSpineSkeleton;
		}

		public Rigidbody GetRigidbody(string boneName)
		{
			Bone bone = skeleton.FindBone(boneName);
			return (bone != null && boneTable.ContainsKey(bone)) ? boneTable[bone].GetComponent<Rigidbody>() : null;
		}

		private void RecursivelyCreateBoneProxies(Bone b)
		{
			string boneName = b.Data.Name;
			if (stopBoneNames.Contains(boneName))
			{
				return;
			}
			GameObject boneGameObject = new GameObject(boneName);
			boneGameObject.layer = colliderLayer;
			Transform t = boneGameObject.transform;
			boneTable.Add(b, t);
			t.parent = base.transform;
			t.localPosition = new Vector3(b.WorldX, b.WorldY, 0f);
			t.localRotation = Quaternion.Euler(0f, 0f, b.WorldRotationX - b.ShearX);
			t.localScale = new Vector3(b.WorldScaleX, b.WorldScaleY, 1f);
			List<Collider> colliders = AttachBoundingBoxRagdollColliders(b);
			if (colliders.Count == 0)
			{
				float length = b.Data.Length;
				if (length == 0f)
				{
					SphereCollider ball = boneGameObject.AddComponent<SphereCollider>();
					ball.radius = thickness * 0.5f;
				}
				else
				{
					BoxCollider box = boneGameObject.AddComponent<BoxCollider>();
					box.size = new Vector3(length, thickness, thickness);
					box.center = new Vector3(length * 0.5f, 0f);
				}
			}
			Rigidbody rb = boneGameObject.AddComponent<Rigidbody>();
			rb.constraints = RigidbodyConstraints.FreezePositionZ;
			foreach (Bone child in b.Children)
			{
				RecursivelyCreateBoneProxies(child);
			}
		}

		private void UpdateSpineSkeleton(ISkeletonAnimation skeletonRenderer)
		{
			bool flipX = skeleton.ScaleX < 0f;
			bool flipY = skeleton.ScaleY < 0f;
			bool flipXOR = flipX ^ flipY;
			bool flipOR = flipX || flipY;
			foreach (KeyValuePair<Bone, Transform> pair in boneTable)
			{
				Bone b = pair.Key;
				Transform t = pair.Value;
				bool isStartingBone = b == StartingBone;
				Transform parentTransform = (isStartingBone ? ragdollRoot : boneTable[b.Parent]);
				if (!oldRagdollBehaviour && isStartingBone && b != skeleton.RootBone)
				{
					ragdollRoot.localPosition = new Vector3(b.Parent.WorldX, b.Parent.WorldY, 0f);
					ragdollRoot.localRotation = Quaternion.Euler(0f, 0f, GetPropagatedRotation(b.Parent));
				}
				Vector3 parentTransformWorldPosition = parentTransform.position;
				Quaternion parentTransformWorldRotation = parentTransform.rotation;
				parentSpaceHelper.position = parentTransformWorldPosition;
				parentSpaceHelper.rotation = parentTransformWorldRotation;
				parentSpaceHelper.localScale = parentTransform.lossyScale;
				Vector3 boneWorldPosition = t.position;
				Vector3 right = parentSpaceHelper.InverseTransformDirection(t.right);
				Vector3 boneLocalPosition = parentSpaceHelper.InverseTransformPoint(boneWorldPosition);
				float boneLocalRotation = Mathf.Atan2(right.y, right.x) * 57.29578f;
				if (flipOR)
				{
					if (isStartingBone)
					{
						if (flipX)
						{
							boneLocalPosition.x *= -1f;
						}
						if (flipY)
						{
							boneLocalPosition.y *= -1f;
						}
						boneLocalRotation *= (flipXOR ? (-1f) : 1f);
						if (flipX)
						{
							boneLocalRotation += 180f;
						}
					}
					else if (flipXOR)
					{
						boneLocalRotation *= -1f;
						boneLocalPosition.y *= -1f;
					}
				}
				b.X = Mathf.Lerp(b.X, boneLocalPosition.x, mix);
				b.Y = Mathf.Lerp(b.Y, boneLocalPosition.y, mix);
				b.Rotation = Mathf.Lerp(b.Rotation, boneLocalRotation, mix);
			}
		}

		private List<Collider> AttachBoundingBoxRagdollColliders(Bone b)
		{
			List<Collider> colliders = new List<Collider>();
			Transform t = boneTable[b];
			GameObject go = t.gameObject;
			Skin skin = skeleton.Skin ?? skeleton.Data.DefaultSkin;
			List<Skin.SkinEntry> skinEntries = new List<Skin.SkinEntry>();
			foreach (Slot s in skeleton.Slots)
			{
				if (s.Bone != b)
				{
					continue;
				}
				skin.GetAttachments(skeleton.Slots.IndexOf(s), skinEntries);
				foreach (Skin.SkinEntry entry in skinEntries)
				{
					if (entry.Attachment is BoundingBoxAttachment bbAttachment && entry.Name.ToLower().Contains("ragdoll"))
					{
						BoxCollider bbCollider = go.AddComponent<BoxCollider>();
						Bounds bounds = SkeletonUtility.GetBoundingBoxBounds(bbAttachment, thickness);
						bbCollider.center = bounds.center;
						bbCollider.size = bounds.size;
						colliders.Add(bbCollider);
					}
				}
			}
			return colliders;
		}

		private static float GetPropagatedRotation(Bone b)
		{
			Bone parent = b.Parent;
			float a = b.AppliedRotation;
			while (parent != null)
			{
				a += parent.AppliedRotation;
				parent = parent.Parent;
			}
			return a;
		}
	}
}
