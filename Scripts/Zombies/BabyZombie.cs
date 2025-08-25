using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BabyZombie : Zombies
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        if (collision.CompareTag("AreaPlant"))
        {
            Plant[] plants = FindObjectsOfType<Plant>();
            foreach (Plant plant in plants)
            {
                plant.StartShooting();
            }
        }
    }
}
