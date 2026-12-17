using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class ScenePerformanceMap : EditorWindow
{
    class Item
    {
        public Renderer renderer;
        public string name;
        public int tris;
        public Vector3 center;
    }

    readonly List<Item> items = new List<Item>();
    int totalTris, materialCount, maxTris = 1;
    Bounds area;
    RenderTexture mapTexture;
    Texture2D disc, ring;
    float halfWidth, halfHeight;

    static readonly Color Low = new Color(0.23f, 0.79f, 0.66f);
    static readonly Color Mid = new Color(0.95f, 0.69f, 0.30f);
    static readonly Color High = new Color(0.94f, 0.35f, 0.30f);
    static readonly Color Panel = new Color(0.16f, 0.16f, 0.18f);

    [MenuItem("Tools/Scene 성능 지도")]
    static void Open()
    {
        var window = GetWindow<ScenePerformanceMap>();
        window.titleContent = new GUIContent("Scene 성능 지도");
        window.minSize = new Vector2(860, 520);
    }

    void OnEnable()
    {
        EditorApplication.hierarchyChanged += Refresh;
        EditorSceneManager.sceneOpened += OnSceneOpened;
        Refresh();
    }

    void OnDisable()
    {
        EditorApplication.hierarchyChanged -= Refresh;
        EditorSceneManager.sceneOpened -= OnSceneOpened;
        if (mapTexture) { mapTexture.Release(); DestroyImmediate(mapTexture); }
        if (disc) DestroyImmediate(disc);
        if (ring) DestroyImmediate(ring);
    }

    void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode) => Refresh();

    void Refresh()
    {
        Collect();
        RenderMap();
        Repaint();
    }

    void Collect()
    {
        items.Clear();
        var materials = new HashSet<Material>();
        bool first = true;
        foreach (var renderer in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            Mesh mesh = null;
            if (renderer is SkinnedMeshRenderer skinned) mesh = skinned.sharedMesh;
            else if (renderer is MeshRenderer && renderer.TryGetComponent(out MeshFilter filter)) mesh = filter.sharedMesh;
            if (!mesh) continue;

            int tris = 0;
            for (int i = 0; i < mesh.subMeshCount; i++)
                if (mesh.GetTopology(i) == MeshTopology.Triangles) tris += (int)(mesh.GetIndexCount(i) / 3);
            foreach (var material in renderer.sharedMaterials) if (material) materials.Add(material);

            items.Add(new Item { renderer = renderer, name = renderer.name, tris = tris, center = renderer.bounds.center });
            if (first) { area = renderer.bounds; first = false; }
            else area.Encapsulate(renderer.bounds);
        }
        items.Sort((a, b) => b.tris.CompareTo(a.tris));
        totalTris = items.Sum(i => i.tris);
        maxTris = Mathf.Max(1, items.Count > 0 ? items[0].tris : 1);
        materialCount = materials.Count;
    }

    void RenderMap()
    {
        if (items.Count == 0) return;
        const int size = 1024;
        if (!mapTexture) mapTexture = new RenderTexture(size, size, 24) { hideFlags = HideFlags.HideAndDontSave };

        var holder = new GameObject("Map Camera") { hideFlags = HideFlags.HideAndDontSave };
        var camera = holder.AddComponent<Camera>();
        camera.orthographic = true;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.11f, 0.11f, 0.13f);
        halfHeight = Mathf.Max(area.extents.z, area.extents.x) * 1.04f;
        halfWidth = halfHeight;
        camera.orthographicSize = halfHeight;
        camera.nearClipPlane = 0.01f;
        camera.farClipPlane = area.size.y + 20f;
        holder.transform.position = new Vector3(area.center.x, area.max.y + 10f, area.center.z);
        holder.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        camera.targetTexture = mapTexture;
        camera.Render();
        camera.targetTexture = null;
        DestroyImmediate(holder);
    }

    void OnGUI()
    {
        EnsureTextures();
        EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height), new Color(0.13f, 0.13f, 0.15f));

        var header = new Rect(16, 12, position.width - 32, 64);
        DrawHeader(header);

        float top = header.yMax + 12;
        float mapSize = Mathf.Min(position.height - top - 16, position.width * 0.58f);
        var mapRect = new Rect(16, top, mapSize, mapSize);
        var listRect = new Rect(mapRect.xMax + 16, top, position.width - mapRect.xMax - 32, mapSize);
        DrawMap(mapRect);
        DrawList(listRect);
    }

    void DrawHeader(Rect rect)
    {
        var big = new GUIStyle(EditorStyles.boldLabel) { fontSize = 24, normal = { textColor = Color.white } };
        var small = new GUIStyle(EditorStyles.label) { fontSize = 12, normal = { textColor = new Color(0.65f, 0.66f, 0.70f) } };
        string[] labels = { "물체", "Tris 합계", "Material" };
        string[] values = { items.Count.ToString("N0"), totalTris.ToString("N0"), materialCount.ToString("N0") };
        float x = rect.x;
        for (int i = 0; i < labels.Length; i++)
        {
            GUI.Label(new Rect(x, rect.y, 220, 18), labels[i], small);
            GUI.Label(new Rect(x, rect.y + 18, 260, 34), values[i], big);
            x += i == 1 ? 260 : 170;
        }
    }

    void DrawMap(Rect rect)
    {
        EditorGUI.DrawRect(rect, Panel);
        if (mapTexture) GUI.DrawTexture(rect, mapTexture, ScaleMode.StretchToFill, false);
        GUI.BeginClip(rect);
        for (int i = items.Count - 1; i >= 0; i--) DrawCircle(items[i], rect.size);
        GUI.EndClip();
    }

    void DrawCircle(Item item, Vector2 size)
    {
        Vector2 p = ToMap(item.center, size);
        float t = Mathf.Sqrt((float)item.tris / maxTris);
        float radius = Mathf.Lerp(5f, 58f, t);
        var color = Heat(item.tris);
        var box = new Rect(p.x - radius, p.y - radius, radius * 2, radius * 2);
        var previous = GUI.color;
        GUI.color = new Color(color.r, color.g, color.b, 0.42f);
        GUI.DrawTexture(box, disc);
        GUI.color = new Color(color.r, color.g, color.b, 0.95f);
        GUI.DrawTexture(box, ring);
        GUI.color = previous;
    }

    void DrawList(Rect rect)
    {
        EditorGUI.DrawRect(rect, Panel);
        var title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 14, normal = { textColor = Color.white } };
        var name = new GUIStyle(EditorStyles.label) { fontSize = 12, normal = { textColor = new Color(0.86f, 0.87f, 0.90f) } };
        var value = new GUIStyle(EditorStyles.label) { fontSize = 12, alignment = TextAnchor.MiddleRight, normal = { textColor = new Color(0.65f, 0.66f, 0.70f) } };
        GUI.Label(new Rect(rect.x + 14, rect.y + 10, rect.width, 22), "Tris가 많은 물체 10개", title);

        float rowHeight = Mathf.Min(44f, (rect.height - 50) / 10f);
        for (int i = 0; i < Mathf.Min(10, items.Count); i++)
        {
            var item = items[i];
            float y = rect.y + 44 + i * rowHeight;
            GUI.Label(new Rect(rect.x + 14, y, rect.width - 120, 18), item.name, name);
            GUI.Label(new Rect(rect.xMax - 110, y, 96, 18), item.tris.ToString("N0"), value);
            float width = (rect.width - 28) * item.tris / maxTris;
            EditorGUI.DrawRect(new Rect(rect.x + 14, y + 20, rect.width - 28, 6), new Color(1, 1, 1, 0.06f));
            EditorGUI.DrawRect(new Rect(rect.x + 14, y + 20, Mathf.Max(2, width), 6), Heat(item.tris));
        }
    }

    Vector2 ToMap(Vector3 world, Vector2 size)
    {
        float u = (world.x - (area.center.x - halfWidth)) / (halfWidth * 2f);
        float v = (world.z - (area.center.z - halfHeight)) / (halfHeight * 2f);
        return new Vector2(u * size.x, (1f - v) * size.y);
    }

    Color Heat(int tris)
    {
        float t = Mathf.Log10(Mathf.Max(1, tris)) / Mathf.Log10(Mathf.Max(10, maxTris));
        return t < 0.6f ? Color.Lerp(Low, Mid, t / 0.6f) : Color.Lerp(Mid, High, (t - 0.6f) / 0.4f);
    }

    void EnsureTextures()
    {
        if (!disc) disc = Circle(false);
        if (!ring) ring = Circle(true);
    }

    static Texture2D Circle(bool outline)
    {
        const int n = 128;
        var texture = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear };
        var pixels = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = new Vector2(x - n / 2f + 0.5f, y - n / 2f + 0.5f).magnitude;
                float edge = n / 2f - 1f;
                float a = outline ? Mathf.Clamp01(1f - Mathf.Abs(d - (edge - 2.5f)) / 2.5f) : Mathf.Clamp01(edge - d);
                pixels[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255));
            }
        texture.SetPixels32(pixels);
        texture.Apply();
        return texture;
    }
}
