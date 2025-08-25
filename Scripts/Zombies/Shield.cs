using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : MonoBehaviour
{

    public float shieldHp; //HP của khiên
    public event Action OnshieldDestroyed;
    private SpriteRenderer _spriteRenderer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Bullet bullet = collision.GetComponent<Bullet>();
        if (bullet != null)
        {
            TakeDamage(bullet.damage);
            Destroy(collision.gameObject);
        }
    }

    public void TakeDamage(float damage)
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
        shieldHp -= damage;
        StartCoroutine(FlashRed());
        if (shieldHp <= 0)
        {
            OnshieldDestroyed?.Invoke();
            Destroy(gameObject);
        }
    }

    private IEnumerator FlashRed()
    {
        _spriteRenderer.color = Color.yellow;
        yield return new WaitForSeconds(0.2f);
        _spriteRenderer.color = Color.white;
    }
}
