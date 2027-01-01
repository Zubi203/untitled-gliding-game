using NUnit.Framework;
using UnityEngine;

[RequireComponent(typeof(MarchingCubes))]
public class BasePlatform : MonoBehaviour
{
    [SerializeField] private int width = 32;
    [SerializeField] private int height = 32;
    [SerializeField] private int depth = 32;
    [SerializeField] private float noiseScale = 5f;
    private MarchingCubes marchingCubes;

    void Start()
    {
        if (!TryGetComponent(out marchingCubes)) return;

        GeneratePlatform();
    }

    private void GeneratePlatform()
    {
        
    }
}
