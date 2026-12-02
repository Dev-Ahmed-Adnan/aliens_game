using System;
using UnityEngine;

// Plain C# class (not a MonoBehaviour): it is not attached to any GameObject,
// so it is not destroyed when a new scene loads.
// [Serializable] lets us save it to JSON later (JsonUtility.ToJson).
[Serializable]
public class PlayerData
{
    [SerializeField] int _coins;

    // Read-only from outside: other scripts can read Coins but only change it through AddCoin().
    public int Coins => _coins;

    public void AddCoin()
    {
        _coins++;
    }
}
