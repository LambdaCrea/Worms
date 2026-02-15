using System;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    public GameObject Grenade;
    public int health = 10;
    public float throwForce;
    public Transform shotPoint;

    public bool shot = false;
    public int damage = 10;

    public  GameObject newGrenade;

    void Update()
    {
        if (GetComponentInParent<Tank>().isActive)
        {
            Vector2 shooterPosition = transform.position;
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mousePosition - shooterPosition;

            transform.right = direction;

            if (Input.GetMouseButtonDown(0))
            {
                ThrowGrenade();
            }
        }
    }

    void ThrowGrenade()
    {
        if (!shot)
        {
            newGrenade = Instantiate(Grenade, shotPoint.position, shotPoint.rotation);
            newGrenade.GetComponent<Rigidbody2D>().linearVelocity = transform.right * throwForce;
            shot = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Killzone"))
        {
            Debug.Log("Killzone");
            health = 0;
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            Debug.Log("Player");
            GameObject entity = collision.gameObject;
            entity.GetComponent<Tank>().health -= damage;
        }

        health = 0;
    }

}
