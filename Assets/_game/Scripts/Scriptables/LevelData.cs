using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/Data/LevelData")]
public class LevelData : ScriptableObject
{
    public int Deaths;
    public int Collectables;
    public int Mugs;
    public Action OnValueChange;


    public void AddCollectable()
    {
        Collectables++;
        
        OnValueChange?.Invoke();
    }


    public void AddMug()
    {
        Mugs++;
        
        OnValueChange?.Invoke();
    }


    public void AddDead()
    {
        Deaths++;
        
        OnValueChange?.Invoke();
    }


    public void ResetAll()
    {
        Deaths = 0;
        Collectables = 0;
        Mugs = 0;
    }
}
