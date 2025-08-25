using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Pearshooter : Plant
{
    public GameObject bulletPrefabs; // Prefab viên đạn
    public Transform firePonit; // Vị trí bắn đạn
    public float fireRate = 2f; // Tốc độ bắn (mỗi 2s bắn 1 viên)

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
        Instantiate(bulletPrefabs, firePonit.position, Quaternion.identity);
    }
    
}
