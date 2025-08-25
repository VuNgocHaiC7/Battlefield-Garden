using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieDolphin_2 : Zombies
{
    public GameObject afterJumpZombiePrefab;
    public float swingDuration = 0.8f;
    public float swingHeight = 1.5f;
    public float jumpTriggerX = 2.0f;
    private bool _hasJumped = false;
    private bool _isSwinging = false;

    protected override void Update()
    {
        if(!_isAttacking && !_isSwinging && !isFrozen)
        {
            Move();
        }
    }


    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isSwinging || _hasJumped)
        {
            return;
        }
        if (collision.CompareTag("Plant"))
        {
            _hasJumped = true;
            _isAttacking = false;
            StartCoroutine(SwingOverPlant(collision.transform.position));
        }
    }
    private IEnumerator SwingOverPlant(Vector3 plantPosition)
    {
        _isSwinging = true;
        speed = 0;
        Vector3 startPos = transform.position;
        Vector3 midPos = new Vector3(plantPosition.x, plantPosition.y + swingHeight, startPos.z);
        Vector3 endPos = new Vector3(plantPosition.x -1.2f, plantPosition.y, startPos.z);

        float elapsedTime = 0f;
        while (elapsedTime < swingDuration / 2)
        {
            float t = elapsedTime / (swingDuration / 2);
            transform.position = Vector3.Lerp(startPos, midPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = endPos;
        GameObject newZombie = Instantiate(afterJumpZombiePrefab, endPos, Quaternion.identity);
        Zombies newScript = newZombie.GetComponent<Zombies>();
        if (newScript != null)
        {
            newScript.laneIndex = this.laneIndex;
            newScript.hp = this.hp;
        }
        Destroy(gameObject);
    }
}
