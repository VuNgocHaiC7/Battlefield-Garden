using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunFlower : Plant
{
    public GameObject sunPrefab;
    public Transform sunSpawnPoint;
    public float sunSpawnTime;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();
        StartCoroutine(GenerateSun());
    }

    private IEnumerator GenerateSun()
    {
        while (true)
        {
            yield return new WaitForSeconds(sunSpawnTime);
            SpawnSun();
        }
    }

    private void SpawnSun()
    {
        if (sunPrefab != null && sunSpawnPoint != null)
        {
            Instantiate(sunPrefab, sunSpawnPoint.position, Quaternion.identity);
        }
    }
}
