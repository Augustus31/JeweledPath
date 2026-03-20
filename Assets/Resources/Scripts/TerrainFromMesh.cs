using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteInEditMode]
public class TerrainFromMesh : MonoBehaviour
{
    [Header("Terrain Size (World Units)")]
    public float terrainWidth = 10f;  // X size
    public float terrainLength = 10f; // Z size
    public float maxHeight = 20f;      // Y size

    [Header("Heightmap Settings")]
    public int heightmapResolution = 129; // must be 2^n + 1

    [ContextMenu("Create Terrain")]
    public void CreateTerrain()
    {
        TerrainData terrainData = new TerrainData();
        terrainData.heightmapResolution = heightmapResolution;
        terrainData.size = new Vector3(terrainWidth, maxHeight, terrainLength);

        float[,] heights = new float[heightmapResolution, heightmapResolution];
        terrainData.SetHeights(0, 0, heights);

#if UNITY_EDITOR
        string path = "Assets/SimpleTerrain.asset";
        AssetDatabase.CreateAsset(terrainData, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
#endif

        GameObject terrainGO = Terrain.CreateTerrainGameObject(terrainData);
        terrainGO.name = "SimpleTerrain";

        terrainGO.transform.position = transform.position;

    }
}