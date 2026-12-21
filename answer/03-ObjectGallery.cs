using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEngine;

public class ObjectGallery : EditorWindow
{
    class Item
    {
        public Renderer renderer;
        public Mesh mesh;
        public string name;
        public string path;
        public int tris;
        public bool copy;
    }

    readonly List<Item> items = new List<Item>();
    readonly Dictionary<string, Texture2D> thumbnails = new Dictionary<string, Texture2D>();
    PreviewRenderUtility preview;
    Vector2 scroll;
    int totalTris;
    int signature;
    double nextCheck;
    int quest;
    string search = "";

    const float CardWidth = 168f;
    const float CardHeight = 222f;
    const float Gap = 12f;

    static readonly Color Background = new Color(0.13f, 0.13f, 0.15f);
    static readonly Color Panel = new Color(0.17f, 0.17f, 0.19f);
    static readonly Color Muted = new Color(0.65f, 0.66f, 0.70f);
    static readonly Color Good = new Color(0.23f, 0.79f, 0.66f);
    static readonly Color Warn = new Color(0.95f, 0.69f, 0.30f);
    static readonly Color Heavy = new Color(0.94f, 0.35f, 0.30f);

    static readonly string[] Quests = { "Quest 2", "Quest 3" };
    static readonly int[,] Budget = { { 750000, 1000000 }, { 1300000, 1800000 } };

    [MenuItem("Tools/물체 갤러리")]
    static void Open()
    {
        var window = GetWindow<ObjectGallery>();
        window.titleContent = new GUIContent("물체 갤러리");
        window.minSize = new Vector2(760, 520);
        window.Refresh();
    }

    void OnEnable()
    {
        EditorApplication.update += CheckForChanges;
        Selection.selectionChanged += Repaint;
        Refresh();
    }

    void OnDisable()
    {
        EditorApplication.update -= CheckForChanges;
        Selection.selectionChanged -= Repaint;
        ClearThumbnails();
        preview?.Cleanup();
        preview = null;
    }

    void ClearThumbnails()
    {
        foreach (var texture in thumbnails.Values) if (texture) DestroyImmediate(texture);
        thumbnails.Clear();
    }

    // Editor Window에 포커스가 없어도 CLI로 바뀐 상태와 Mesh 확인
    void CheckForChanges()
    {
        double now = EditorApplication.timeSinceStartup;
        if (now < nextCheck) return;
        nextCheck = now + 0.2;
        if (Signature() != signature) Refresh();
    }

