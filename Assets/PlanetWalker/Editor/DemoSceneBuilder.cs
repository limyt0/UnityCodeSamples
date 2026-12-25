using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_6000_0_OR_NEWER
using SurfaceMaterial = UnityEngine.PhysicsMaterial;
using SurfaceCombine = UnityEngine.PhysicsMaterialCombine;
#else
using SurfaceMaterial = UnityEngine.PhysicMaterial;
using SurfaceCombine = UnityEngine.PhysicMaterialCombine;
#endif

namespace PlanetWalker.EditorTools
{
    /// <summary>메뉴 한 번으로 데모 씬을 만든다. 외부 에셋 없이 기본 도형만 사용한다.</summary>
    public static class DemoSceneBuilder
    {
        private const string DemoFolder = "Assets/PlanetWalker/Demo";
        private const float PlanetRadius = 20f;

        [MenuItem("Tools/Planet Walker/Create Demo Scene")]
        public static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Directory.CreateDirectory(DemoFolder);
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            Material planetMaterial = CreateMaterial("Planet", new Color(0.35f, 0.55f, 0.35f));
            Material walkableMaterial = CreateMaterial("WalkableRamp", new Color(0.3f, 0.55f, 0.9f));
            Material steepMaterial = CreateMaterial("SteepRamp", new Color(0.85f, 0.35f, 0.3f));
            Material crateMaterial = CreateMaterial("Crate", new Color(0.8f, 0.65f, 0.35f));
            Material playerMaterial = CreateMaterial("Player", new Color(0.95f, 0.95f, 0.95f));

            GravitySource planet = CreatePlanet(planetMaterial);

            CreateRamp("Ramp 30 (walkable)", new Vector3(0.35f, 1f, 0.45f), 30f, walkableMaterial);
            CreateRamp("Ramp 70 (steep)", new Vector3(-0.35f, 1f, 0.45f), 70f, steepMaterial);
            CreateCrates(planet, crateMaterial);

            SurfaceWalker walker = CreatePlayer(planet, playerMaterial);
            SetUpCamera(walker);

            EditorSceneManager.SaveScene(scene, DemoFolder + "/PlanetWalkerDemo.unity");
            AssetDatabase.SaveAssets();
        }

        private static GravitySource CreatePlanet(Material material)
        {
            GameObject planet = CreatePrimitive("Planet", PrimitiveType.Sphere, material);
            planet.transform.localScale = Vector3.one * (PlanetRadius * 2f);

            var source = planet.AddComponent<SphericalGravitySource>();
            SetField(source, "surfaceRadius", PlanetRadius);
            return source;
        }

        private static void CreateRamp(string name, Vector3 direction, float slopeAngle, Material material)
        {
            GameObject ramp = CreatePrimitive(name, PrimitiveType.Cube, material);
            PlaceOnPlanet(ramp.transform, direction, 0f);
            ramp.transform.localScale = new Vector3(4f, 0.5f, 6f);
            ramp.transform.rotation *= Quaternion.Euler(-slopeAngle, 0f, 0f);
        }

        private static void CreateCrates(GravitySource planet, Material material)
        {
            // 황금각 간격으로 배치해 행성 전체에 고르게 흩뿌린다.
            const int count = 40;
            const float goldenAngle = 2.39996f;

            for (int i = 0; i < count; i++)
            {
                float y = 0.8f - 1.7f * i / (count - 1);
                float ring = Mathf.Sqrt(1f - y * y);
                float angle = goldenAngle * i;
                var direction = new Vector3(Mathf.Cos(angle) * ring, y, Mathf.Sin(angle) * ring);

                GameObject crate = CreatePrimitive($"Crate {i:00}", PrimitiveType.Cube, material);
                PlaceOnPlanet(crate.transform, direction, 1f);
                AddGravityBody(crate, planet);
            }
        }

        private static SurfaceWalker CreatePlayer(GravitySource planet, Material material)
        {
            var player = new GameObject("Player");
            player.transform.position = Vector3.up * (PlanetRadius + 0.5f);

            var capsule = player.AddComponent<CapsuleCollider>();
            capsule.center = Vector3.up;
            capsule.height = 2f;
            capsule.radius = 0.5f;
            capsule.sharedMaterial = CreateSlipperyMaterial();

            AddGravityBody(player, planet);
            var walker = player.AddComponent<SurfaceWalker>();
            SetField(walker, "config", CreateConfig());

            AddVisual(player.transform, PrimitiveType.Capsule, Vector3.up, Vector3.one, material);
            AddVisual(player.transform, PrimitiveType.Cube,
                new Vector3(0f, 1.5f, 0.45f), new Vector3(0.5f, 0.2f, 0.3f), material);
            return walker;
        }

        private static void SetUpCamera(SurfaceWalker walker)
        {
            Camera camera = Camera.main;
            SetField(camera.gameObject.AddComponent<FollowCamera>(), "target", walker.transform);
            SetField(camera.gameObject.AddComponent<WalkerDebugHud>(), "walker", walker);
        }

        private static void PlaceOnPlanet(Transform target, Vector3 direction, float height)
        {
            Vector3 up = direction.normalized;
            Vector3 forward = SurfaceMath.HeadingOnSurface(Vector3.forward, up);
            target.SetPositionAndRotation(up * (PlanetRadius + height), Quaternion.LookRotation(forward, up));
        }

        private static void AddGravityBody(GameObject target, GravitySource planet)
        {
            // GravityBody의 RequireComponent가 Rigidbody를 함께 추가한다.
            SetField(target.AddComponent<GravityBody>(), "source", planet);
        }

        private static GameObject CreatePrimitive(string name, PrimitiveType type, Material material)
        {
            GameObject created = GameObject.CreatePrimitive(type);
            created.name = name;
            created.GetComponent<Renderer>().sharedMaterial = material;
            return created;
        }

        private static void AddVisual(
            Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            GameObject visual = CreatePrimitive("Visual", type, material);
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(parent, false);
            visual.transform.localPosition = position;
            visual.transform.localScale = scale;
        }

        private static WalkerConfig CreateConfig()
        {
            string path = DemoFolder + "/WalkerConfig.asset";
            var config = AssetDatabase.LoadAssetAtPath<WalkerConfig>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<WalkerConfig>();
                AssetDatabase.CreateAsset(config, path);
            }

            return config;
        }

        private static SurfaceMaterial CreateSlipperyMaterial()
        {
            // 감속은 WalkerMotor가 맡으므로 마찰을 없애 벽에 매달리지 않게 한다.
            string path = DemoFolder + "/Slippery.physicMaterial";
            var material = AssetDatabase.LoadAssetAtPath<SurfaceMaterial>(path);
            if (material == null)
            {
                material = new SurfaceMaterial
                {
                    dynamicFriction = 0f,
                    staticFriction = 0f,
                    frictionCombine = SurfaceCombine.Minimum
                };
                AssetDatabase.CreateAsset(material, path);
            }

            return material;
        }

        private static Material CreateMaterial(string name, Color color)
        {
            string path = $"{DemoFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                // SRP(URP/HDRP)면 해당 파이프라인의 기본 머티리얼을, 아니면 Standard를 쓴다.
                RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
                material = pipeline != null
                    ? new Material(pipeline.defaultMaterial)
                    : new Material(Shader.Find("Standard"));
                material.color = color;
                AssetDatabase.CreateAsset(material, path);
            }

            return material;
        }

        private static void SetField(Object target, string fieldName, Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(fieldName).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetField(Object target, string fieldName, float value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(fieldName).floatValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
