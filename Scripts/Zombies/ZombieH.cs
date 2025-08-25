using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieH : Zombies
{
    public GameObject swimmingZombiePrefabs;
    private bool _hasSwitchedToSwimming = false;

    protected override void Move()
    {
        base.Move();

        if (!_hasSwitchedToSwimming && transform.position.x <= GetFisrtWaterGridX())
        {
            SwitchToSwimmingObject();
        }
    }

    private float GetFisrtWaterGridX()
    {
        return 4.0f;
    }

    private void SwitchToSwimmingObject()
    {
        _hasSwitchedToSwimming = true;

        GameObject swimmingObject = Instantiate(swimmingZombiePrefabs, transform.position, Quaternion.identity);

        Zombies swimZom = swimmingObject.GetComponent<Zombies>();
        if(swimZom != null)
        {
            swimZom.hp = this.hp;
            swimZom.speed = this.speed;
            swimZom.laneIndex = this.laneIndex;
        }
        Destroy(this.gameObject);
    }
}
