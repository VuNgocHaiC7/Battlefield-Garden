using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombies : MonoBehaviour
{
    public ZombieType zombieType;
    public float speed;
    public float originalSpeed; // Tốc độ ban đầu
    public float hp;
    public int damage;
    public float attackRate;
    public bool isRealZombie = true;
    [SerializeField]public int laneIndex; //Hàng mà zombie đi vào
    [SerializeField]public bool isFrozen = false;

    private SpriteRenderer _spriteRenderer; // Effect để biết zombie đang bị bắn
    [SerializeField]protected bool _isAttacking = false;
    public Plant targetPlant;

    protected virtual void Update()
    {
        //Debug.Log(gameObject.name + " - isFrozen: " + isFrozen);
        if (!_isAttacking && !isFrozen)
        {
            Move();
        }   
    }

    protected virtual void Move()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }

    public virtual void TakeDame(int damage)
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        hp -= damage;
        StartCoroutine(FlashRed());
        if (hp <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        WaveManager waveManager = FindAnyObjectByType<WaveManager>();
        if (waveManager != null)
        {
            waveManager.UpdateWaveProgress();
        }
        Destroy(gameObject);
    }

    private IEnumerator FlashRed()
    {
        _spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        _spriteRenderer.color = Color.white;
    }


    public void SetLaneIndex(int lane)
    {
        laneIndex = lane;
    }

    public IEnumerator AttackPlant()
    {
        while (targetPlant != null && targetPlant.hp > 0)
        {
            targetPlant.TankDamagePlant(damage);
            yield return new WaitForSeconds(attackRate);
        }
        _isAttacking = false;
        targetPlant = null;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Plant"))
        {
            _isAttacking = true;
            targetPlant = collision.GetComponent<Plant>();
            if (targetPlant != null && targetPlant.hp > 0)
            {
                _isAttacking = true;
                StartCoroutine(AttackPlant());
            }
        }

        if (collision.CompareTag("DeathZone"))
        {
            GameUIManager.instance.GameOver();
        }
    }
    public void Freeze(float duration)
    {
        if(isFrozen) return;

        isFrozen = true;
        originalSpeed = speed;
        speed = 0;
        //Debug.Log(gameObject.name + " đã bị đóng băng!");

        Invoke(nameof(Unfreeze), duration); // Gọi hàm Unfreeze() sau khoảng thời gian 'duration'
    }

    public void Unfreeze()
    {
        if(!isFrozen) return ;

        isFrozen = false ;
        speed = originalSpeed;
        //Debug.Log(gameObject.name + " đã được giải băng!");
    }
}
