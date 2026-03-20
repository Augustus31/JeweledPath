using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class TerrainMeshAligner : MonoBehaviour
{
    [Header("Terrain Mesh Alignment Settings")]
    public Terrain targetTerrain;
    public float raycastHeightOffset = 50f; // how high above terrain to start rays

    [ContextMenu("Raise Terrain To Mesh Surface")]
    public void RaiseTerrainToMeshes()
    {
        if (targetTerrain == null)
        {
            Debug.LogError("Assign a Terrain to targetTerrain!");
            return;
        }

        TerrainData td = targetTerrain.terrainData;
        int hmRes = td.heightmapResolution;
        float[,] heights = td.GetHeights(0, 0, hmRes, hmRes);

        Vector3 terrainPos = targetTerrain.transform.position;
        Vector3 terrainSize = td.size;

        MeshCollider[] meshColliders = FindObjectsOfType<MeshCollider>();
        Debug.Log($"Found {meshColliders.Length} mesh colliders. Updating terrain heights...");

        for (int y = 0; y < hmRes; y++)
        {
            for (int x = 0; x < hmRes; x++)
            {
                float worldX = terrainPos.x + ((float)x / (hmRes - 1)) * terrainSize.x;
                float worldZ = terrainPos.z + ((float)y / (hmRes - 1)) * terrainSize.z;

                float maxHeight = heights[y, x] * terrainSize.y + terrainPos.y;
                Vector3 rayOrigin = new Vector3(worldX, terrainPos.y + raycastHeightOffset, worldZ);

                Ray ray = new Ray(rayOrigin, Vector3.down);
                RaycastHit hit;

                foreach (var mc in meshColliders)
                {
                    if (mc.Raycast(ray, out hit, raycastHeightOffset * 2f))
                    {
                        if (hit.point.y > maxHeight)
                        {
                            maxHeight = hit.point.y;
                        }
                    }
                }

                heights[y, x] = Mathf.Clamp01((maxHeight - terrainPos.y) / terrainSize.y);
            }
        }

        td.SetHeights(0, 0, heights);

        Debug.Log("Terrain heightmap updated to match actual mesh surfaces.");
    }
}