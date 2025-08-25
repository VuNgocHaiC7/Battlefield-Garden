using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    public float speed = 5f;

    private bool _isMoving = false;

    private void Update()
    {
        if (_isMoving)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
    }
   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombies zombies = collision.GetComponent<Zombies>();
            if(zombies != null)
            {
                _isMoving = true;
                zombies.Die();
            }
        }
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject); // Khi xe ra khỏi màn hình, tự hủy
    }
}
