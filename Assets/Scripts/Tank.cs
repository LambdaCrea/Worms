using Unity.VisualScripting;
using UnityEngine;

public class Tank : MonoBehaviour
{
    public bool isActive = false;

    public float speed = 5;

    int maxHealth = 100;
    public int health;

    private void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        if (isActive)
        {
            // Get input from the "Horizontal" and "Vertical" axes
            float moveX = Input.GetAxis("Horizontal");

            // Move the player
            Vector3 movement = new Vector3(moveX, 0, 0);
            transform.Translate(movement * speed * Time.deltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Killzone"))
        {
            Debug.Log("Player Killzone");
            health = 0;
        }
    }
}
