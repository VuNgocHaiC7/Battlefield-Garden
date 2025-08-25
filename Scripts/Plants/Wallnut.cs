using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wallnut : Plant
{
    private WaveManager _waveManager;

    protected override void Start()
    {
        base.Start();
        _waveManager = FindAnyObjectByType<WaveManager>();
    }

    private void Update()
    {
        if (_waveManager.isGameover) return;
    }
}
