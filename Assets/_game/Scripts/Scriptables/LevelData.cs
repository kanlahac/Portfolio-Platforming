using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/Data/LevelData")]
public class LevelData : ScriptableObject
{
    public int Deaths { private set; get;}
    public int Collectables { private set; get;}
    public int Mugs { private set; get;}
    public bool LevelQuest { private set; get;}
    public Action OnValueChange;


    public void SetLevelQuest()
    {
        LevelQuest = true;
    }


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
        LevelQuest = false;
    }
}
