using UnityEngine;
using UnityEngine.Rendering;

namespace FFTOcean
{
    public static class OceanMeshGenerator
    {
        public static Mesh CreateGrid(int resolution, float worldSize, float skirtDepth = 0f)
        {
            resolution = Mathf.Max(1, resolution);
            int vertsPerSide = resolution + 1;
            bool hasSkirt = skirtDepth > 0f;

            int gridVertexCount = vertsPerSide * vertsPerSide;
            int skirtVertexCount = hasSkirt ? resolution * 4 * 2 : 0;
            int gridIndexCount = resolution * resolution * 6;
            int skirtIndexCount = hasSkirt ? resolution * 4 * 12 : 0;

            var vertices = new Vector3[gridVertexCount + skirtVertexCount];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[gridIndexCount + skirtIndexCount];

            float half = worldSize * 0.5f;

            for (int z = 0; z <= resolution; z++)
            {
                for (int x = 0; x <= resolution; x++)
                {
                    int i = z * vertsPerSide + x;
                    float u = (float)x / resolution;
                    float v = (float)z / resolution;
                    vertices[i] = new Vector3(u * worldSize - half, 0f, v * worldSize - half);
                    uvs[i] = new Vector2(u, v);
                }
            }

            int t = 0;
            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    int i = z * vertsPerSide + x;
                    triangles[t++] = i;
                    triangles[t++] = i + vertsPerSide;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + vertsPerSide;
                    triangles[t++] = i + vertsPerSide + 1;
                }
            }

            if (hasSkirt)
            {
                int[] perimeter = BuildPerimeter(resolution, vertsPerSide);
                int skirtStart = gridVertexCount;

                for (int p = 0; p < perimeter.Length; p++)
                {
                    int edge = perimeter[p];
                    int top = skirtStart + p * 2;
                    vertices[top] = vertices[edge];
                    uvs[top] = uvs[edge];
                    vertices[top + 1] = vertices[edge] + Vector3.down * skirtDepth;
                    uvs[top + 1] = uvs[edge];
                }

                for (int p = 0; p < perimeter.Length; p++)
                {
                    int next = (p + 1) % perimeter.Length;
                    int a = skirtStart + p * 2;
                    int b = a + 1;
                    int c = skirtStart + next * 2;
                    int d = c + 1;

                    triangles[t++] = a;
                    triangles[t++] = c;
                    triangles[t++] = b;
                    triangles[t++] = b;
                    triangles[t++] = c;
                    triangles[t++] = d;

                    triangles[t++] = a;
                    triangles[t++] = b;
                    triangles[t++] = c;
                    triangles[t++] = b;
                    triangles[t++] = d;
                    triangles[t++] = c;
                }
            }

            var mesh = new Mesh
            {
                name = $"Ocean Grid {resolution}",
                indexFormat = vertices.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16
            };
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.uv2 = Fill(vertices.Length, Vector2.one);
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh CreateHorizonRing(float innerHalfSize, float outerDistance, float worldSize)
        {
            const int segments = 64;
            var vertices = new Vector3[segments * 2];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[segments * 6];

            for (int i = 0; i < segments; i++)
            {
                float angle = i / (float)segments * Mathf.PI * 2f;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float squareScale = innerHalfSize / Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.y));
                Vector2 inner = direction * squareScale;
                Vector2 outer = direction * Mathf.Max(outerDistance, squareScale * 1.5f);

                vertices[i * 2] = new Vector3(inner.x, 0f, inner.y);
                vertices[i * 2 + 1] = new Vector3(outer.x, 0f, outer.y);
                uvs[i * 2] = inner / worldSize + new Vector2(0.5f, 0.5f);
                uvs[i * 2 + 1] = outer / worldSize + new Vector2(0.5f, 0.5f);
            }

            int t = 0;
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                int a = i * 2;
                int b = a + 1;
                int c = next * 2;
                int d = c + 1;

                triangles[t++] = a;
                triangles[t++] = d;
                triangles[t++] = b;
                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = d;
            }

            var mesh = new Mesh
            {
                name = "Ocean Horizon"
            };
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.uv2 = Fill(vertices.Length, Vector2.zero);
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Vector2[] Fill(int count, Vector2 value)
        {
            var values = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                values[i] = value;
            }

            return values;
        }

        private static int[] BuildPerimeter(int resolution, int vertsPerSide)
        {
            var perimeter = new int[resolution * 4];
            int p = 0;

            for (int x = 0; x < resolution; x++)
            {
                perimeter[p++] = x;
            }

            for (int z = 0; z < resolution; z++)
            {
                perimeter[p++] = z * vertsPerSide + resolution;
            }

            for (int x = resolution; x > 0; x--)
            {
                perimeter[p++] = resolution * vertsPerSide + x;
            }

            for (int z = resolution; z > 0; z--)
            {
                perimeter[p++] = z * vertsPerSide;
            }

            return perimeter;
        }
    }
}
