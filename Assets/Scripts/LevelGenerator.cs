using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameObject[] chunkPrefabs;
    public GameObject[] patternPrefabs;
    public Transform playerTransform;

    public float chunkLength = 30f;
    public int chunksOnScreen = 5;
    
    private int safeZoneChunks = 2;
    

    private float spawnZ = 0f; 
    private List<GameObject> activeChunks = new List<GameObject>();
    private List<GameObject> activePatterns = new List<GameObject>();

    void Start()
    { 
        for (int i = 0; i < chunksOnScreen; i++)
        {
            if (i < safeZoneChunks)
            {
                SpawnChunkOnly();
            }
            else
            {
               SpawnChunkWithPattern(); 
            }
        }
    }

    void Update()
    {
        if (playerTransform.position.z + (chunkLength * 3) > spawnZ)
        {
            SpawnChunkWithPattern();
            SpawnChunkWithPattern();
            DeleteOld(activeChunks);
            DeleteOld(activeChunks);
            DeleteOld(activePatterns);
            DeleteOld(activePatterns);
        }
    }

    void SpawnChunkOnly()
    {
        int chunkIndex = Random.Range(0, chunkPrefabs.Length);
        GameObject chunk = Instantiate(chunkPrefabs[chunkIndex], Vector3.forward * spawnZ, Quaternion.identity);
        activeChunks.Add(chunk);

        spawnZ += chunkLength;
    }

    void SpawnChunkWithPattern()
    {
        int chunkIndex = Random.Range(0, chunkPrefabs.Length);
        GameObject chunk = Instantiate(chunkPrefabs[chunkIndex], Vector3.forward * spawnZ, Quaternion.identity);
        activeChunks.Add(chunk);

        int patternIndex = Random.Range(0, patternPrefabs.Length);
        GameObject pattern = Instantiate(patternPrefabs[patternIndex], Vector3.forward * spawnZ, Quaternion.identity);
        activePatterns.Add(pattern);

        spawnZ += chunkLength;
    }

    void DeleteOld(List<GameObject> list)
    {
        if (list.Count > chunksOnScreen + 1) 
        {
            Destroy(list[0]);
            list.RemoveAt(0);
        }
    }
}