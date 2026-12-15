using UnityEngine;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Burst;
using Unity.Jobs;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MarchingCubes : MonoBehaviour
{
    [SerializeField] private float heightThreshold = 0.5f;
    private List<Vector3> vertices = new List<Vector3>();
    private List<int> triangles = new List<int>();
    private MeshFilter meshFilter;
    private Mesh mesh;
    private MeshCollider meshCollider;

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();

        mesh = new Mesh();
        mesh.MarkDynamic();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        
        meshFilter.sharedMesh = mesh;
        if (meshCollider != null) meshCollider.sharedMesh = mesh;
    }


    public void GenerateMesh(NativeArray<float> heightMapFlat, int width, int height, int depth, int noiseScale = 10)
    { 
        int w = width;
        int h = height;
        int d = depth;
        int totalVoxels = w * h * d;
        int maxVertices = totalVoxels * 2;

        NativeArray<Vector3Int> cornerTable = new NativeArray<Vector3Int>(MarchingTable.Corners, Allocator.TempJob);
        NativeArray<int3> cornerTableFlat = cornerTable.Reinterpret<int3>();

        NativeArray<Vector3> edgeTable = ArrayUtility.Flatten2DArray(MarchingTable.Edges);
        NativeArray<float3> edgeTableFlat = edgeTable.Reinterpret<float3>();

        NativeArray<int> triTableFlat = ArrayUtility.Flatten2DArray(MarchingTable.Triangles);

        NativeList<Triangle> trianglesList = new NativeList<Triangle>(maxVertices, Allocator.TempJob);

        MarchingCubesJob marchingCubesJob = new MarchingCubesJob
        {
            Height = h,
            Width = w,
            Depth = d,
            scale = noiseScale,
            triTableWidth = MarchingTable.Triangles.GetLength(0),
            edgeTableWidth = MarchingTable.Edges.GetLength(0),
            threshold = heightThreshold,
            triTable = triTableFlat,
            edgeTable = edgeTableFlat,
            cornerTable = cornerTableFlat,
            heights = heightMapFlat,
            trianglesOutput = trianglesList.AsParallelWriter()

        };
        marchingCubesJob.Schedule(totalVoxels, 64).Complete();

        //Set vertices and triangles arrays
        int triCount = trianglesList.Length;
        vertices.Clear();
        triangles.Clear();
        vertices.Capacity = Mathf.Max(vertices.Capacity, triCount * 3);
        triangles.Capacity = Mathf.Max(triangles.Capacity, triCount * 3);

        for (int i = 0; i < triCount; i++)
        {
            Triangle tri = trianglesList[i];
            int baseIndex = i * 3;

            vertices.Add(tri.v0);
            vertices.Add(tri.v1);
            vertices.Add(tri.v2);

            triangles.Add(baseIndex);
            triangles.Add(baseIndex + 1);
            triangles.Add(baseIndex + 2);
        }

        //dispose native arrays
        heightMapFlat.Dispose();
        cornerTable.Dispose();
        edgeTable.Dispose();
        triTableFlat.Dispose();
        trianglesList.Dispose();

        SetMesh();
    }

    private void SetMesh()
    {
        mesh.Clear();

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        //reset meshCollider
        if (meshCollider != null)
        {
            meshCollider.sharedMesh = null;
            meshCollider.sharedMesh = mesh;
        }
    }
}

public struct Triangle
{
    public float3 v0;
    public float3 v1;
    public float3 v2;
}

[BurstCompile]
public struct MarchingCubesJob: IJobParallelFor
{
    public int scale;
    public float threshold;
    public int Width;
    public int Height;
    public int Depth;
    public int triTableWidth;
    public int edgeTableWidth;

    [ReadOnly] public NativeArray<int3> cornerTable;
    [ReadOnly] public NativeArray<float3> edgeTable;
    [ReadOnly] public NativeArray<int> triTable;
    [ReadOnly] public NativeArray<float> heights;

    [WriteOnly] public NativeList<Triangle>.ParallelWriter trianglesOutput;
    public void Execute(int index)
    {
        int3 heightMapCoords = ConvertFlatIndexto3D(index, Width, Height);

        if (heightMapCoords.x >= Width - 1 || heightMapCoords.y >= Height - 1 || heightMapCoords.z >= Depth - 1) return;

        NativeArray<float> cubeCorners = new NativeArray<float>(8, Allocator.Temp);

        for (int i = 0; i < 8; i++)
        {
            int3 corner = new int3(heightMapCoords.x, heightMapCoords.y, heightMapCoords.z) + cornerTable[i];
            cubeCorners[i] = heights[Convert3DToFlatIndex(corner.x, corner.y, corner.z, Width, Height)];
        }

        MarchCube(new float3(heightMapCoords.x, heightMapCoords.y, heightMapCoords.z) * scale, GetConfigurationIndex(cubeCorners), scale);

        cubeCorners.Dispose();
    }

