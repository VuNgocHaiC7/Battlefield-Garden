using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GridType[] laneGridType;
    public GameObject[] zombiePrefabs;
    public static ZombieSpawner ins;

    [SerializeField]public float spawnRate;
    public int totalZombies;// Tổng số zombie của wave
    public int finalTotalAttack;// Số zombie tổng tấn công
    public float initiaDelay = 5f; // Chờ vài giây sau khi nhấn Start Game
    public float[] lanePosition; // Số hàng spawn

    private int _zombiesSpawn = 0;// Số zombie đã spawn
    private bool _gameStarted = false;
    private bool _gameFinished = false;

    private void Awake()
    {
        ins = this;
    }

    private void Start()
    {
        if (!_gameStarted)
        {
            _gameStarted = true;
            StartCoroutine(SpawnZombie());
        }
    }

    private IEnumerator SpawnZombie()
    {
        yield return new WaitForSeconds(initiaDelay);

        while (_zombiesSpawn < (totalZombies - finalTotalAttack))
        {
            spawnRate = Random.Range(5,10);
            SpawnSingleZombie();
            _zombiesSpawn++;
            //Debug.Log("Spawn Normal Zombie: " + _zombiesSpawn);
            yield return new WaitForSeconds(spawnRate);
        }
    }

    private void SpawnSingleZombie()
    {
        if(_zombiesSpawn >= totalZombies)
            return;

        int randomZombieIndex = Random.Range(0,zombiePrefabs.Length);
        GameObject prefab = zombiePrefabs[randomZombieIndex];

        Zombies zombiesScript = prefab.GetComponent<Zombies>();
        if (zombiesScript == null)
        {
            Debug.LogWarning("Prefabs not script Zombies!");
            return;
        }
        ZombieType type = zombiesScript.zombieType;

        List<int> validLanes = new List<int>();
        for (int i = 0; i < laneGridType.Length; i++)
        {
            if((type == ZombieType.Ground && laneGridType[i] == GridType.Ground) || 
                (type == ZombieType.Water && laneGridType[i] == GridType.Water))
            {
                validLanes.Add(i);
            }
        }

        if(validLanes.Count == 0)
        {
            Debug.LogWarning("No valid lanes for zombie type: " + type);
            return;
        }

        int randomLane = validLanes[Random.Range(0, validLanes.Count)];
        float randowmY = lanePosition[randomLane];
        Vector3 spawnPos = new Vector3(5.7f, randowmY, 0);

        //int radomZombieIndex = Random.Range(0, zombiePrefabs.Length);
        GameObject newZombie = Instantiate(prefab, spawnPos, Quaternion.identity);
        newZombie.GetComponent<Zombies>().SetLaneIndex(randomLane);
    }

    public void FinalAttack()
    {
        if (_gameFinished)
        {
            return;
        }
        _gameFinished = true;
        StartCoroutine(SpawnFinalWave());
    }

    private IEnumerator SpawnFinalWave()
    {
        //Debug.Log("BẮT ĐẦU FINAL ATTACK!");
        for (int i = 0; i < finalTotalAttack; i++)
        {
            SpawnSingleZombie();
            //Debug.Log("Spawn Final Attack Zombie: " + (i + 1));
            yield return new WaitForSeconds(1f);
        }
    }
}
