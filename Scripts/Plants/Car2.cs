using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Car2 : MonoBehaviour
{
    public GridInClid gridManager1;
    public GridManager gridManager2;
    public int rowToRun;
    public float speed = 5f;

    private Vector3[] pathPoint;
    private int currentIndex = 0;
    private bool _isMoving = false;

    private void Start()
    {
        if(gridManager1 == null)
        {
            GameObject obj1 = GameObject.Find("GridManagerGround1");
            if(obj1 != null)
                gridManager1 = obj1.GetComponent<GridInClid>();
        }

        if(gridManager2 == null)
        {
            GameObject obj2 = GameObject.Find("GridManagerGround2");
            if (obj2 != null)
                gridManager2 = obj2.GetComponent<GridManager>();
        }

        int totalColumns = gridManager1.columns + gridManager2.columns;
        pathPoint = new Vector3[totalColumns];

        int index = 0;

        for(int i=0; i < gridManager1.columns; i++)
        {
            if(gridManager1.gridCells[i, rowToRun] != null)
            {
                pathPoint[index++] = gridManager1.gridCells[i, rowToRun].transform.position;
            }

        }

        for(int i=0; i < gridManager2.columns; i++)
        {
            if (gridManager2.gridCells[i, rowToRun] != null)
            pathPoint[index++] = gridManager2.gridCells[i, rowToRun].transform.position;
        }

        if (index == 0)
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (_isMoving)
        {
            if (currentIndex < pathPoint.Length)
            {
                transform.position = Vector3.MoveTowards(transform.position, pathPoint[currentIndex], speed * Time.deltaTime);

                if (Vector3.Distance(transform.position, pathPoint[currentIndex]) < 0.05f)
                {
                    currentIndex++;
                }
            }
            else
            {
                transform.position += Vector3.right * speed * Time.deltaTime;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombies zombies = collision.GetComponent<Zombies>();
            if (zombies != null)
            {
                zombies.Die();

                if (!_isMoving)
                {
                    _isMoving = true;
                }
            }
        }
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
