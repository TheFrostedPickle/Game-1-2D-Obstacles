using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Meteor : MonoBehaviour
{

    public float moveSpeed = 5f; // How fast the meteor moves downward
    public float outOfBounds = -6f; // The spot where the meteor despawns

    // Update is called once per frame
    void Update()
    {
        CheckOutOfBounds();

    }

    private void CheckOutOfBounds()
    {
        // Move the meteor downwards
        Vector3 move = new Vector3(0, -1, 0) * moveSpeed * Time.deltaTime;
        transform.position += move;

        // Check if the Meteor is out of bounds
        if (transform.position.y <= outOfBounds)
        {
            // Destroy the Meteor and add score
            FindObjectOfType<GameManager>().AddScore(1);
            Destroy(gameObject);
        }
    }
}
