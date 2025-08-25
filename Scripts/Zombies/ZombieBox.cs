using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieBox : Zombies
{
    public float explosionRadius; //Bán kính nổ
    public int explosionDamage; //Sát thương nổ
    public float triggerX; // Vị trí nổ nhất định
    public SpriteRenderer _spriteRendererBox;

    private bool _isExploding = false;
    private Color _originalColor;

    private void Start()
    {
        if (_spriteRendererBox == null)
        {

            _spriteRendererBox = GetComponent<SpriteRenderer>();
        }
    }

    protected override void Update()
    {
        base.Update();

        if (!_isExploding && transform.position.x <= triggerX)
        {
            StartCoroutine(ExplodeSequece());
        }
    }

    private IEnumerator ExplodeSequece()
    {
        _isExploding = true;
        speed = 0;

        if (_spriteRendererBox != null)
        {
            _spriteRendererBox.color = Color.red;
        }
        yield return new WaitForSeconds(1f);
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D col in colliders)
        {
            Plant plant = col.GetComponent<Plant>();
            if (plant != null)
            {
                plant.TankDamagePlant(explosionDamage);
            }
        }
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
