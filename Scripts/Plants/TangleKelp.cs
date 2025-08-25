using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TangleKelp : Plant
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombies zombies = collision.GetComponent<Zombies>();
            if (zombies != null && zombies.isRealZombie)
            {
                Destroy(zombies.gameObject);
                Destroy(gameObject);
            }
        }
    }
}
