using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieE : Zombies
{
    public GameObject bulletPrefabs;    // Đạn mà zombie sẽ ném
    public float throwInterval;    // Khoảng thời gian giữa các lần ném
    public float stopDistance;          // Quãng đường đi trước khi dừng
    public Transform firePoint;

    private bool _hasStopped = false;

    protected override void Update()
    {
        if (!_hasStopped && !isFrozen && !_isAttacking)
        {
            Move();
            if (transform.position.x <= stopDistance)
            {
                _hasStopped = true;
                StartCoroutine(StartThrowingProjectiles());
            }
        }
        else if (!_isAttacking && !_hasStopped)
        {
            Move();
        }

    }

    private IEnumerator StartThrowingProjectiles()
    {


        while (true)
        {
            List<Plant> targetPlants = FindPlantsInLane();   // Tìm danh sách cây
            if(targetPlants.Count == 0) //Không còn cây 
            {
                _hasStopped = false;   // Cho phép Zombie tiếp tục di chuyển
                yield break;     // Dừng Coroutine này
            }
            Plant lowesPlant = targetPlants[0];
            {
                if (lowesPlant != null)
                {
                    ThrowProjectitle(lowesPlant);
                    yield return new WaitForSeconds(throwInterval);
                }
            }
        }
    }

    private List<Plant> FindPlantsInLane()
    {
        List<Plant> plantsInlane = new List<Plant>();   // Tạo danh sách mới
        Plant[] allPlants = FindObjectsOfType<Plant>(); // Tìm tất cả cây
        foreach (var plant in allPlants)
        {
            if (plant.laneIndex == this.laneIndex)  // Kiểm tra cây cùng hàng
            {
                plantsInlane.Add(plant);
            }
        }

        // Sắp xếp cây theo vị trí từ dưới lên trên
        plantsInlane.Sort((a,b) => a.transform.position.x.CompareTo(b.transform.position.x));
        return plantsInlane;
    }

    private void ThrowProjectitle(Plant target)
    {
        GameObject projectile = Instantiate(bulletPrefabs, firePoint.position, Quaternion.identity);
        projectile.GetComponent<BulletFromZombie>().SetTarget(target, laneIndex);
    }
}
