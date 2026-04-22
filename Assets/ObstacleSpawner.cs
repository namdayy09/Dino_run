using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstacles; // Mảng chứa prefab Cactus và Bird
    public float spawnInterval = 2f; // thời gian giữa các lần spawn
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        int randIndex = Random.Range(0, obstacles.Length);

        // Vị trí spawn mặc định trên mặt đất
        Vector3 spawnPos = new Vector3(transform.position.x, -1f, 0);

        // Nếu là Bird thì spawn cao hơn
        if (obstacles[randIndex].name.Contains("Bird"))
        {
            spawnPos.y = 1.5f;
        }

        Instantiate(obstacles[randIndex], spawnPos, Quaternion.identity);
    }
}