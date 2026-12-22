using System.Collections.Generic;
using SaveAndLoadSystem;
using UnityEngine;

[CreateAssetMenu(fileName = "SeedData", menuName = "Scriptable Objects/SeedData")]
public class SeedData : ScriptableObject, ISaveable<SeedSaveData>
{
    public uint CurrentSeed;
    private SeedSaveData seedData;
    
    public void RerollSeed()
    {
        CurrentSeed = (uint)Random.Range(int.MinValue + 100, int.MaxValue - 100);
    }
    public void SaveSeed(string seed)
    {
        if (seedData.savedSeeds.Contains(seed)) return;
        seedData.savedSeeds.Add(seed);
    }

    public void DeleteSeed(string seed)
    {
        if (!seedData.savedSeeds.Contains(seed)) return;
        seedData.savedSeeds.Remove(seed);
    }

    public List<string> GetSavedSeeds()
    {
        return seedData.savedSeeds;
    }

    public void Save(ref SeedSaveData data)
    {
        data.savedSeeds = seedData.savedSeeds;
    }

    public void Load(SeedSaveData data)
    {
        seedData.savedSeeds = data.savedSeeds;
    }
}

[System.Serializable]
public struct SeedSaveData
{
    public List<string> savedSeeds;
}
