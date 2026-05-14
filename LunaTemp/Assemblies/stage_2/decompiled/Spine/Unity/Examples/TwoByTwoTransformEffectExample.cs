using UnityEngine;

namespace Spine.Unity.Examples
{
	public class TwoByTwoTransformEffectExample : MonoBehaviour
	{
		public Vector2 xAxis = new Vector2(1f, 0f);

		public Vector2 yAxis = new Vector2(0f, 1f);

		private SkeletonRenderer skeletonRenderer;

		private void OnEnable()
		{
			skeletonRenderer = GetComponent<SkeletonRenderer>();
			if (!(skeletonRenderer == null))
			{
				skeletonRenderer.OnPostProcessVertices -= ProcessVertices;
				skeletonRenderer.OnPostProcessVertices += ProcessVertices;
				Debug.Log("2x2 Transform Effect Enabled.");
			}
		}

		private void ProcessVertices(MeshGeneratorBuffers buffers)
		{
			if (base.enabled)
			{
				int vertexCount = buffers.vertexCount;
				Vector3[] vertices = buffers.vertexBuffer;
				Vector3 transformedPos = default(Vector3);
				for (int i = 0; i < vertexCount; i++)
				{
					Vector3 originalPos = vertices[i];
					transformedPos.x = xAxis.x * originalPos.x + yAxis.x * originalPos.y;
					transformedPos.y = xAxis.y * originalPos.x + yAxis.y * originalPos.y;
					vertices[i] = transformedPos;
				}
			}
		}

		private void OnDisable()
		{
			if (!(skeletonRenderer == null))
			{
				skeletonRenderer.OnPostProcessVertices -= ProcessVertices;
				Debug.Log("2x2 Transform Effect Disabled.");
			}
		}
	}
}
