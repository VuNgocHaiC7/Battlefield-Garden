using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage;
    [SerializeField] public int laneIndex;

    public void OnBecameInvisible()
    {
        Destroy(gameObject); // Khi bullet ra khỏi màn hình, tự hủy
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombies zombie = collision.GetComponent<Zombies>();
            if (zombie != null && zombie.isRealZombie == false)
            {
                return;
            }
            zombie.TakeDame(damage);
            Destroy(gameObject);
        }

        if (collision.CompareTag("Shield"))
        {
            Shield shield = collision.GetComponent<Shield>();
            if (shield != null)
            {
                shield.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }
    }

}
