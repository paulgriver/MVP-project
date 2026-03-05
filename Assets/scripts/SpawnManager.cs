using UnityEngine;
using static GameManager;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] pipesToSpawn;
    public float spawnRate = 2f;
    public float minY = -1.3f;
    public float maxY = 2.7f;
    public float spawnPositionX = 15;
    private float spawnTimer = 0;
    public GameObject spawnParent;

    void SpawnPipe()
    {
        GameObject selectedPipePrefab = pipesToSpawn[Random.Range(0, pipesToSpawn.Length)];
        float randomYPosition = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(spawnPositionX, randomYPosition, 0);

        Instantiate(selectedPipePrefab, spawnPosition, Quaternion.identity, spawnParent.transform);
    }

    void Update()
    {
        if (GameManager.instance.currentState == GameState.Game)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer > spawnRate)
            {
                SpawnPipe();
                spawnTimer = 0;
            }
        }
    }
}
