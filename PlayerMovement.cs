using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public GameManager gameManager;

    public float moveSpeed = 5f; // How fast the player moves horizontally
    public float boundaryX = 8f; // The maximum horizontal position the player can move to


    // Update is called once per frame
    void Update()
    {
        // Get horizontal input (A/D or Left/Right arrows)
        float moveInput = Input.GetAxis("Horizontal");

        // Move the player
        Vector3 move = new Vector3(moveInput, 0f, 0f) * moveSpeed * Time.deltaTime;
        transform.position += move;

        // Clamp position to screen boundaries
        float clampedX = Mathf.Clamp(transform.position.x, -boundaryX, boundaryX);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

// This method checks if the player's collider is hit by anything, then gives the collision
    void OnTriggerEnter2D(Collider2D collision)
    {
        // If the player collided with an object with a tag of "Meteor"
        if (collision.tag == "Meteor")
        {
            // Player dies if true
            Die();
        }
    }

    private void Die()
    {
        gameManager.EndGame(); // Calls the 'EndGame' function we created in the GameManager script

        Destroy(gameObject); // Destroy this gameobject (player)
    }
}
