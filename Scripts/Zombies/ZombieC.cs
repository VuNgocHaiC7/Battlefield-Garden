using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieC : Zombies
{
    public float swingDuration;
    public float swingHeight;

    private bool _isSwinging = false;  // Biến kiểm tra zombie có đang nhảy không
    private bool _hasJumped = false;  // Biến kiểm tra zombie đã nhảy qua cây chưa  

    protected override void Update()
    {
        if (!_isSwinging && !_isAttacking && !isFrozen)
        {
            Move();
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if(_isSwinging) return;

        if (collision.CompareTag("Plant"))
        {
            if (!_hasJumped)    // Ưu tiên nhảy nếu chưa nhảy
            {
                _hasJumped = true;// Đánh dấu đã nhảy
                _isAttacking = false;
                StartCoroutine(SwingOverPlant(collision.transform.position));
            }
            else // Nếu đã nhảy và không trong trạng thái nhảy, thì mới tấn công
            {
                base.OnTriggerEnter2D(collision);
            }
        }
    }

    private IEnumerator SwingOverPlant(Vector3 plantPositon)
    {
        _isSwinging = true;
        _isAttacking = false;
        speed = 0;

        Vector3 startPos = transform.position;
        Vector3 midPos = new Vector3(plantPositon.x, plantPositon.y + swingHeight, startPos.z);
        Vector3 endPos = new Vector3(plantPositon.x - 2.0f, plantPositon.y, startPos.z);

        float elapsedTime = 0f;
        while (elapsedTime < swingDuration / 2)
        {
            float t = elapsedTime / (swingDuration / 2);
            transform.position = Vector3.Lerp(startPos, midPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        elapsedTime = 0f;
        while (elapsedTime < swingDuration / 2)
        {
            float t = elapsedTime / (swingDuration / 2);
            transform.position = Vector3.Lerp(midPos, endPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos;
        _isSwinging = false;
        speed = originalSpeed;
    }
}
