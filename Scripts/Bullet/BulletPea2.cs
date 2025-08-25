using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPea2 : Bullet
{
    public float speed;
    private float direction = 1;
    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void SetDirection(int dir)
    {
        direction = dir;
        transform.localScale = new Vector3(originalScale.x * dir, originalScale.y, originalScale.z);
    }

    private void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime * direction);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombies zombies = collision.GetComponent<Zombies>();
            if (zombies != null)
            {
                zombies.TakeDame(damage);
            }
            Destroy(gameObject);
        }
    }
}
