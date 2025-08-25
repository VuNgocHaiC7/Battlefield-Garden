using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunSpawn : MonoBehaviour
{
    public GameObject sunPrefab;
    public float minX, maxX; // Pham vi roi
    public float spawnHeight; // Vi tri bat dau roi
    public float spawnWait; // Khoang thoi gian giua cac lan spawn
    public float initiaDelay = 5f; // Chờ vài giây sau khi nhấn Start Game

    private bool _gameStarted = false;


    private void Start()
    {
        if (!_gameStarted)
        {
            _gameStarted = true;
            StartCoroutine(SpawnSun());
        }
    }

    private IEnumerator SpawnSun()
    {
        yield return new WaitForSeconds(initiaDelay);
        while (true)
        {
            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPos = new Vector3(randomX, spawnHeight, 0);
            Instantiate(sunPrefab, spawnPos, Quaternion.identity);
            yield return new WaitForSeconds(spawnWait);
        }
    }
}
