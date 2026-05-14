using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	[ExecuteAlways]
	[RequireComponent(typeof(MeshRenderer))]
	[RequireComponent(typeof(MeshFilter))]
	public class RenderExistingMesh : MonoBehaviour
	{
		[Serializable]
		public struct MaterialReplacement
		{
			public Material originalMaterial;

			public Material replacementMaterial;
		}

		public MeshRenderer referenceRenderer;

		private bool updateViaSkeletonCallback = false;

		private MeshFilter referenceMeshFilter;

		private MeshRenderer ownRenderer;

		private MeshFilter ownMeshFilter;

		public MaterialReplacement[] replacementMaterials = new MaterialReplacement[0];

		private Dictionary<Material, Material> replacementMaterialDict = new Dictionary<Material, Material>();

		private Material[] sharedMaterials = new Material[0];

		private void Awake()
		{
			if (referenceRenderer == null)
			{
				referenceRenderer = base.transform.parent.GetComponentInParent<MeshRenderer>();
			}
			SkeletonAnimation skeletonRenderer = referenceRenderer.GetComponent<SkeletonAnimation>();
			if ((bool)skeletonRenderer)
			{
				skeletonRenderer.OnMeshAndMaterialsUpdated -= UpdateOnCallback;
				skeletonRenderer.OnMeshAndMaterialsUpdated += UpdateOnCallback;
				updateViaSkeletonCallback = true;
			}
			referenceMeshFilter = referenceRenderer.GetComponent<MeshFilter>();
			ownRenderer = GetComponent<MeshRenderer>();
			ownMeshFilter = GetComponent<MeshFilter>();
			InitializeDict();
		}

		private void LateUpdate()
		{
			if (!updateViaSkeletonCallback)
			{
				UpdateMaterials();
			}
		}

		private void UpdateOnCallback(SkeletonRenderer r)
		{
			UpdateMaterials();
		}

		private void UpdateMaterials()
		{
			ownMeshFilter.sharedMesh = referenceMeshFilter.sharedMesh;
			Material[] parentMaterials = referenceRenderer.sharedMaterials;
			if (sharedMaterials.Length != parentMaterials.Length)
			{
				sharedMaterials = new Material[parentMaterials.Length];
			}
			for (int i = 0; i < parentMaterials.Length; i++)
			{
				Material parentMaterial = parentMaterials[i];
				if (replacementMaterialDict.ContainsKey(parentMaterial))
				{
					sharedMaterials[i] = replacementMaterialDict[parentMaterial];
				}
			}
			ownRenderer.sharedMaterials = sharedMaterials;
		}

		private void InitializeDict()
		{
			for (int i = 0; i < replacementMaterials.Length; i++)
			{
				MaterialReplacement entry = replacementMaterials[i];
				replacementMaterialDict[entry.originalMaterial] = entry.replacementMaterial;
			}
		}
	}
}