    private void MarchCube(float3 position, int configIndex, int noiseScale)
    {
        if (configIndex == 0 || configIndex == 255) return;

        int edgeIndex = 0;

        for (int t = 0; t < 5; t++)
        {
            int edge0 = triTable[Convert2DToFlatIndex(configIndex, edgeIndex, triTableWidth)];
            if (edge0 == -1) return;

            int edge1 = triTable[Convert2DToFlatIndex(configIndex, edgeIndex + 1, triTableWidth)];
            int edge2 = triTable[Convert2DToFlatIndex(configIndex, edgeIndex + 2, triTableWidth)];

            Triangle tri = new Triangle
            {
                v0 = GetEdgeMidpoint(position, edge0, noiseScale),
                v1 = GetEdgeMidpoint(position, edge1, noiseScale),
                v2 = GetEdgeMidpoint(position, edge2, noiseScale)
            };

            trianglesOutput.AddNoResize(tri);
            edgeIndex += 3;
        }
    }

    private float3 GetEdgeMidpoint(float3 position, int edgeIndex, int noiseScale)
    {
        float3 edgeStart = position + (edgeTable[Convert2DToFlatIndex(edgeIndex, 0, edgeTableWidth)] * noiseScale);
        float3 edgeEnd = position + (edgeTable[Convert2DToFlatIndex(edgeIndex, 1, edgeTableWidth)] * noiseScale);
        return (edgeStart + edgeEnd) * 0.5f;
    }

    private int GetConfigurationIndex(NativeArray<float> cubeCorners)
    {
        int configIndex = 0;

        for (int i = 0; i < 8; i++)
        {
            if (cubeCorners[i] > threshold)
            {
                configIndex |= 1 << i;
            }
           
        }

        return configIndex;
    }

    private int Convert2DToFlatIndex(int x, int y, int width)
    {
        return y * width + x;
    }

    private int Convert3DToFlatIndex(int x, int y, int z, int width, int height)
    {
        return x + width * (y + height * z);
    }

    private int3 ConvertFlatIndexto3D(int idx, int width, int height)
    {
        int x = idx % width;
        int y = (idx / width) % height;
        int z = idx / (width * height);
        return new int3(x, y, z);
    }

    private int2 ConvertFlatIndexto2D(int idx, int width)
    {
        int x = idx % width;
        int y = idx / width;
        return new int2(x, y);
    }
}

public static class ArrayUtility
{
    public static float[,,] UnflattenTo3DArray(NativeArray<float> inputArray, int width, int height)
    {
        float[,,] result = new float[width, height, width];
        for (int z = 0; z < width; z++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int flatIndex = x + width * (y + height * z);
                    result[x, y, z] = inputArray[flatIndex];
                }
            }
        }
        return result;
    }

    public static NativeArray<T> Flatten3DArray<T>(T[,,] inputArray) where T: unmanaged
    {
        int width = inputArray.GetLength(0);
        int height = inputArray.GetLength(1);
        int depth = inputArray.GetLength(2);
        NativeArray<T> result = new NativeArray<T>(width * height * depth, Allocator.TempJob);
        for (int z = 0; z < width; z++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int flatIndex = x + width * (y + height * z);
                    result[flatIndex] = inputArray[x, y, z];
                }
            }
        }
        return result;
    }

    public static NativeArray<T> Flatten2DArray<T>(T[,] inputArray) where T: unmanaged
    {
        int width = inputArray.GetLength(0);
        int height = inputArray.GetLength(1);
        NativeArray<T> result = new NativeArray<T>(width * height, Allocator.TempJob);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                result[y * width + x] = inputArray[x, y];
            }
        }
        return result;
    }

    public static NativeArray<float> BakeCurveToNativeArray(AnimationCurve curve, int curveResolution)
    {
        NativeArray<float> result = new NativeArray<float>(curveResolution, Allocator.TempJob);
        for (int i = 0; i < curveResolution; i++)
        {
            result[i] = curve.Evaluate((float)i / (float)(curveResolution - 1));
        }
        return result;
    }
}
