using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlowerPot : Plant
{
    private bool _isInitialized = false;

    protected override void Start()
    {
        plantType = PlantType.Pot;
        base.Start();
    }

    private void Update()
    {
        if (!_isInitialized && plantedCell != null)
        {
            _isInitialized = true;

            if (plantedCell.GetGridType() != GridType.Roof)
            {
                plantedCell.SetPlant(null);
                Destroy(gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        if (plantedCell != null && plantedCell.GetPot() == gameObject)
        {
            plantedCell.SetPlant(null);
        }
    }
}
