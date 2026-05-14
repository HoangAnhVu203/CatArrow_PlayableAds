using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(SkeletonRenderer))]
	public class SkeletonGhost : MonoBehaviour
	{
		private const HideFlags GhostHideFlags = HideFlags.HideInHierarchy;

		private const string GhostingShaderName = "Spine/Special/SkeletonGhost";

		[Header("Animation")]
		public bool ghostingEnabled = true;

		[Tooltip("The time between invididual ghost pieces being spawned.")]
		[FormerlySerializedAs("spawnRate")]
		public float spawnInterval = 1f / 30f;

		[Tooltip("Maximum number of ghosts that can exist at a time. If the fade speed is not fast enough, the oldest ghost will immediately disappear to enforce the maximum number.")]
		public int maximumGhosts = 10;

		public float fadeSpeed = 10f;

		[Header("Rendering")]
		public Shader ghostShader;

		public Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);

		[Tooltip("Remember to set color alpha to 0 if Additive is true")]
		public bool additive = true;

		[Tooltip("0 is Color and Alpha, 1 is Alpha only.")]
		[Range(0f, 1f)]
		public float textureFade = 1f;

		[Header("Sorting")]
		public bool sortWithDistanceOnly;

		public float zOffset = 0f;

		private float nextSpawnTime;

		private SkeletonGhostRenderer[] pool;

		private int poolIndex = 0;

		private SkeletonRenderer skeletonRenderer;

		private MeshRenderer meshRenderer;

		private MeshFilter meshFilter;

		private readonly Dictionary<Material, Material> materialTable = new Dictionary<Material, Material>();

		private void Start()
		{
			Initialize(false);
		}

		public void Initialize(bool overwrite)
		{
			if (pool == null || overwrite)
			{
				if (ghostShader == null)
				{
					ghostShader = Shader.Find("Spine/Special/SkeletonGhost");
				}
				skeletonRenderer = GetComponent<SkeletonRenderer>();
				meshFilter = GetComponent<MeshFilter>();
				meshRenderer = GetComponent<MeshRenderer>();
				nextSpawnTime = Time.time + spawnInterval;
				pool = new SkeletonGhostRenderer[maximumGhosts];
				for (int i = 0; i < maximumGhosts; i++)
				{
					GameObject go = new GameObject(base.gameObject.name + " Ghost", typeof(SkeletonGhostRenderer));
					pool[i] = go.GetComponent<SkeletonGhostRenderer>();
					go.SetActive(false);
					go.hideFlags = HideFlags.HideInHierarchy;
				}
				if (skeletonRenderer is IAnimationStateComponent skeletonAnimation)
				{
					skeletonAnimation.AnimationState.Event += OnEvent;
				}
			}
		}

		private void OnEvent(TrackEntry trackEntry, Event e)
		{
			if (e.Data.Name.Equals("Ghosting", StringComparison.Ordinal))
			{
				ghostingEnabled = e.Int > 0;
				if (e.Float > 0f)
				{
					spawnInterval = e.Float;
				}
				if (!string.IsNullOrEmpty(e.String))
				{
					color = HexToColor(e.String);
				}
			}
		}

		private void Ghosting(float val)
		{
			ghostingEnabled = val > 0f;
		}

		private void Update()
		{
			if (!ghostingEnabled || poolIndex >= pool.Length || !(Time.time >= nextSpawnTime))
			{
				return;
			}
			GameObject go = pool[poolIndex].gameObject;
			Material[] materials = meshRenderer.sharedMaterials;
			for (int i = 0; i < materials.Length; i++)
			{
				Material originalMat = materials[i];
				Material ghostMat;
				if (!materialTable.ContainsKey(originalMat))
				{
					ghostMat = new Material(originalMat)
					{
						shader = ghostShader,
						color = Color.white
					};
					if (ghostMat.HasProperty("_TextureFade"))
					{
						ghostMat.SetFloat("_TextureFade", textureFade);
					}
					materialTable.Add(originalMat, ghostMat);
				}
				else
				{
					ghostMat = materialTable[originalMat];
				}
				materials[i] = ghostMat;
			}
			Transform goTransform = go.transform;
			goTransform.parent = base.transform;
			pool[poolIndex].Initialize(meshFilter.sharedMesh, materials, color, additive, fadeSpeed, meshRenderer.sortingLayerID, sortWithDistanceOnly ? meshRenderer.sortingOrder : (meshRenderer.sortingOrder - 1));
			goTransform.localPosition = new Vector3(0f, 0f, zOffset);
			goTransform.localRotation = Quaternion.identity;
			goTransform.localScale = Vector3.one;
			goTransform.parent = null;
			poolIndex++;
			if (poolIndex == pool.Length)
			{
				poolIndex = 0;
			}
			nextSpawnTime = Time.time + spawnInterval;
		}

		private void OnDestroy()
		{
			if (pool != null)
			{
				for (int i = 0; i < maximumGhosts; i++)
				{
					if (pool[i] != null)
					{
						pool[i].Cleanup();
					}
				}
			}
			foreach (Material mat in materialTable.Values)
			{
				UnityEngine.Object.Destroy(mat);
			}
		}

		private static Color32 HexToColor(string hex)
		{
			if (hex.Length < 6)
			{
				return Color.magenta;
			}
			hex = hex.Replace("#", "");
			byte r = byte.Parse(hex.Substring(0, 2), NumberStyles.HexNumber);
			byte g = byte.Parse(hex.Substring(2, 2), NumberStyles.HexNumber);
			byte b = byte.Parse(hex.Substring(4, 2), NumberStyles.HexNumber);
			byte a = byte.MaxValue;
			if (hex.Length == 8)
			{
				a = byte.Parse(hex.Substring(6, 2), NumberStyles.HexNumber);
			}
			return new Color32(r, g, b, a);
		}
	}
}
