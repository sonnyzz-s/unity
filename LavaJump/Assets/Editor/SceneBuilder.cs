using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Создаёт сцены при первом открытии проекта
[InitializeOnLoad]
public static class SceneBuilder
{
    static SceneBuilder()
    {
        EditorApplication.delayCall += () =>
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && !File.Exists(Path("Level01"))) Build();
        };
    }

    static string Path(string name) => $"Assets/Scenes/{name}.unity";

    [MenuItem("Tools/Build Scenes")]
    static void Build()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Materials");
        Menu("Victory", "You win!", "Menu", "MainMenu");
        Level("Level02", "Victory", 3.5f);
        Level("Level01", "Level02", 2f);
        Menu("MainMenu", "Lava Jump", "Play", "Level01");
        EditorBuildSettings.scenes = new[] {
            new EditorBuildSettingsScene(Path("MainMenu"), true),
            new EditorBuildSettingsScene(Path("Level01"), true),
            new EditorBuildSettingsScene(Path("Level02"), true),
            new EditorBuildSettingsScene(Path("Victory"), true)
        };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(Path("MainMenu"));
    }

    static void Level(string name, string next, float hazardSpeed)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);

        var canvas = NewCanvas();
        var coinTxt = NewText(canvas, "Coins", new Vector2(0, 1), new Vector2(220, -50));
        var bar = NewImage(canvas, "Health", Color.red, new Vector2(1, 1), new Vector2(-340, -50), new Vector2(300, 30));
        bar.pivot = new Vector2(0, 0.5f);

        var manager = new GameObject("GameManager").AddComponent<GameManager>();
        Set(manager, "coinTxt", coinTxt);
        Set(manager, "healthBar", bar);
        var so = new SerializedObject(manager);
        so.FindProperty("nextScene").stringValue = next;
        so.ApplyModifiedPropertiesWithoutUndo();

        Cube("Spawn", new Vector3(0, 0, 0), new Vector3(5, 1, 8), Color.gray);
        Cube("First jump", new Vector3(0, 0, 7.5f), new Vector3(4, 1, 4), Color.gray);
        Cube("Second jump", new Vector3(0, 0.5f, 13), new Vector3(4, 1, 4), Color.gray);
        Cube("Exit island", new Vector3(0, 1, 19), new Vector3(5, 1, 5), Color.gray);

        var lava = Cube("Lava", new Vector3(0, -3, 10), new Vector3(40, 1, 50), new Color(1, 0.4f, 0));
        Trigger(lava);
        Set(lava.AddComponent<Hazard>(), "manager", manager);

        float[,] coins = { { 1.2f, 1.5f, 7.5f }, { -1.2f, 2, 13 }, { 0, 2.5f, 18 } };
        for (int i = 0; i < 3; i++)
        {
            var coin = Cube("Coin", new Vector3(coins[i, 0], coins[i, 1], coins[i, 2]), new Vector3(0.5f, 0.5f, 0.1f), Color.yellow);
            coin.transform.parent = manager.transform;
            Trigger(coin);
            coin.AddComponent<Coin>();
            coin.AddComponent<CoinSpin>();
        }

        var enemy = Cube("MovingHazard", new Vector3(0, 1.5f, 13), new Vector3(0.6f, 1, 0.6f), Color.red);
        Trigger(enemy);
        enemy.AddComponent<Rigidbody>().isKinematic = true;
        Set(enemy.AddComponent<Hazard>(), "manager", manager);
        var moving = new SerializedObject(enemy.AddComponent<MovingHazard>());
        moving.FindProperty("speed").floatValue = hazardSpeed;
        moving.ApplyModifiedPropertiesWithoutUndo();

        var check = new GameObject("Checkpoint");
        check.transform.position = new Vector3(0, 2, 11.8f);
        var box = check.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(4, 2, 1);
        check.AddComponent<Checkpoint>();

        var finish = Cube("Finish", new Vector3(0, 2.5f, 20.5f), new Vector3(1, 2, 0.5f), Color.green);
        Trigger(finish);
        Set(finish.AddComponent<FinishPlane>(), "manager", manager);

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0, 1.6f, -1);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerMovement>();

        var cam = Camera.main.gameObject;
        cam.transform.position = player.transform.position + new Vector3(0, 4, -8);
        cam.transform.rotation = Quaternion.Euler(20, 0, 0);
        Set(cam.AddComponent<CameraFollow>(), "target", player.transform);

        EditorSceneManager.SaveScene(scene, Path(name));
    }

    static void Menu(string name, string title, string label, string target)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        var canvas = NewCanvas();
        var center = new Vector2(0.5f, 0.5f);
        NewText(canvas, title, center, new Vector2(0, 100)).alignment = TextAnchor.MiddleCenter;
        var rect = NewImage(canvas, "Button", Color.gray, center, Vector2.zero, new Vector2(240, 80));
        var button = rect.gameObject.AddComponent<Button>();
        NewText(rect, label, center, Vector2.zero).alignment = TextAnchor.MiddleCenter;
        var load = rect.gameObject.AddComponent<SceneButton>();
        load.sceneName = target;
        UnityEventTools.AddPersistentListener(button.onClick, load.Load);
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        EditorSceneManager.SaveScene(scene, Path(name));
    }

    static GameObject Cube(string name, Vector3 position, Vector3 scale, Color color)
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.position = position;
        cube.transform.localScale = scale;
        var renderer = cube.GetComponent<Renderer>();
        var path = $"Assets/Materials/{ColorUtility.ToHtmlStringRGB(color)}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(renderer.sharedMaterial) { color = color };
            AssetDatabase.CreateAsset(material, path);
        }
        renderer.sharedMaterial = material;
        return cube;
    }

    static void Trigger(GameObject go) => go.GetComponent<Collider>().isTrigger = true;

    static void Set(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Transform NewCanvas()
    {
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        return go.transform;
    }

    static RectTransform NewImage(Transform parent, string name, Color color, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.color = color;
        var rect = image.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    static Text NewText(Transform parent, string value, Vector2 anchor, Vector2 position)
    {
        var text = new GameObject("Text", typeof(Text)).GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 40;
        var rect = text.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(400, 60);
        return text;
    }
}
