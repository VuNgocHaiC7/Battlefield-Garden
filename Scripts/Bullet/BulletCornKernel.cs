using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletCornKernel : Bullet
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Zombie"))
        {
            Zombies zombies = collision.GetComponent<Zombies>();
            if (zombies != null && zombies.laneIndex == laneIndex)
            {
                zombies.TakeDame(damage);
                Destroy(gameObject);
            }
        }
    }
}
