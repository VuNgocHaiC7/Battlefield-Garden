using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieK_3 : Zombies
{
    public GameObject underWaterZombiePrefabs;

    protected override void Update()
    {
        base.Update();
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isAttacking || !collision.CompareTag("Plant"))
            return;

        Plant hitPlant = collision.GetComponent<Plant>();
        if(hitPlant == null)
            return;

        Plant preferredPlant = null;
        Transform gridCell = hitPlant.transform.parent;

        foreach (Transform child in gridCell)
        {
            Plant p = child.GetComponent<Plant>();
            if (p != null & p.hp > 0 && p!= hitPlant)
            {
                preferredPlant = p;
                break;
            }
        }
        
        if(preferredPlant != null)
        {
            targetPlant = preferredPlant;
        }
        else
        {
            targetPlant = hitPlant;
        }

        if (targetPlant.hp > 0)
        {
            _isAttacking = true;
            StartCoroutine(AttackPlantAndCheck());
        }

        if (collision.CompareTag("DeathZone"))
        {
            GameUIManager.instance.GameOver();
        }
    }

    private IEnumerator AttackPlantAndCheck()
    {
        while (targetPlant != null && targetPlant.hp > 0)
        {
            targetPlant.TankDamagePlant(damage);
            yield return new WaitForSeconds(attackRate);
        }

        _isAttacking = false ;
        SwitchToUnderWaterZombie();
    }

    private void SwitchToUnderWaterZombie()
    {
        GameObject underWaterZombie = Instantiate(underWaterZombiePrefabs, transform.position, Quaternion.identity);
        Zombies underwaterScript = underWaterZombie.GetComponent<Zombies>();
        if (underwaterScript != null)
        {
            underwaterScript.laneIndex = this.laneIndex;
            underwaterScript.hp = this.hp;
        }
        Destroy(gameObject);
    }
}
