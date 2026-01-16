using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    public GameObject groundPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 2f; 

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if  (timer >= spawnInterval)
        {
            SpawnGround();
            timer = 0; 
            Debug.Log("Ground Spawned");
        }
    }

    void SpawnGround()
    {
        Instantiate(groundPrefab, spawnPoint.position, Quaternion.identity);
    }
}
