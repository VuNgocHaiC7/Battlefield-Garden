using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollController : MonoBehaviour
{
    public ScrollRect scrollRect;
    public Scrollbar scrollbar;

    private void Start()
    {
        scrollbar.onValueChanged.AddListener(OnScrollbarChanged);
    }

    private void OnScrollbarChanged(float value)
    {
        float clampedValue = Mathf.Clamp(value, 0f, 0.55f);
        scrollRect.horizontalNormalizedPosition = clampedValue;
        scrollbar.value = clampedValue;
    }
}
