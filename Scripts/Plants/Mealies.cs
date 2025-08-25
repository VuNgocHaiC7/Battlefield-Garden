using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mealies : Plant
{
    public GameObject bulletCornKernel; // Đạn bắp
    public GameObject bulletButter; // Đạn bơ 
    public Transform firePoint;
    public float fireRate; // delay fire
    public float flightDuration; // Thời gian bay

    private float _nextFireTime = 0f;
    private WaveManager _waveManager;

    protected override void Start()
    {
        base.Start();
        _waveManager = FindObjectOfType<WaveManager>();
    }

    private void Update()
    {
        if(_waveManager.isGameover) return;

        if (IsZombieLane() && Time.time > _nextFireTime)
        {
            Shoot();
            _nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        Vector3 targetPostion = GetNearestZombiePosition();
        GameObject bulletPrefabs = GetRandomBullet();
        GameObject bullet = Instantiate(bulletPrefabs, firePoint.position, Quaternion.identity);

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.laneIndex = laneIndex;
        }

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            LaunchProjectile(rb, firePoint.position, targetPostion);
        }
    }

    private GameObject GetRandomBullet()
    {
        float chance = Random.value;
        return (chance < 0.25f) ? bulletButter : bulletCornKernel;
        // 25% bắn bơ, còn lại bắn bắp
    }

    private Vector3 GetNearestZombiePosition()
    {
        Zombies[] zombies = FindObjectsOfType<Zombies>();
        float minDistance = Mathf.Infinity;
        Vector3 targetPos = Vector3.zero;   // Vị trí mục tiêu ban đầu chưa xác định

        foreach (Zombies zomb in zombies)
        {
            if (zomb.laneIndex == laneIndex)    // Nếu zombie có cùng hàng
            {
                float distance = Vector3.Distance(transform.position, zomb.transform.position); // Trả khoảng cách giữa a và b
                if (distance < minDistance) // Nếu khoảng cách hiện tại nhỏ hơn 
                {
                    minDistance = distance; // Update lại khoảng cách với zombie;
                    targetPos = zomb.transform.position; // Ghi lại vị trí của zombie 
                }
            }
        }
        return targetPos; // Trả vị trí zombie
    }

    private void LaunchProjectile(Rigidbody2D rb, Vector3 startPosition, Vector3 targetPosition)
    {
        float gravity = Mathf.Abs(Physics2D.gravity.y);
        Vector2 direction = targetPosition - startPosition;

        float distanceX = direction.x;
        float distanceY = direction.y;

        // Nếu flightDuration quá nhỏ, đặt tối thiểu là 0.5 giây
        float timeToReachTarget = Mathf.Max(flightDuration, 0.5f);

        // Tính vận tốc cần thiết theo trục X và Y
        float velocityX = distanceX / timeToReachTarget;
        float velocityY = (distanceY / timeToReachTarget) + (0.5f * gravity * timeToReachTarget);

        // Gán vận tốc cho Rigidbody2D
        rb.velocity = new Vector2(velocityX, velocityY);
        rb.gravityScale = 1f; // Bật trọng lực để viên đạn rơi xuống zombie
    }
}

