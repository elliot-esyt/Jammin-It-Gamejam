using UnityEngine;

public class JamSpawner : MonoBehaviour
{
    // variables
    public GameObject jamPrefab;
    public GameObject jarModel;
    public Transform[] spawnPoints;
    public HitZone[] hitZones;
    public float spawnTime = 1f;
    public float jamSpeed = 4f;
    public float destroyZ = -12f;

    float timer;

    void Update()// MOSTLY TEMPORARTY becuase i need the song before i make the new system where it spawns to the music
    {
        timer += Time.deltaTime;

        if (timer >= spawnTime)  // cooldown management
        {
            timer = 0f;
            SpawnJam(); // spanws a jam
        }
    }

    void SpawnJam() // actually spawns it
    {
        int lane = Random.Range(0, spawnPoints.Length); // random lane
        GameObject newJam = Instantiate(jamPrefab, spawnPoints[lane].position, Quaternion.identity); // spanws it

        Jam jam = newJam.GetComponent<Jam>(); // jam script
        jam.lane = lane; 
        jam.speed = jamSpeed; 
        jam.destroyZ = destroyZ;
        jam.hitZone = hitZones[lane];

        if (jarModel != null) // for when someone makes model 
        {
            Destroy(jam.placeholder);
            Instantiate(jarModel, newJam.transform);
        }
    }
}
