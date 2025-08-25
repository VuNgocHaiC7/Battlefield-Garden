using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sun : MonoBehaviour
{
    public float fallSpeed;
    public int sunValue = 50;
    public float minGroundY, maxGroundY;
    public float lifeTime; // Thoi gian ton tai cua sun

    private float _targetY; // Vi tri ngau nhien dung lai
    private bool _hasGround = false; //Kiem tra da cham dat chua

    private void Start()
    {
        _targetY = Random.Range(minGroundY, maxGroundY);
        StartCoroutine(DestroyAfterTime());
    }

    // Update is called once per frame
    void Update()
    {
        if (!_hasGround)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }

        // Cham vi tri ngau nhien roi dung lai
        if (transform.position.y <= _targetY)
        {
            _hasGround = true;
            transform.position = new Vector3(transform.position.x, _targetY, 0);
        }
    }

    private void OnMouseDown()
    {
        SunManager.Instance.AddSun(sunValue); // Cong them sun
        Destroy(gameObject);
    }

    private IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(lifeTime);

        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }
}
