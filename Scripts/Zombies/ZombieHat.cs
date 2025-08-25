using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieHat : Zombies
{
    public GameObject zombieGPrefabs;
    private GridManager _gridManager;
    private Vector3 _endPosition;

    private void Start()
    {
        _gridManager = FindObjectOfType<GridManager>();

        if (_gridManager == null)
        {
            return;
        }

        float x = _gridManager.startX + 0 * _gridManager.cellWidth;
        float y = _gridManager.startY - laneIndex * _gridManager.cellHeight;
        _endPosition = new Vector3(x, y, 0);

        Vector3 pos = transform.position;
        pos.y = _endPosition.y;
        transform.position = pos;

        GetComponent<Zombies>().isRealZombie = false;

        
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }
    }

    protected override void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, _endPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, _endPosition) < 0.05f)
        {
            SpawnRealZombie();
            Destroy(gameObject);
        }
    }

    private void SpawnRealZombie()
    {
        if (zombieGPrefabs == null)
        {
            return ;
        }
        GameObject zombierReal = Instantiate(zombieGPrefabs, _endPosition, Quaternion.identity);

        zombierReal.transform.position = _endPosition;
        ZombieG g = zombierReal.GetComponent<ZombieG>();
        if (g != null)
        {
            g.SetLaneIndex(laneIndex);
        }
    }
}
