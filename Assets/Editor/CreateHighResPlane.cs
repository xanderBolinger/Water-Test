using UnityEngine;
using UnityEditor;

public class CreateHighResPlane
{
    [MenuItem("Tools/Generate 10m 512x512 Plane")]
    static void GeneratePlane()
    {
        int segments = 512;
        float size = 10f;
        int vertsPerSide = segments + 1;

        Mesh mesh = new Mesh();
        mesh.name = "Plane_10m_512x512";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        Vector3[] vertices = new Vector3[vertsPerSide * vertsPerSide];
        Vector2[] uv = new Vector2[vertices.Length];
        Vector3[] normals = new Vector3[vertices.Length];
        int[] triangles = new int[segments * segments * 6];

        float halfSize = size * 0.5f;
        float step = size / segments;

        for (int z = 0; z < vertsPerSide; z++)
        {
            for (int x = 0; x < vertsPerSide; x++)
            {
                int i = z * vertsPerSide + x;
                vertices[i] = new Vector3(x * step - halfSize, 0f, z * step - halfSize);
                uv[i] = new Vector2((float)x / segments, (float)z / segments);
                normals[i] = Vector3.up;
            }
        }

        int t = 0;
        for (int z = 0; z < segments; z++)
        {
            for (int x = 0; x < segments; x++)
            {
                int row1 = z * vertsPerSide;
                int row2 = (z + 1) * vertsPerSide;

                triangles[t++] = row1 + x;
                triangles[t++] = row2 + x;
                triangles[t++] = row2 + x + 1;

                triangles[t++] = row1 + x;
                triangles[t++] = row2 + x + 1;
                triangles[t++] = row1 + x + 1;
            }
        }

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.normals = normals;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        AssetDatabase.CreateAsset(mesh, "Assets/Plane_10m_512x512.asset");
        AssetDatabase.SaveAssets();
        Debug.Log("Saved Assets/Plane_10m_512x512.asset");
    }
}
