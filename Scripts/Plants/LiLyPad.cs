using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiLyPad : Plant
{
    private bool isInitialized = false;

    protected override void Start()
    {
        plantType = PlantType.Water;
        base.Start();
    }

    private void Update()
    {
        if (!isInitialized && plantedCell != null)
        {
            isInitialized = true;
            if (plantedCell.GetGridType() != GridType.Water)
            {
                //Debug.Log("Lá bèo không nằm trên ô nước! Loại ô: " + plantedCell.GetGridType());
                plantedCell.SetPlant(null);
                Destroy(gameObject);
            }
            else
            {
                //Debug.Log(" Lá bèo đã trồng đúng ô nước");
            }
        }
    }

    private void OnDestroy()
    {
        if (plantedCell != null && plantedCell.GetLiLyPad() == gameObject)
        {
            plantedCell.SetPlant(null);
        }
    }
}
