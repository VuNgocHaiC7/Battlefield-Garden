using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public GameObject gridCellPrefabs;
    public GridType gridType;
    public int columns, rows;
    public float cellWidth, cellHeight; // Mỗi ô có độ rộng và cao 
    public float startX, startY; // Điểm bắt dầu của lưới bắt đầu từ góc trên cùng bên trái

    public GameObject[,] gridCells;

    private void Awake()
    {
        gridCells = new GameObject[columns, rows]; // Tạo mảng 2 chiều để lưu các ô lưới
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                Vector3 position = new Vector3(startX + j * cellWidth, startY - i * cellHeight, 0);
                /* Trục x dời sang phải theo cột, trục y dời sang xuống theo hàng do vậy nên phải -i */

                GameObject cell = Instantiate(gridCellPrefabs, position, Quaternion.identity);
                cell.transform.parent = transform; //Gán vào GridManager để nằm gọn vào GridManager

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
