using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieK_2 : Zombies
{
    public GameObject attackZombiePrefab;
    private bool _isSwitching = false;

    private void Start()
    {
        isRealZombie = false;
        gameObject.tag = "Untagged";
    }


    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isSwitching)
            return;
        if (collision.CompareTag("Plant"))
        {
            _isSwitching = true;
            SwitchToAttackZombie(collision.transform);
        }
    }

    private void SwitchToAttackZombie(Transform targetPlant)
    {
        if(attackZombiePrefab == null)
        {
            return;
        }
        GameObject realZombie = Instantiate(attackZombiePrefab, transform.position, Quaternion.identity);
        realZombie.tag = "Zombie";
        Zombies realZombieScript = realZombie.GetComponent<Zombies>();
        if (realZombieScript != null)
        {
            realZombieScript.SetLaneIndex(laneIndex);
            realZombieScript.isRealZombie = true;
        }
        Destroy(gameObject);
    }
}
