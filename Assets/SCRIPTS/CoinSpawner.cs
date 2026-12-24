using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject pickupPrefab;
    public Transform player;
    public Renderer lakeWater;

    public int count = 10;
    public float heightAboveGround = 1f;
    public float maxSlope = 45f;              // avoid very steep hills
    public float edgeMargin = 20f;            // stay away from the map edge
    public float minDistanceBetween = 15f;
    public float minDistanceFromPlayer = 25f;

    void Awake()
    {
        Terrain terrain = Terrain.activeTerrain;
        Vector3 size = terrain.terrainData.size;
        Vector3 origin = terrain.transform.position;

        List<Vector3> placed = new List<Vector3>();
        int attempts = 0;

        while (placed.Count < count && attempts < count * 500)
        {
            attempts++;

            float x = Random.Range(edgeMargin, size.x - edgeMargin);
            float z = Random.Range(edgeMargin, size.z - edgeMargin);
            float worldX = origin.x + x;
            float worldZ = origin.z + z;

            // Height of the ground at this spot
            float groundY = terrain.SampleHeight(new Vector3(worldX, 0, worldZ)) + origin.y;

            // Skip spots under the lake water
            if (lakeWater != null)
            {
                Bounds b = lakeWater.bounds;
                bool insideLake = worldX > b.min.x && worldX < b.max.x &&
                                  worldZ > b.min.z && worldZ < b.max.z;
                if (insideLake && groundY < b.center.y + 0.5f) continue;
            }

            float slope = terrain.terrainData.GetSteepness(x / size.x, z / size.z);
            if (slope > maxSlope) continue;

            Vector3 pos = new Vector3(worldX, groundY + heightAboveGround, worldZ);

            if (TooClose(pos, placed)) continue;

            if (player != null &&
                FlatDistance(pos, player.position) < minDistanceFromPlayer) continue;

            placed.Add(pos);
            Instantiate(pickupPrefab, pos, pickupPrefab.transform.rotation);
        }

        Debug.Log("CoinSpawner: placed " + placed.Count + " of " + count);
    }

    bool TooClose(Vector3 pos, List<Vector3> others)
    {
        foreach (Vector3 p in others)
        {
            if (FlatDistance(pos, p) < minDistanceBetween) return true;
        }
        return false;
    }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0;
        b.y = 0;
        return Vector3.Distance(a, b);
    }
}