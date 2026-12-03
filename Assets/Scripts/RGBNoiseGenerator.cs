using UnityEngine;
using UnityEditor;
using System.IO;

public class RGBNoiseGenerator : EditorWindow
{
    [MenuItem("Tools/Generate RGB Noise")]
    public static void GenerateTexture()
    {
        int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGB24, true);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size;
                float v = (float)y / size;

                float r = SeamlessNoise(u, v, 4f, 0f);   // Macro variation
                float g = SeamlessNoise(u, v, 12f, 33f); // Medium variation
                float b = SeamlessNoise(u, v, 32f, 77f); // Fine grain

                tex.SetPixel(x, y, new Color(r, g, b));
            }
        }

        tex.Apply();
        byte[] bytes = tex.EncodeToPNG();
        string path = "Assets/RGB_Noise.png";
        File.WriteAllBytes(path, bytes);
        AssetDatabase.Refresh();

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.sRGBTexture = false; // Important: Treat as linear data!
        importer.SaveAndReimport();

        Debug.Log("Saved RGB Noise to " + path);
    }

    private static float SeamlessNoise(float u, float v, float scale, float offset)
    {
        float x = u * scale;
        float y = v * scale;

        float n00 = Mathf.PerlinNoise(x + offset, y + offset);
        float n10 = Mathf.PerlinNoise(x - scale + offset, y + offset);
        float n01 = Mathf.PerlinNoise(x + offset, y - scale + offset);
        float n11 = Mathf.PerlinNoise(x - scale + offset, y - scale + offset);

        float nx0 = Mathf.Lerp(n00, n10, u);
        float nx1 = Mathf.Lerp(n01, n11, u);
        return Mathf.Lerp(nx0, nx1, v);
    }
}
