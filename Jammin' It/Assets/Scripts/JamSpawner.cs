using UnityEngine;
using System.Collections.Generic;

public class JamSpawner : MonoBehaviour
{
    // variables
    public GameObject jamPrefab;
    public GameObject jarModel;
    public Transform[] spawnPoints;
    public HitZone[] hitZones;
    public float jamSpeed = 4f;
    public float destroyZ = -12f;
    public TextAsset chart; 
    public AudioSource music; 
    public float leadIn = 0.5f; 
    public float audioOffset = 0f; 

    List<float> noteTimes = new List<float>();
    List<int> noteLanes = new List<int>(); 
    int nextNote; 
    float songTime; 
    float travelTime; 
    bool musicStarted; 
    bool finished; 

    void Start()
    {
        foreach (string line in chart.text.Split('\n')) // goes through each line of the txt
        {
            string[] parts = line.Trim().Split(','); // splits the line into time and lane

            if (parts.Length == 2) // skips empty 
            {
                noteTimes.Add(int.Parse(parts[0]) / 1000f); // turns ms into secs
                noteLanes.Add(int.Parse(parts[1])); // saves the lane
            }
        }

        travelTime = (spawnPoints[0].position.z - hitZones[0].transform.position.z) / jamSpeed; // distance divided by speed
        songTime = -(travelTime + leadIn); // starts below 0 so the first jams have time to travel
        music.clip.LoadAudioData(); // lag fix
    }

    void Update() // handles the song clock, the music and spawning the notes
    {
        if (music.clip.loadState != AudioDataLoadState.Loaded) // if the song hasnt finished loading
        {
            return; // waits so the clock doesnt start early
        }

        if (Time.timeScale == 0f) // if the game is paused
        {
            music.Pause(); // pauses the song
            return; // stops here so the clock doesnt move
        }

        music.UnPause(); // keeps the song going
        music.volume = GameData.musicVolume; // uses the volume from settings
        songTime += Time.deltaTime; // moves the clock forward

        if (musicStarted == false && songTime >= audioOffset - GameData.audioOffset) // when its time for the song to start
        {
            music.Play(); // plays the song
            musicStarted = true; // so it doesnt play again
        }

        while (nextNote < noteTimes.Count && songTime >= noteTimes[nextNote] - travelTime) // a jam spawns early so it arrives on the beat
        {
            float late = songTime - (noteTimes[nextNote] - travelTime); // the jam can start a bit further along
            SpawnJam(noteLanes[nextNote], late); // spawns it
            nextNote++; // moves on to the next note
        }

        if (finished == false && songTime > music.clip.length + 1f) // a second after the song ends
        {
            finished = true; // so it only happens once
            Health.instance.Finish(); // shows the cleared screen
        }
    }

    void SpawnJam(int lane, float late) // actually spawns it
    {
        Vector3 position = spawnPoints[lane].position + Vector3.back * jamSpeed * late; // moves it along the belt by how late it is
        GameObject newJam = Instantiate(jamPrefab, position, Quaternion.identity); // spanws it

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
