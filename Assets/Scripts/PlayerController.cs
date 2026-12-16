
/**************************************************************
- This script is attached to the player
- Its purpose is to move the player towards the location of
- the mouse click and to destroy the player if it collides
- with anything in the scene.
*
- [Arthur Phythian]
- [12/10/26] v1
**************************************************************/

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float thrustForce = 5f;
    private Rigidbody2D playerRB;

    [SerializeField] private GameObject explosionEffect;

    // Audio source
    private AudioSource audioSource;

    void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();

        // Get the AudioSource component
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        MovePlayerToMouse();
    }

    private void MovePlayerToMouse()
    {
        bool isPressed = (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
                         (Pointer.current != null && Pointer.current.press.isPressed);

        if (isPressed)
        {
            // Play audio while moving
            if (!audioSource.isPlaying)
                audioSource.Play();

            Vector2 screenPos = Pointer.current != null
                ? Pointer.current.position.ReadValue()
                : Mouse.current.position.ReadValue();

            float zDistance = Mathf.Abs(Camera.main.transform.position.z - transform.position.z);

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(
                new Vector3(screenPos.x, screenPos.y, zDistance));

            mousePos.z = transform.position.z;

            Vector2 direction = (mousePos - transform.position).normalized;

            transform.up = direction;

            playerRB.AddForce(direction * thrustForce);
        }
        else
        {
            // Stop audio when mouse is released
            audioSource.Stop();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Create explosion effect
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
        }

        // End the game
        GameManager.gameOver = true;

        // Destroy the player
        Destroy(gameObject);
    }
}
