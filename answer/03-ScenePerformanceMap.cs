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
    int quest;
    string hoverName;
    Rect mapArea;

    static readonly string[] Quests = { "Quest 2", "Quest 3" };
    static readonly int[,] Budget = { { 750000, 1000000 }, { 1300000, 1800000 } };

    static readonly Color Low = new Color(0.23f, 0.79f, 0.66f);
    static readonly Color Mid = new Color(0.95f, 0.69f, 0.30f);
    static readonly Color High = new Color(0.94f, 0.35f, 0.30f);
    static readonly Color Panel = new Color(0.16f, 0.16f, 0.18f);

    [MenuItem("Tools/Scene 성능 지도")]
    static void Open()
    {
        var window = GetWindow<ScenePerformanceMap>();
        window.titleContent = new GUIContent("Scene 성능 지도");
        window.minSize = new Vector2(860, 560);
        window.wantsMouseMove = true;
    }

    void OnEnable()
    {
        EditorApplication.hierarchyChanged += Refresh;
        EditorSceneManager.sceneOpened += OnSceneOpened;
        Selection.selectionChanged += Repaint;
        wantsMouseMove = true;
        Refresh();
    }

    void OnDisable()
    {
        EditorApplication.hierarchyChanged -= Refresh;
        EditorSceneManager.sceneOpened -= OnSceneOpened;
        Selection.selectionChanged -= Repaint;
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
        float mapSize = Mathf.Min(position.height - top - 92, position.width * 0.58f);
        var mapRect = new Rect(16, top, mapSize, mapSize);
        var listRect = new Rect(mapRect.xMax + 16, top, position.width - mapRect.xMax - 32, mapSize);
        mapArea = mapRect;
        HandleMouse(mapRect, listRect);
        DrawMap(mapRect);
        DrawList(listRect);
        DrawBudget(new Rect(16, mapRect.yMax + 12, position.width - 32, 68));
    }

    void HandleMouse(Rect mapRect, Rect listRect)
    {
        var e = Event.current;
        if (e.type == EventType.MouseMove)
        {
            var hit = mapRect.Contains(e.mousePosition) ? Pick(e.mousePosition - mapRect.position, mapRect.size) : null;
            string next = hit?.name;
            if (next != hoverName) { hoverName = next; Repaint(); }
        }
        if (e.type != EventType.MouseDown || e.button != 0) return;
        Item picked = null;
        if (mapRect.Contains(e.mousePosition)) picked = Pick(e.mousePosition - mapRect.position, mapRect.size);
        else if (listRect.Contains(e.mousePosition))
        {
            int row = Mathf.FloorToInt((e.mousePosition.y - listRect.y - 44) / RowHeight(listRect));
            if (row >= 0 && row < Mathf.Min(10, items.Count)) picked = items[row];
        }
        if (picked == null || !picked.renderer) return;
        Selection.activeGameObject = picked.renderer.gameObject;
        SceneView.lastActiveSceneView?.Frame(picked.renderer.bounds, false);
        e.Use();
    }

    Item Pick(Vector2 local, Vector2 size)
    {
        Item best = null;
        float bestRadius = float.MaxValue;
        foreach (var item in items)
        {
            float radius = Radius(item);
            if ((ToMap(item.center, size) - local).magnitude <= radius && radius < bestRadius) { best = item; bestRadius = radius; }
        }
        return best;
    }

    float Radius(Item item) => Mathf.Lerp(5f, 58f, Mathf.Sqrt((float)item.tris / maxTris));

    static float RowHeight(Rect listRect) => Mathf.Min(44f, (listRect.height - 50) / 10f);

    bool IsSelected(Item item) => item.renderer && Selection.activeGameObject == item.renderer.gameObject;

    void DrawBudget(Rect rect)
    {
        EditorGUI.DrawRect(rect, Panel);
        var label = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13, normal = { textColor = Color.white } };
        var small = new GUIStyle(EditorStyles.label) { fontSize = 12, normal = { textColor = new Color(0.65f, 0.66f, 0.70f) } };
        GUI.Label(new Rect(rect.x + 14, rect.y + 10, 160, 20), "Meta 권장 Tris", label);
        quest = EditorGUI.Popup(new Rect(rect.x + 14, rect.y + 36, 120, 20), quest, Quests);

        int low = Budget[quest, 0], high = Budget[quest, 1];
        var bar = new Rect(rect.x + 170, rect.y + 34, rect.width - 400, 12);
        float scaleMax = Mathf.Max(high * 1.3f, totalTris * 1.1f);
        float X(float v) => bar.x + bar.width * Mathf.Clamp01(v / scaleMax);
        EditorGUI.DrawRect(bar, new Color(1, 1, 1, 0.06f));
        EditorGUI.DrawRect(new Rect(X(low), bar.y, X(high) - X(low), bar.height), new Color(Low.r, Low.g, Low.b, 0.35f));
        GUI.Label(new Rect(X(low) - 40, bar.y - 22, 80, 18), (low / 10000) + "만", new GUIStyle(small) { alignment = TextAnchor.MiddleCenter });
        GUI.Label(new Rect(X(high) - 40, bar.y - 22, 80, 18), (high / 10000) + "만", new GUIStyle(small) { alignment = TextAnchor.MiddleCenter });

        bool over = totalTris > high;
        var state = over ? High : totalTris >= low ? Mid : Low;
        EditorGUI.DrawRect(new Rect(X(totalTris) - 1.5f, bar.y - 6, 3, bar.height + 12), state);
        GUI.Label(new Rect(X(totalTris) - 60, bar.yMax + 4, 120, 18), "지금 " + totalTris.ToString("N0"), new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, normal = { textColor = state } });

        string verdict = over ? "권장 범위를 넘었습니다" : totalTris >= low ? "권장 범위 안입니다" : "여유가 있습니다";
        string hex = ColorUtility.ToHtmlStringRGB(state);
        GUI.Label(new Rect(bar.xMax + 24, rect.y + 26, 220, 26), "<color=#" + hex + ">" + verdict + "</color>", new GUIStyle(EditorStyles.label) { fontSize = 15, richText = true });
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
        foreach (var item in items)
            if (IsSelected(item) || item.name == hoverName) DrawTag(item, rect.size);
        GUI.EndClip();
    }

    void DrawTag(Item item, Vector2 size)
    {
        Vector2 p = ToMap(item.center, size);
        float radius = Radius(item);
        var white = new Color(1, 1, 1, 0.95f);
        var previous = GUI.color;
        GUI.color = white;
        for (int k = 3; k <= 7; k += 2)
            GUI.DrawTexture(new Rect(p.x - radius - k, p.y - radius - k, radius * 2 + k * 2, radius * 2 + k * 2), ring);
        GUI.color = previous;

        var title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13, normal = { textColor = Color.white } };
        var sub = new GUIStyle(EditorStyles.label) { fontSize = 12, normal = { textColor = new Color(0.80f, 0.81f, 0.84f) } };
        string line = item.tris.ToString("N0") + " Tris, 전체의 " + (100f * item.tris / Mathf.Max(1, totalTris)).ToString("0") + "%";
        float w = Mathf.Max(title.CalcSize(new GUIContent(item.name)).x, sub.CalcSize(new GUIContent(line)).x) + 20;
        var box = new Rect(p.x + radius + 8, p.y - 24, w, 46);
        if (box.xMax > size.x - 6) box.x = p.x - radius - 8 - w;
        box.y = Mathf.Clamp(box.y, 6, size.y - 52);
        EditorGUI.DrawRect(box, new Color(0.08f, 0.08f, 0.10f, 0.92f));
        EditorGUI.DrawRect(new Rect(box.x, box.y, 3, box.height), Heat(item.tris));
        GUI.Label(new Rect(box.x + 10, box.y + 4, w, 20), item.name, title);
        GUI.Label(new Rect(box.x + 10, box.y + 23, w, 18), line, sub);
    }

    void DrawCircle(Item item, Vector2 size)
    {
        Vector2 p = ToMap(item.center, size);
        float radius = Radius(item);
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

        float rowHeight = RowHeight(rect);
        for (int i = 0; i < Mathf.Min(10, items.Count); i++)
        {
            var item = items[i];
            float y = rect.y + 44 + i * rowHeight;
            if (IsSelected(item)) EditorGUI.DrawRect(new Rect(rect.x + 6, y - 4, rect.width - 12, rowHeight - 2), new Color(1, 1, 1, 0.07f));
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
