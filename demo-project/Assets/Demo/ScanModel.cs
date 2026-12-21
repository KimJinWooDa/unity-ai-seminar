using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways, RequireComponent(typeof(MeshFilter))]
public class ScanModel : MonoBehaviour
{
    [Range(1, 7)] public int detail = 5;
    [Range(0f, 0.5f)] public float roughness = 0.18f;
    public Vector3 stretch = Vector3.one;
    public int seed = 1;

    Mesh mesh;

    void OnEnable()
    {
        Build();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.update += ApplyPendingChanges;
#endif
    }

#if UNITY_EDITOR
    volatile bool rebuildRequested;

    // 로딩 스레드에서 OnValidate가 호출될 수 있으므로 메시 생성은 다음 Editor 업데이트로 미룬다.
    void OnValidate()
    {
        detail = System.Math.Clamp(detail, 1, 7);
        roughness = System.Math.Clamp(roughness, 0f, 0.5f);
        rebuildRequested = true;
    }

    void ApplyPendingChanges()
    {
        if (rebuildRequested) Build();
    }

    void OnDisable()
    {
        UnityEditor.EditorApplication.update -= ApplyPendingChanges;
    }
#endif

    void OnDestroy()
    {
        if (mesh) DestroyImmediate(mesh);
    }

    public void Build()
    {
#if UNITY_EDITOR
        rebuildRequested = false;
#endif
        if (!mesh)
        {
            mesh = new Mesh { name = name + " (scan)", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt32 };
        }
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        Icosphere(detail, vertices, triangles);
        var random = new System.Random(seed);
        var phase = new Vector3((float)random.NextDouble() * 10f, (float)random.NextDouble() * 10f, (float)random.NextDouble() * 10f);
        for (int i = 0; i < vertices.Count; i++)
        {
            var v = vertices[i];
            float n = Mathf.Sin(v.x * 3.1f + phase.x) * Mathf.Sin(v.y * 2.7f + phase.y) * Mathf.Sin(v.z * 3.3f + phase.z)
                    + 0.5f * Mathf.Sin(v.x * 7.3f + phase.y) * Mathf.Sin(v.y * 6.1f + phase.z) * Mathf.Sin(v.z * 6.7f + phase.x);
            v *= 1f + roughness * n;
            vertices[i] = Vector3.Scale(v, stretch) * 0.5f;
        }
        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    static void Icosphere(int level, List<Vector3> vertices, List<int> triangles)
    {
        float t = (1f + Mathf.Sqrt(5f)) / 2f;
        foreach (var p in new[] {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1) })
            vertices.Add(p.normalized);
        triangles.AddRange(new[] {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 });
        var cache = new Dictionary<long, int>();
        for (int l = 0; l < level; l++)
        {
            var next = new List<int>(triangles.Count * 4);
            for (int i = 0; i < triangles.Count; i += 3)
            {
                int a = triangles[i], b = triangles[i + 1], c = triangles[i + 2];
                int ab = Middle(a, b, vertices, cache), bc = Middle(b, c, vertices, cache), ca = Middle(c, a, vertices, cache);
                next.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
            }
            triangles.Clear();
            triangles.AddRange(next);
        }
    }

    static int Middle(int a, int b, List<Vector3> vertices, Dictionary<long, int> cache)
    {
        long key = a < b ? ((long)a << 32) + b : ((long)b << 32) + a;
        if (cache.TryGetValue(key, out int index)) return index;
        vertices.Add(((vertices[a] + vertices[b]) * 0.5f).normalized);
        cache[key] = vertices.Count - 1;
        return vertices.Count - 1;
    }
}
