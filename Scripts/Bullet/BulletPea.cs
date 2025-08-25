using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPea : Bullet
{
    public float speed = 5f;

    private void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.CompareTag("DestroyBullet"))
        {
            Destroy(gameObject);
        }
    }
}
