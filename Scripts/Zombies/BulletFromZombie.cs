using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletFromZombie : MonoBehaviour
{
    public float speed;
    public int damge;
    public float height;    // Độ cao viên đạn sẽ đạt được

    private Plant _target;
    private Vector3 _startPosition;
    private float _travelTime = 1f;   // Thời gian đạn bay đến mục tiêu
    private int _laneIndex;       // Lưu hàng của Zombie bắn đạn

    public void SetTarget(Plant targetPlant, int zombieLane)
    {
        _target = targetPlant;
        _laneIndex = zombieLane;
        _startPosition = transform.position;
        StartCoroutine(MoveInArc());

    }

    private IEnumerator MoveInArc()
    {
        if (_target == null || _target.laneIndex != _laneIndex)
        {
            Destroy(gameObject);
            yield break;
        }

        Vector3 targetPosition = _target.transform.position;
        float elapsedTime = 0;

        while (elapsedTime < _travelTime)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / _travelTime;

            Vector3 currentPos = Vector3.Lerp(_startPosition, targetPosition, t);
            currentPos.y += height * Mathf.Sin(t * Mathf.PI);

            transform.position = currentPos;

            yield return null;
        }

        HitTarget();
    }

    private void HitTarget()
    {
        if (_target != null)
        {
            _target.TankDamagePlant(damge);
        }
        Destroy(gameObject);
    }
}
