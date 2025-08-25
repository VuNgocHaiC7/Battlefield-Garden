using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plant : MonoBehaviour
{
    public int cost;
    public float hp;

    protected GridCell plantedCell;
    public PlantType plantType = PlantType.Ground;
    [SerializeField] public int laneIndex;
    private bool _isShooting = false; // Kiểm soát bắn
    private SpriteRenderer _spriteRenderer; // Effect đổi màu khi bị tấn công

    protected virtual void Start()
    {
        laneIndex = FindLaneIndex(transform.position.y);
        _isShooting = true;
    }


    public bool StartShooting()
    {
        _isShooting = true;
        return _isShooting;
    }

    public bool StopShooting()
    {
        _isShooting = false;
        return _isShooting;
    }


    public void TankDamagePlant(float damage)
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        hp -= damage;
        StartCoroutine(FlashRed());
        if (hp <= 0)
        {
            Destroy(gameObject);
        }

    }

    private IEnumerator FlashRed()
    {
        _spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        _spriteRenderer.color = Color.white;
    }

    private int FindLaneIndex(float yPosition)
    {
        float minDistance = Mathf.Infinity;
        int closestLane = -1; // chưa có hàng nào được xác định.
        for (int i = 0; i < ZombieSpawner.ins.lanePosition.Length; i++)
        {
            float distance = Mathf.Abs(yPosition - ZombieSpawner.ins.lanePosition[i]); // tính khoảng cách tuyệt đối giữa Peashooter và lane thứ i.
            if (distance < minDistance)
            {
                minDistance = distance;
                closestLane = i;
            }//Nếu khoảng cách distance nhỏ hơn minDistance hiện tại thì lưu vị trí hiện tại cho peashooter
        }
        return closestLane;
    }

    public bool IsZombieLane()
    {
        Zombies[] allZombies = FindObjectsOfType<Zombies>();
        foreach (Zombies zombies in allZombies)
        {
            if (zombies != null && zombies.gameObject.activeSelf && zombies.laneIndex == laneIndex && zombies.isRealZombie)
            {
                return true;
            }
        }
        return false;
    }

    public void SetPlantedCell(GridCell cell)
    {
        plantedCell = cell;
    }
}
