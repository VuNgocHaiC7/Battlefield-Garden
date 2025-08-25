using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlantSelector : MonoBehaviour
{
    
    public List<GameObject> availablePlant = new List<GameObject>();// Danh sách cây có thể chọn

    [SerializeField]private GameObject _selectPlantPrefabs; //Cây đang chọn
    private GameObject _objectCooldowm;// Cooldown của cây đang chọn
    private ShopSunManager _shopSunManager;

    private void Start()
    {
        _shopSunManager = FindObjectOfType<ShopSunManager>();
        _selectPlantPrefabs = null;
    }

    public void SelectPlant(GameObject plantPrefab)
    {
        if(plantPrefab == null) return;

        _selectPlantPrefabs = plantPrefab;

        Plant plant = _selectPlantPrefabs.GetComponent<Plant>();


        if (plant != null && _shopSunManager != null)
        {
            _shopSunManager.SelectedPlant(plant.cost);
        }
    }

    public void SetCooldown(GameObject cooldown)
    {
        _objectCooldowm = cooldown;
        Cooldown cooldownScript = _objectCooldowm.GetComponent<Cooldown>();
        cooldownScript.bogoc.SetActive(true);
    }

    public void TryPlant(GridCell cell)
    {

        if (_selectPlantPrefabs == null)
        {
            //Debug.LogWarning("Không có cây nào được chọn để trồng.");
            return;
        }

        Plant plantData = _selectPlantPrefabs.GetComponent<Plant>();
        
        if (plantData == null)
        {
            //Debug.LogWarning("Cây được chọn không có thành phần Plant.");
            return;
        }

        if (!cell.CanPlacePlant(_selectPlantPrefabs))
        {
            //Debug.LogWarning("Không thể đặt cây tại ô này.");
            return;
        }

        if (!_shopSunManager.HasEnoughSun(plantData.cost))
        {
            //Debug.LogWarning("Không đủ nắng để trồng cây.");
            return;
        }

        GameObject plant = Instantiate(_selectPlantPrefabs, cell.transform.position, Quaternion.identity);
        _shopSunManager.SubtractionPlant(_selectPlantPrefabs, plantData.cost);

        Plant plantScript = plant.GetComponent<Plant>();
        if (plantScript != null)
        {
            plantScript.SetPlantedCell(cell);
        }

        if (_objectCooldowm != null)
        {
          
            Cooldown cooldownScript = _objectCooldowm.GetComponent<Cooldown>();
            if (cooldownScript != null)
            {
                cooldownScript.StartCooldown();
            }
        }

        cell.SetPlant(plant); // Đánh dấu ô đã có cây
        _selectPlantPrefabs = null;
    }

}
