using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ZombieD : Zombies
{
    public int limitHpZombie;   // Giới hạn hp để zombie tăng tốc
    public float addSpeedZombie;    //Tốc độ thay đổi
    public float attackRateChange;  // Tốc độ ăn thay đổi

    private SpriteRenderer _colorChange;
    private Color _currentColor = Color.white;   // Lưu màu hiện tại của Zombie
    [SerializeField]private bool _standStill = false;    // Biến bool để zombie đứng 1 giây trước khi tăng tốc
    [SerializeField]private bool _hasIncreasedSpeed = false; // Ngăn chặn việc cộng tốc độ và attackrate nhiều lần

    private void Start()
    {
        _colorChange = GetComponent<SpriteRenderer>();
    }

    protected override void Update()
    {
        base.Update();
        if (!_standStill && hp <= limitHpZombie && !_hasIncreasedSpeed)
        {
            StartCoroutine(DelayReadyChangeSpeed());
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

    private IEnumerator DelayReadyChangeSpeed()
    {
        _standStill = false;
        speed = 0;
        yield return new WaitForSeconds(1);
        
        _standStill = true;
        if (!_hasIncreasedSpeed)
        {
            speed = originalSpeed += addSpeedZombie;
            attackRate += attackRateChange;
            _hasIncreasedSpeed=true;

            _currentColor = Color.yellow;
            _colorChange.color = _currentColor;
        }
        _standStill=false;
    }

    public override void TakeDame(int dame)
    {
        if (_colorChange == null)
        {
            _colorChange = GetComponent<SpriteRenderer>();
        }

        hp -= damage;
        StartCoroutine(FlashRed());
        if (hp <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashRed()
    {
        _colorChange.color = Color.red;
        yield return new WaitForSeconds(0.2f);

        _colorChange.color = _hasIncreasedSpeed ? Color.yellow : Color.white;
    }
}