    static IEnumerable<Renderer> ActiveRenderers()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded) yield break;
        foreach (var root in scene.GetRootGameObjects())
        {
            if (!root.activeInHierarchy) continue;
            foreach (var renderer in root.GetComponentsInChildren<Renderer>())
                if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
                    yield return renderer;
        }
    }

    static string PathOf(Transform node)
    {
        string path = "";
        for (; node; node = node.parent) path = "/" + node.name + path;
        return path;
    }

    void Refresh()
    {
        items.Clear();
        ClearThumbnails();
        foreach (var renderer in ActiveRenderers())
        {
            var mesh = MeshOf(renderer);
            if (!mesh) continue;
            items.Add(new Item
            {
                renderer = renderer,
                mesh = mesh,
                name = renderer.name,
                path = PathOf(renderer.transform),
                tris = CountTris(mesh)
            });
        }
        items.Sort((a, b) => b.tris != a.tris ? b.tris.CompareTo(a.tris) : string.CompareOrdinal(a.name, b.name));
        totalTris = items.Sum(i => i.tris);
        foreach (var item in items) item.copy = IsCopy(item);
        signature = Signature();
        Repaint();
    }

    bool IsCopy(Item item)
    {
        int open = item.name.LastIndexOf(" (", System.StringComparison.Ordinal);
        if (open <= 0 || !item.name.EndsWith(")")) return false;
        string number = item.name.Substring(open + 2, item.name.Length - open - 3);
        if (number.Length == 0 || number.Any(c => c < '0' || c > '9')) return false;
        string original = item.name.Substring(0, open);
        return items.Any(other => other != item && other.name == original && other.tris == item.tris);
    }

    static Mesh MeshOf(Renderer renderer)
    {
        if (renderer is SkinnedMeshRenderer skinned) return skinned.sharedMesh;
        if (renderer is MeshRenderer && renderer.TryGetComponent(out MeshFilter filter)) return filter.sharedMesh;
        return null;
    }

    static int CountTris(Mesh mesh)
    {
        int tris = 0;
        for (int i = 0; i < mesh.subMeshCount; i++)
            if (mesh.GetTopology(i) == MeshTopology.Triangles) tris += (int)(mesh.GetIndexCount(i) / 3);
        return tris;
    }

    static int Signature()
    {
        var hash = new System.HashCode();
        hash.Add(SceneManager.GetActiveScene().handle);
        foreach (var renderer in ActiveRenderers())
        {
            var mesh = MeshOf(renderer);
            if (!mesh) continue;
            hash.Add(renderer.GetInstanceID());
            hash.Add(PathOf(renderer.transform));
            hash.Add(mesh.GetInstanceID());
            hash.Add(CountTris(mesh));
            hash.Add(mesh.bounds);
            hash.Add(renderer.transform.rotation);
            hash.Add(renderer.transform.lossyScale);
        }
        return hash.ToHashCode();
    }

    // 이름이 길어도 끝의 번호는 보이도록 중간만 생략
    static string FitName(string text, GUIStyle style, float width)
    {
        if (style.CalcSize(new GUIContent(text)).x <= width) return text;
        int suffix = text.LastIndexOf(" (", System.StringComparison.Ordinal);
        string tail = suffix > 0 && text.EndsWith(")") ? text.Substring(suffix) : "";
        if (tail.Length == 0 || style.CalcSize(new GUIContent("…" + tail)).x > width - 36)
            tail = text.Substring(System.Math.Max(0, text.Length - 5));
        int n = text.Length - tail.Length;
        while (n > 0 && style.CalcSize(new GUIContent(text.Substring(0, n) + "…" + tail)).x > width)
            n--;
        return text.Substring(0, n) + "…" + tail;
    }

    void OnGUI()
    {
        EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height), Background);
        Rect rect = new Rect(16, 12, position.width - 32, 64);
        DrawHeader(rect);
        int gridTop = 192;
        DrawBudget(new Rect(16, 84, position.width - 32, 64));
        DrawSelection(new Rect(376, 12, position.width - 392, 64));
        DrawSearch(new Rect(16, gridTop - 32, position.width - 32, 20));
        DrawGrid(new Rect(0, gridTop, position.width, position.height - gridTop));
    }

    void DrawSelection(Rect rect)
    {
        var selected = items.Find(i => i.renderer && Selection.activeGameObject == i.renderer.gameObject);
        if (selected == null) return;
        var label = new GUIStyle(EditorStyles.label) { fontSize = 12, normal = { textColor = Muted } };
        var name = new GUIStyle(EditorStyles.boldLabel) { fontSize = 15, normal = { textColor = Color.white } };
        GUI.Label(new Rect(rect.x, rect.y, rect.width, 18), "선택한 물체", label);
        GUI.Label(new Rect(rect.x, rect.y + 18, rect.width, 34),
            new GUIContent(FitName(selected.path, name, rect.width), selected.path), name);
    }

    void DrawSearch(Rect rect)
    {
        GUI.SetNextControlName("GallerySearch");
        var field = new Rect(rect.x, rect.y, 260, 20);
        string value = EditorGUI.TextField(field, search, EditorStyles.toolbarSearchField);
        if (value != search) scroll = Vector2.zero;
        search = value;
        if (search.Length == 0 && GUI.GetNameOfFocusedControl() != "GallerySearch")
            GUI.Label(new Rect(rect.x + 16, rect.y - 2, 168, 20), "이름으로 검색", EditorStyles.miniLabel);
    }

    void DrawHeader(Rect rect)
    {
        var big = new GUIStyle(EditorStyles.boldLabel) { fontSize = 24, normal = { textColor = Color.white } };
        var small = new GUIStyle(EditorStyles.label) { fontSize = 12, normal = { textColor = Muted } };
        GUI.Label(new Rect(rect.x, rect.y, 200, 18), "전체 물체", small);
        GUI.Label(new Rect(rect.x, rect.y + 18, 200, 34), items.Count.ToString("N0"), big);
        GUI.Label(new Rect(rect.x + 170, rect.y, 240, 18), "Scene 전체 Tris", small);
        GUI.Label(new Rect(rect.x + 170, rect.y + 18, 260, 34), totalTris.ToString("N0"), big);
    }

    void DrawBudget(Rect rect)
    {
        EditorGUI.DrawRect(rect, Panel);
        var label = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13, normal = { textColor = Color.white } };
        GUI.Label(new Rect(rect.x + 14, rect.y + 7, 170, 20), "프레임당 참고 범위", label);
        quest = EditorGUI.Popup(new Rect(rect.x + 14, rect.y + 34, 120, 20), quest, Quests);
        DrawBar(new Rect(rect.x + 172, rect.y + 27, rect.width - 213, 10));
    }

    void DrawBar(Rect bar)
    {
        var range = new GUIStyle(EditorStyles.label) { fontSize = 12, alignment = TextAnchor.MiddleCenter, normal = { textColor = Muted } };
        int low = Budget[quest, 0], high = Budget[quest, 1];
        float max = Mathf.Max(high * 1.3f, totalTris * 1.1f);
        float X(float v) => bar.x + bar.width * Mathf.Clamp01(v / max);
        EditorGUI.DrawRect(bar, new Color(1, 1, 1, 0.08f));
        EditorGUI.DrawRect(new Rect(X(low), bar.y, X(high) - X(low), bar.height), new Color(Good.r, Good.g, Good.b, 0.55f));
        string caption = $"{low / 10000}만~{high / 10000}만 Tris";
        float center = Mathf.Clamp((X(low) + X(high)) / 2, bar.x + 65, bar.xMax - 65);
        GUI.Label(new Rect(center - 65, bar.y - 22, 130, 18), caption, range);
        EditorGUI.DrawRect(new Rect(X(totalTris) - 1.5f, bar.y - 4, 3, bar.height + 8), Color.white);
        range.normal.textColor = Color.white;
        float mark = Mathf.Clamp(X(totalTris), bar.x + 40, bar.xMax - 40);
        GUI.Label(new Rect(mark - 40, bar.yMax + 5, 80, 18), "Scene 합계", range);
    }

    void DrawGrid(Rect area)
    {
        var shown = string.IsNullOrEmpty(search) ? items : items.Where(i => i.name.IndexOf(search, System.StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        if (!string.IsNullOrEmpty(search))
        {
            var status = new GUIStyle(EditorStyles.label) { fontSize = 12, normal = { textColor = Muted } };
            GUI.Label(new Rect(290, area.y - 34, 280, 20), $"검색 결과 {shown.Count:N0}개 / 전체 {items.Count:N0}개", status);
        }
        if (shown.Count == 0)
        {
            var empty = new GUIStyle(EditorStyles.boldLabel) { fontSize = 16, alignment = TextAnchor.MiddleCenter, normal = { textColor = Muted } };
            GUI.Label(area, string.IsNullOrEmpty(search) ? "표시할 물체가 없습니다" : "검색 결과가 없습니다", empty);
            return;
        }
        int columns = Mathf.Max(1, Mathf.FloorToInt((area.width - 32 + Gap) / (CardWidth + Gap)));
        int rows = Mathf.CeilToInt(shown.Count / (float)columns);
        var content = new Rect(0, 0, area.width - 16, rows * (CardHeight + Gap) + 16);

        scroll = GUI.BeginScrollView(area, scroll, content);
        for (int i = 0; i < shown.Count; i++)
        {
            var card = new Rect(16 + (i % columns) * (CardWidth + Gap), (i / columns) * (CardHeight + Gap), CardWidth, CardHeight);
            if (card.yMax < scroll.y || card.y > scroll.y + area.height) continue;
            DrawCard(shown[i], card);
        }
        GUI.EndScrollView();
    }

    void DrawCard(Item item, Rect card)
    {
        if (!item.renderer || !item.mesh) return;
        var e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 0 && card.Contains(e.mousePosition) && item.renderer)
        {
            Selection.activeGameObject = item.renderer.gameObject;
            SceneView.lastActiveSceneView?.Frame(item.renderer.bounds, false);
            e.Use();
        }

        bool selected = item.renderer && Selection.activeGameObject == item.renderer.gameObject;
        EditorGUI.DrawRect(card, Panel);
        var image = new Rect(card.x, card.y, CardWidth, CardWidth);
        var texture = Thumbnail(item);
        if (texture) GUI.DrawTexture(image, texture, ScaleMode.ScaleToFit);
        GUI.Label(card, new GUIContent("", item.path), GUIStyle.none);
        bool heavy = totalTris > Budget[quest, 1] && items.IndexOf(item) < 3;
        if (selected) Outline(card, Color.white, 3f);
        else if (heavy) Outline(card, Heavy, 2f);
        if (item.copy)
        {
            var badge = new Rect(card.x + 8, card.y + 8, 52, 20);
            EditorGUI.DrawRect(badge, Warn);
            GUI.Label(badge, "복사본", new GUIStyle(EditorStyles.boldLabel) { fontSize = 11, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.25f, 0.15f, 0.02f) } });
        }

        var name = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13, clipping = TextClipping.Clip, normal = { textColor = Color.white } };
        var small = new GUIStyle(EditorStyles.label) { fontSize = 12, clipping = TextClipping.Clip, normal = { textColor = Muted } };
        GUI.Label(new Rect(card.x + 10, image.yMax + 6, CardWidth - 20, 20), new GUIContent(FitName(item.name, name, CardWidth - 20), item.path), name);
        var tris = heavy ? new GUIStyle(small) { normal = { textColor = Heavy } } : small;
        GUI.Label(new Rect(card.x + 10, image.yMax + 27, CardWidth - 20, 18), item.tris.ToString("N0") + " Tris", tris);
    }

    static void Outline(Rect rect, Color color, float width)
    {
        EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, width), color);
        EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - width, rect.width, width), color);
        EditorGUI.DrawRect(new Rect(rect.x, rect.y, width, rect.height), color);
        EditorGUI.DrawRect(new Rect(rect.xMax - width, rect.y, width, rect.height), color);
    }

    Texture2D Thumbnail(Item item)
    {
        var materials = item.renderer ? item.renderer.sharedMaterials : new Material[0];
        string key = item.mesh.GetInstanceID() + "/" + item.tris + "/" + item.renderer.transform.lossyScale + "/" + item.renderer.transform.rotation + "/" + string.Join(",", materials.Select(m => m ? m.GetInstanceID() : 0));
        if (thumbnails.TryGetValue(key, out var cached) && cached) return cached;

        if (preview == null) preview = new PreviewRenderUtility();
        var camera = preview.camera;
        camera.fieldOfView = 30f;
        camera.nearClipPlane = 0.01f;
        camera.farClipPlane = 500f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.21f, 0.21f, 0.24f);

        var shape = Matrix4x4.TRS(Vector3.zero, item.renderer.transform.rotation, item.renderer.transform.lossyScale);
        var local = item.mesh.bounds;
        var bounds = new Bounds(shape.MultiplyPoint3x4(local.center), Vector3.zero);
        for (int c = 0; c < 8; c++)
        {
            var corner = local.center + Vector3.Scale(local.extents, new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1));
            bounds.Encapsulate(shape.MultiplyPoint3x4(corner));
        }
        var matrix = Matrix4x4.Translate(-bounds.center) * shape;
        float radius = Mathf.Max(0.001f, bounds.extents.magnitude);
        float distance = radius / Mathf.Sin(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);

        preview.BeginStaticPreview(new Rect(0, 0, 256, 256));
        preview.lights[0].intensity = 1.2f;
        preview.lights[0].transform.rotation = Quaternion.Euler(40f, -40f, 0f);
        preview.lights[1].intensity = 0.6f;
        preview.ambientColor = new Color(0.32f, 0.33f, 0.36f);
        for (int i = 0; i < item.mesh.subMeshCount; i++)
            if (materials.Length > 0) preview.DrawMesh(item.mesh, matrix, materials[Mathf.Min(i, materials.Length - 1)], i);
        camera.transform.position = Quaternion.Euler(24f, -38f, 0f) * new Vector3(0f, 0f, -distance);
        camera.transform.LookAt(Vector3.zero);
        preview.Render();
        var texture = preview.EndStaticPreview();
        texture.hideFlags = HideFlags.HideAndDontSave;
        thumbnails[key] = texture;
        return texture;
    }
}
