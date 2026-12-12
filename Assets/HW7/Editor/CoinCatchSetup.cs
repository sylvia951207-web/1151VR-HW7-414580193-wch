using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace HW7
{
    internal static class CoinCatchSetup
    {
        private const string Root = "Assets/HW7";
        private const string ScenePath = Root + "/CoinCatch.unity";

        [MenuItem("Tools/HW7/Create Coin Catch Scene")]
        private static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }

            CreateFolder("Materials");
            CreateFolder("Prefabs");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 0.3f, -18);
            camera.orthographic = true;
            camera.orthographicSize = 5.5f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(26, 21, 57, 255);

            Light light = new GameObject("Key Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(32, -30, 0);
            light.intensity = 1.65f;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color32(160, 139, 179, 255);

            var director = new GameObject("GameDirector").AddComponent<GameDirector>();
            director.gameCamera = camera;
            CreateStage();
            CreatePlayer(director);

            var factory = new GameObject("CoinFactory").AddComponent<CoinFactory>();
            factory.director = director;
            factory.gold = CreateCoin("GoldCoin", 1000, new Color32(255, 195, 53, 255));
            factory.silver = CreateCoin("SilverCoin", 100, new Color32(208, 235, 252, 255));
            factory.bronze = CreateCoin("BronzeCoin", 10, new Color32(204, 112, 78, 255));

            if (EditorSceneManager.SaveScene(scene, ScenePath))
            {
                AssetDatabase.SaveAssets();
                Selection.activeGameObject = factory.gameObject;
                Debug.Log("HW7 Coin Catch scene saved. Press Play and use A/D or the arrow keys.");
            }
        }

        private static void CreateStage()
        {
            Transform stage = new GameObject("Stage").transform;
            Material floor = MaterialFor("Platform Plum", new Color32(103, 51, 115, 255), 0.22f);
            Material stripe = MaterialFor("Platform Trim", new Color32(240, 130, 194, 255), 0.25f);
            Material star = MaterialFor("Lilac Dots", new Color32(122, 97, 165, 255), 0.15f);
            Shape(PrimitiveType.Cube, "Platform", stage, new Vector3(0, -4.45f, 1),
                new Vector3(15.3f, 0.65f, 2.5f), floor);
            Shape(PrimitiveType.Cube, "Platform Trim", stage, new Vector3(0, -4.16f, -0.28f),
                new Vector3(15.3f, 0.10f, 0.1f), stripe);

            for (int i = 0; i < 20; i++)
            {
                float x = -8.1f + i * 0.85f;
                float y = -3.6f + Mathf.Repeat(i * 2.63f, 8.75f);
                Shape(PrimitiveType.Sphere, "Backdrop Dot", stage, new Vector3(x, y, 4),
                    Vector3.one * (i % 3 == 0 ? 0.11f : 0.06f), star);
            }
        }

        private static void CreatePlayer(GameDirector director)
        {
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0, -3.55f, 0);
            AddKinematicBody(player);

            BoxCollider catchArea = player.AddComponent<BoxCollider>();
            catchArea.center = new Vector3(0, 0.72f, 0);
            catchArea.size = new Vector3(1.72f, 0.51f, 0.9f);
            player.AddComponent<PlayerCatcher>().director = director;

            Material pink = MaterialFor("Cat Pink", new Color32(252, 160, 211, 255), 0.28f);
            Material lightPink = MaterialFor("Cat Ears", new Color32(255, 214, 236, 255), 0.28f);
            Material dark = MaterialFor("Cat Face", new Color32(85, 30, 77, 255), 0.2f);
            Material basket = MaterialFor("Basket", new Color32(197, 79, 153, 255), 0.35f);
            Transform parent = player.transform;
            Shape(PrimitiveType.Sphere, "Body", parent, new Vector3(0, -0.27f, 0),
                new Vector3(0.89f, 0.59f, 0.7f), pink);
            Shape(PrimitiveType.Sphere, "Head", parent, new Vector3(0, 0.05f, -0.1f),
                new Vector3(1.03f, 0.73f, 0.79f), pink);

            foreach (int side in new[] { -1, 1 })
            {
                Transform ear = Shape(PrimitiveType.Sphere, "Ear", parent,
                    new Vector3(side * 0.34f, 0.38f, -0.13f),
                    new Vector3(0.28f, 0.4f, 0.27f), lightPink);
                ear.localRotation = Quaternion.Euler(0, 0, -side * 27f);
                Shape(PrimitiveType.Sphere, "Eye", parent, new Vector3(side * 0.19f, 0.06f, -0.46f),
                    new Vector3(0.09f, 0.14f, 0.08f), dark);
            }

            Shape(PrimitiveType.Sphere, "Nose", parent, new Vector3(0, -0.06f, -0.49f),
                new Vector3(0.1f, 0.06f, 0.06f), dark);
            Shape(PrimitiveType.Cube, "Basket", parent, new Vector3(0, 0.64f, 0),
                new Vector3(1.62f, 0.21f, 0.9f), basket);
            Shape(PrimitiveType.Cube, "Basket Rim", parent, new Vector3(0, 0.77f, 0),
                new Vector3(1.75f, 0.1f, 0.98f), lightPink);
        }

        private static FallingCoin CreateCoin(string name, int value, Color color)
        {
            GameObject coin = new GameObject(name);
            AddKinematicBody(coin);
            var trigger = coin.AddComponent<SphereCollider>();
            trigger.radius = 0.34f;
            trigger.isTrigger = true;
            var fallingCoin = coin.AddComponent<FallingCoin>();
            fallingCoin.value = value;

            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(coin.transform, false);
            fallingCoin.visual = visual;
            Material edge = MaterialFor(name + " Edge", color * new Color(0.77f, 0.77f, 0.77f, 1), 0.55f);
            Material face = MaterialFor(name + " Face", color, 0.45f);
            Shape(PrimitiveType.Cylinder, "Rim", visual, Vector3.zero,
                new Vector3(0.69f, 0.10f, 0.69f), edge).localRotation = Quaternion.Euler(90, 0, 0);
            Shape(PrimitiveType.Cylinder, "Face", visual, Vector3.zero,
                new Vector3(0.52f, 0.115f, 0.52f), face).localRotation = Quaternion.Euler(90, 0, 0);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(coin, Root + "/Prefabs/" + name + ".prefab");
            Object.DestroyImmediate(coin);
            return prefab.GetComponent<FallingCoin>();
        }

        private static void AddKinematicBody(GameObject target)
        {
            Rigidbody body = target.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private static Transform Shape(PrimitiveType type, string name, Transform parent,
            Vector3 position, Vector3 scale, Material material)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = position;
            shape.transform.localScale = scale;
            shape.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(shape.GetComponent<Collider>());
            return shape.transform;
        }

        private static Material MaterialFor(string name, Color color, float smoothness)
        {
            string path = Root + "/Materials/" + name + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                return existing;

            RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
            string shaderName = "Standard";
            if (pipeline != null)
            {
                shaderName = pipeline.GetType().Name == "HDRenderPipelineAsset"
                    ? "HDRP/Lit"
                    : "Universal Render Pipeline/Lit";
            }

            Shader shader = Shader.Find(shaderName) ?? Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", smoothness);
            if (material.HasProperty("_Glossiness"))
                material.SetFloat("_Glossiness", smoothness);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void CreateFolder(string name)
        {
            if (!AssetDatabase.IsValidFolder(Root + "/" + name))
                AssetDatabase.CreateFolder(Root, name);
        }
    }
}
