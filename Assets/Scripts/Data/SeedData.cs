using System.Collections.Generic;
using SaveAndLoadSystem;
using UnityEngine;

[CreateAssetMenu(fileName = "SeedData", menuName = "Scriptable Objects/SeedData")]
public class SeedData : ScriptableObject, ISaveable<SeedSaveData>
{
    private SeedSaveData data;

    public void SaveSeed(string seed)
    {
        if (data.savedSeeds.Contains(seed)) return;
        data.savedSeeds.Add(seed);
    }

    public void DeleteSeed(string seed)
    {
        if (!data.savedSeeds.Contains(seed)) return;
        data.savedSeeds.Remove(seed);
    }

    public List<string> GetSavedSeeds()
    {
        return data.savedSeeds;
    }

    public void Save(ref SeedSaveData data)
    {
        
    }

    public void Load(SeedSaveData data)
    {
        
    }
}

[System.Serializable]
public struct SeedSaveData
{
    public List<string> savedSeeds;
}
