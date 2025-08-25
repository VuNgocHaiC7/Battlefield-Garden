using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peashooter2Head : Plant
{
    public GameObject bulletPrefab;
    public Transform firePointLeft, firePointRight;
    public float fireRate = 2.0f;

    private WaveManager _waveManager;
    private float _nextFireTime = 0f;

    protected override void Start()
    {
        base.Start();
        _waveManager = FindAnyObjectByType<WaveManager>();
    }

    private void Update()
    {
        if (_waveManager.isGameover) return;

        if (IsZombieLane() && StartShooting() && Time.time >= _nextFireTime)
        {
            Shoot();
            _nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        FireBullet(firePointRight, 1);
        StartCoroutine(FireTwoBulletsFromLeft());
    }

    private IEnumerator FireTwoBulletsFromLeft()
    {
        FireBullet(firePointLeft, -1);
        yield return new WaitForSeconds(0.5f);
        FireBullet(firePointLeft, -1);
    }

    private void FireBullet(Transform firePoint, int direction)
    {
        if (firePoint == null || bulletPrefab == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        BulletPea2 bulletScript = bullet.GetComponent<BulletPea2>();
        if (bulletScript != null)
        {
            bulletScript.SetDirection(direction);
        }
    }
}
