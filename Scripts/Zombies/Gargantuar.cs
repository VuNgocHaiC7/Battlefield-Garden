using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gargantuar : Zombies
{
    public GridInClid gridInClid;
    public GridManager gridManager;

    private Vector3[] pathPoints;
    private int currentPathIndex = 0;

    public GameObject isBabyZombiePrefab;
    private bool _hasThrownImp = false;

    private void Start()
    {
        if (gridInClid == null)
        {
            GameObject obj1 = GameObject.Find("GridManagerGround1");
            if (obj1 != null)
                gridInClid = obj1.GetComponent<GridInClid>();
        }
        if (gridManager == null)
        {
            GameObject obj2 = GameObject.Find("GridManagerGround2");
            if (obj2 != null)
                gridManager = obj2.GetComponent<GridManager>();
        }

        SetupFullPath();
    }

    private void SetupFullPath()
    {
        if (gridInClid == null || gridManager == null)
        {
            return;
        }

        int totalColums = gridInClid.columns + gridManager.columns;
        pathPoints = new Vector3[totalColums];

        int index = 0;

        for (int i = gridManager.columns - 1; i >= 0; i--)
        {
            GameObject cell = gridManager.gridCells[i, laneIndex];
            pathPoints[index++] = cell.transform.position;
        }

        for (int i = gridInClid.columns - 1; i >= 0; i--)
        {
            GameObject cell = gridInClid.gridCells[i, laneIndex];
            pathPoints[index++] = cell.transform.position;
        }
    }
    protected override void Move()
    {
        if (pathPoints == null || pathPoints.Length == 0 || currentPathIndex >= pathPoints.Length)
        {
            transform.position += Vector3.left * speed * Time.deltaTime;
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, pathPoints[currentPathIndex], speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pathPoints[currentPathIndex]) < 0.05f)
        {
            currentPathIndex++;

            if (currentPathIndex >= pathPoints.Length)
            {
                pathPoints = null;
            }
        }
    }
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

    protected override void Update()
    {
        base.Update();
        
        if (!_hasThrownImp && hp <= 200 && isBabyZombiePrefab != null)
        {
            ThrowImp();
        }
    }

    private void ThrowImp()
    {
        _hasThrownImp = true;

        Vector3 spawnPosition = transform.position + new Vector3(-0.5f, 0f, 0f);
        GameObject imp = Instantiate(isBabyZombiePrefab, spawnPosition, Quaternion.identity);

        Zombies impScript = imp.GetComponent<Zombies>();
        if (impScript != null)
        {
            impScript.SetLaneIndex(laneIndex);
        }
    }
}
