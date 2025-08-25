using System.Collections;
using UnityEngine;

public class BulletButter : Bullet
{
    public float slowDuration; //// Làm chậm zombie

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombies zombies = collision.GetComponent<Zombies>();
            if (zombies != null)
            {
                zombies.TakeDame(damage);
                zombies.Freeze(slowDuration);
                Destroy(gameObject);
            }
        }
    }
}
