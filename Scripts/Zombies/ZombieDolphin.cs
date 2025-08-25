using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieDolphin : Zombies
{
    public GameObject dolphinZombiePrefab;
    private bool _isSwitched = false;

    protected override void Update()
    {
        base.Update();
        if (!_isSwitched && transform.position.x <= GetWaterEntryX())
        {
            _isSwitched = true;
            SwitchToUnderWaterZombie();
        }
    }

    private float GetWaterEntryX()
    {
        return 4.0f;
    }

    private void SwitchToUnderWaterZombie()
    {
        GameObject newZombie = Instantiate(dolphinZombiePrefab, transform.position, Quaternion.identity);
        Zombies newScript = newZombie.GetComponent<Zombies>();
        if (newScript != null)
        {
            newScript.laneIndex = this.laneIndex;
        }
        Destroy(gameObject);
    }
}
