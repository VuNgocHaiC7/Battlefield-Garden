using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieG : Zombies
{
    public float emergeDelay = 0.5f; // Delay để trồi lên

    private bool _hasEmerged = false;

    protected override void Update()
    {
        if (!_isAttacking && !isFrozen && _hasEmerged)
        {
            Move();
        }
    }

    private void Start()
    {
        StartCoroutine(Emerge());
    }

    private IEnumerator Emerge()
    {
        yield return new WaitForSeconds(emergeDelay);
        _hasEmerged = true;
    }

    protected override void Move()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }
}
