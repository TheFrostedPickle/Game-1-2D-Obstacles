using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SpawnMeteors : MonoBehaviour
{

    public float spawnTime = 3f; // The duration of time between Meteor spawns
    private float currentTime; // The current timer (counts until this reaches spawnTime)

    public bool canSpawnMeteors = true;

    public GameObject meteorObject; // The meteor prefab

    public float maxXSpawn; // The maximum X position the Meteor can spawn


    // Update is called once per frame
    void Update()
    {
        // If the currentTime is greater than or equal to the spawn time
        // And if canSpawnMeteors is true
        if (currentTime >= spawnTime && canSpawnMeteors)
        {
            Spawn();
            currentTime = 0; // Reset the currentTime, thus resetting the clock
        }

        currentTime += Time.deltaTime; // Add time to the currentTime
    }

    private void Spawn()
    {
        // Gets a random number between the negative version of maxXSpawn and maxXSpawn
        // If maxXSpawn is 4, it will find a random number between -4 and 4
        float xPosition = Random.Range(-maxXSpawn, maxXSpawn);
        Vector3 spawnPosition = new Vector3(xPosition, transform.position.y, 0);

        // Creates a Meteor at spawnposition, this object's rotation, and making this object the parent object
        Instantiate(meteorObject, spawnPosition, transform.rotation, transform);
    }
}
