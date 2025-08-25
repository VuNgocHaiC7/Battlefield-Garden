using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridInClid : MonoBehaviour
{
    public GameObject gridCellPrefabs;
    public GridType gridType;
    public int columns, rows;
    public float cellWidth, cellHeight;
    public float startX, startY;
    public float heighOffsetPerColumn = 0.2f;

    private bool _isSloped = true;

    public GameObject[,] gridCells;

    private void Awake()
    {
        gridCells = new GameObject[columns, rows]; 
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                float offsetY = _isSloped ? (columns - 1 - j) * heighOffsetPerColumn : 0f;

                Vector3 position = new Vector3(startX + j * cellWidth, startY - i * cellHeight - offsetY, 0);

                GameObject cell = Instantiate(gridCellPrefabs, position, Quaternion.identity);
                cell.transform.parent = transform;

                gridCells[j, i] = cell; // Lưu ô vào mảng 2 chiều

                GridCell cellScript = cell.GetComponent<GridCell>();
                if (cellScript != null)
                {
                    cellScript.gridType = gridType;
                }
            }
        }
    }
}
