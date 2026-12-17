// Assets/Scenes/Hafta11_Uygulama_Ders/Editor/Hafta11SceneBuilder.cs
// Menü: Hafta 11 > Sahneyi Kur
// Ders notundaki 8.1, 8.2 ve 8.4'e göre sahneyi, koyun prefabını ve Suru nesnesini kurar.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Hafta11SceneBuilder
{
    const string Root = "Assets/Scenes/Hafta11_Uygulama_Ders";
    const string SourceScene = "Assets/Scenes/Hafta9_Uygulama_Ders.unity";
    const string ScenePath = "Assets/Scenes/Hafta11_Uygulama_Ders.unity";
    const string PrefabPath = Root + "/Prefabs/Koyun.prefab";

    [MenuItem("Hafta 11/Sahneyi Kur")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (System.IO.File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog("Hafta 11", "Sahne zaten var. Üzerine yazılsın mı?", "Evet", "Hayır"))
            return;

        // 8.1: 9. haftanın sahnesini çoğalt (zemin 30 x 30 m, sınırlar, oyuncu, kamera, ışık)
        AssetDatabase.DeleteAsset(ScenePath);
        if (!AssetDatabase.CopyAsset(SourceScene, ScenePath))
        {
            Debug.LogError("Kopyalanamadı: " + SourceScene);
            return;
        }
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // Bekçiyi ve iç engelleri sil; zemin, sınırlar, oyuncu, kamera ve ışık kalır
        foreach (string name in new[] { "Bekci", "Engeller" })
        {
            var go = GameObject.Find(name);
            if (go != null) Object.DestroyImmediate(go);
        }

        // 8.2: koyun prefabı
        GameObject prefab = BuildSheepPrefab();

        // 8.4: Suru nesnesi
        var flock = new GameObject("Suru");
        flock.transform.position = Vector3.zero;
        var manager = flock.AddComponent<FlockManager>();
        manager.sheepPrefab = prefab;
        var player = GameObject.Find("Oyuncu");
        if (player != null) manager.player = player.transform;
        else Debug.LogWarning("Oyuncu bulunamadı: Suru'nun Player alanını elle doldurun.");

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = flock;
        Debug.Log("Hafta 11 sahnesi kuruldu: " + ScenePath);
    }

    static GameObject BuildSheepPrefab()
    {
        var sheep = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sheep.name = "Koyun";
        sheep.transform.position = new Vector3(0f, 0.3f, 0f);
        sheep.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
        Object.DestroyImmediate(sheep.GetComponent<BoxCollider>());   // koyunlar fizikle değil Vehicle ile hareket eder
        Paint(sheep, Mat("Koyun", new Color(0.95f, 0.95f, 0.92f)));

        var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
        head.name = "Bas";
        Object.DestroyImmediate(head.GetComponent<BoxCollider>());
        head.transform.SetParent(sheep.transform, false);
        head.transform.localPosition = new Vector3(0f, 0.3f, 0.6f);
        head.transform.localScale = new Vector3(0.6f, 0.6f, 0.3f);
        Paint(head, Mat("Koyun_Bas", new Color(0.15f, 0.15f, 0.15f)));

        var v = sheep.AddComponent<Vehicle>();
        v.mass = 0.25f;
        v.maxSpeed = 3f;                                              // oyuncu 5 m/sn: sürüyü yakalayabilsin
        v.maxForce = 10f;
        sheep.AddComponent<FlockAgent>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(sheep, PrefabPath);
        Object.DestroyImmediate(sheep);                               // sahnede kopya kalmasın (8.7)
        return prefab;
    }

    static void Paint(GameObject go, Material mat)
    {
        go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    // Materyali bulur ya da oluşturur (URP Lit, yoksa Standard)
    static Material Mat(string name, Color color)
    {
        string folder = Root + "/Materials";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder(Root, "Materials");

        string path = folder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = color;
        EditorUtility.SetDirty(mat);
        return mat;
    }
}
