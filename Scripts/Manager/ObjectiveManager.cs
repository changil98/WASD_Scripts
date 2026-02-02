using System;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    private bool initialized;
    public event Action OnCollect;

    public void Initialize()
    {
        if (initialized) return;
        initialized = true;
    }

    public void Collect()
    {
        OnCollect?.Invoke();
    }
}