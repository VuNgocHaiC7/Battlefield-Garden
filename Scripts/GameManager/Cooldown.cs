using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Cooldown : MonoBehaviour
{
    public float cooldown;
    public GameObject obCooldown;
    public Button plantButton;
    public GameObject bogoc;
    public int plantCost;

    [SerializeField]private bool _isClickButton;
    private Image _cooldownImage;

    [SerializeField]private static GameObject _boGocPrefabs;

    private void Start()
    {
        _isClickButton = false;
        if (obCooldown != null)
        {
            _cooldownImage = obCooldown.GetComponent<Image>();
            if (_cooldownImage != null)
            {
                _cooldownImage.fillAmount = 0;
            }
            obCooldown.SetActive(false);
        }

        if (bogoc != null)
        {
            bogoc.SetActive(false);
        }

        if (plantButton != null)
        {
            plantButton.onClick.AddListener(OnPlantButtonClick);
        }
    }

    private void OnPlantButtonClick()
    {
        // Không bật bogoc nếu đang trong cooldown
        if (_isClickButton)
        {
            bogoc.SetActive(false);
            return;
        }

        // Nếu đã có bogoc khác bật, tắt nó đi
        if (_boGocPrefabs != null && _boGocPrefabs != bogoc)
        {
            _boGocPrefabs.SetActive(false);
        }

        // Bật bogoc của cây hiện tại
        bogoc.SetActive(true);
        _boGocPrefabs = bogoc;
    }

    public void StartCooldown()
    {
        if(!_isClickButton)
        {
            _isClickButton = true;
            // Ẩn bogoc khi bắt đầu cooldown
            if (bogoc != null)
            {
                bogoc.SetActive(false);
            }
            if (obCooldown != null)
            {
                obCooldown.SetActive(true);
                StartCoroutine(CooldownPlant());
            }
        }
    }

    public IEnumerator CooldownPlant()
    {
        float timeElapsed = 0;
        while (timeElapsed < cooldown)
        {
            timeElapsed += Time.deltaTime;
            if (_cooldownImage != null)
            {
                _cooldownImage.fillAmount = 1 - (timeElapsed / cooldown);
            }
            yield return null;// Chờ frame tiếp
        }

        if (obCooldown != null)
        {
            obCooldown.SetActive(false);
        }
        if (_cooldownImage != null)
        {
            _cooldownImage.fillAmount = 0;
        }
        _isClickButton = false;

        if (bogoc != null)
        {
            bogoc .SetActive(false);
        }
    }

    public bool IsOnCooldown()
    {
        return _isClickButton;
    }
}
