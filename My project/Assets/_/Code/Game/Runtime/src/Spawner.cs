using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject _particlePrefab;
    public float _spawnPos;

    public float timeBetweenSpawn;
    public float timeOfSpawn = 1f;

    void Update()
    {
        timeBetweenSpawn += Time.deltaTime;


        if (timeBetweenSpawn > timeOfSpawn)
        {
            timeBetweenSpawn = 0f;

            Vector3 pos = transform.position + Random.insideUnitSphere * _spawnPos;
            GameObject clone = Instantiate(_particlePrefab, pos, Quaternion.identity);
            Destroy(clone, 3f);
        }

    }
}