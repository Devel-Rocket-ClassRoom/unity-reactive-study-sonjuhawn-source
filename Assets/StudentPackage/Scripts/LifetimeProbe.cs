using System;
using UnityEngine;
using R3;
public class LifetimeProbe : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Observable
        .Interval(TimeSpan.FromSeconds(5))
        .Subscribe(_ => Debug.Log("MyLifetimeProbe Interval"))
        .AddTo(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
