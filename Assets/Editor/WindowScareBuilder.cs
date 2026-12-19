using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace PvzPrototype.Editor
{
    public static class WindowScareBuilder
    {
        const string ModelPath = "Assets/Models/ScaryMonsterCreature.glb";
        const string FallbackPrefabPath = "Assets/Prefabs/MonsterBlockout.prefab";

        [MenuItem("PVZ/Build Window Scare Scene")]
        static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("Window Scare");

            Material wall = CreateMaterial(new Color(0.32f, 0.3f, 0.29f));
            Material floorMaterial = CreateMaterial(new Color(0.18f, 0.17f, 0.16f));
            Material white = CreateMaterial(new Color(0.85f, 0.83f, 0.8f));
            Material counterMaterial = CreateMaterial(new Color(0.25f, 0.18f, 0.12f));
            Material dark = CreateMaterial(new Color(0.02f, 0.02f, 0.025f));
            Material cardboard = CreateMaterial(new Color(0.5f, 0.35f, 0.2f));
            Material ceramic = CreateMaterial(new Color(0.7f, 0.68f, 0.62f));

            CreateCube(root.transform, "Floor", new Vector3(0f, -0.1f, 2f), new Vector3(6f, 0.2f, 4f), floorMaterial);
            CreateCube(root.transform, "Ceiling", new Vector3(0f, 3.1f, 2f), new Vector3(6f, 0.2f, 4f), wall);
            CreateCube(root.transform, "Left Wall", new Vector3(-3f, 1.5f, 2f), new Vector3(0.2f, 3f, 4f), wall);
            CreateCube(root.transform, "Right Wall", new Vector3(3f, 1.5f, 2f), new Vector3(0.2f, 3f, 4f), wall);
            CreateCube(root.transform, "Back Wall", new Vector3(0f, 1.5f, 4f), new Vector3(6f, 3f, 0.2f), wall);

            CreateCube(root.transform, "Window Wall Left", new Vector3(-2.1f, 1.5f, 0f), new Vector3(1.8f, 3f, 0.2f), wall);
            CreateCube(root.transform, "Window Wall Right", new Vector3(2.1f, 1.5f, 0f), new Vector3(1.8f, 3f, 0.2f), wall);
            CreateCube(root.transform, "Window Wall Bottom", new Vector3(0f, 0.5f, 0f), new Vector3(2.4f, 1f, 0.2f), wall);
            CreateCube(root.transform, "Window Wall Top", new Vector3(0f, 2.7f, 0f), new Vector3(2.4f, 0.6f, 0.2f), wall);

            CreateCube(root.transform, "Frame Left", new Vector3(-1.2f, 1.7f, 0.05f), new Vector3(0.08f, 1.4f, 0.12f), white);
            CreateCube(root.transform, "Frame Right", new Vector3(1.2f, 1.7f, 0.05f), new Vector3(0.08f, 1.4f, 0.12f), white);
            CreateCube(root.transform, "Frame Top", new Vector3(0f, 2.4f, 0.05f), new Vector3(2.48f, 0.08f, 0.12f), white);
            CreateCube(root.transform, "Frame Bottom", new Vector3(0f, 1f, 0.05f), new Vector3(2.48f, 0.08f, 0.12f), white);
            CreateCube(root.transform, "Frame Mullion Vertical", new Vector3(0f, 1.7f, 0.05f), new Vector3(0.06f, 1.4f, 0.1f), white);
            CreateCube(root.transform, "Frame Mullion Horizontal", new Vector3(0f, 1.7f, 0.05f), new Vector3(2.4f, 0.06f, 0.1f), white);
            CreateCube(root.transform, "Sill", new Vector3(0f, 0.95f, 0.25f), new Vector3(2.6f, 0.1f, 0.5f), white);

            CreateCube(root.transform, "Outside Ground", new Vector3(0f, -0.1f, -3f), new Vector3(12f, 0.2f, 6f), dark);

            CreateCube(root.transform, "Counter", new Vector3(0f, 0.45f, 1.6f), new Vector3(4f, 0.9f, 0.8f), counterMaterial);
            CreateCube(root.transform, "Cup", new Vector3(-0.8f, 1.05f, 1.5f), new Vector3(0.12f, 0.3f, 0.12f), ceramic, PrimitiveType.Cylinder);
            CreateCube(root.transform, "Box", new Vector3(0.6f, 0.98f, 1.5f), new Vector3(0.5f, 0.16f, 0.35f), cardboard);
            CreateCube(root.transform, "Bottle", new Vector3(1.1f, 1.15f, 1.6f), new Vector3(0.1f, 0.5f, 0.1f), dark, PrimitiveType.Capsule);

            GameObject creature = InstantiateCreature();
            if (creature != null)
            {
                creature.name = "Creature";
                creature.transform.SetParent(root.transform, false);
                creature.transform.position = new Vector3(0f, 0f, -1f);
            }

            GameObject eyeGlow = new GameObject("Eye Glow");
            eyeGlow.transform.SetParent(root.transform, false);
            eyeGlow.transform.position = new Vector3(0f, 1.65f, -0.75f);
            Light eyeLight = eyeGlow.AddComponent<Light>();
            eyeLight.type = LightType.Point;
            eyeLight.color = Color.red;
            eyeLight.intensity = 0.8f;
            eyeLight.range = 2.5f;

            GameObject ceilingLightObject = new GameObject("Warm Ceiling Light");
            ceilingLightObject.transform.SetParent(root.transform, false);
            Light ceilingLight = ceilingLightObject.AddComponent<Light>();
            ceilingLight.type = LightType.Point;
            ceilingLight.color = new Color(1f, 0.75f, 0.5f);
            ceilingLight.intensity = 1.2f;
            ceilingLight.range = 8f;
            ceilingLight.shadows = LightShadows.Soft;
            ceilingLightObject.transform.position = new Vector3(0f, 2.8f, 1.8f);

            GameObject sillLightObject = new GameObject("Sill Light");
            sillLightObject.transform.SetParent(root.transform, false);
            Light sillLight = sillLightObject.AddComponent<Light>();
            sillLight.type = LightType.Point;
            sillLight.color = new Color(1f, 0.8f, 0.55f);
            sillLight.intensity = 0.5f;
            sillLight.range = 3f;
            sillLightObject.transform.position = new Vector3(0f, 2f, 0.8f);

            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            cam.transform.SetParent(root.transform, false);
            cam.transform.position = new Vector3(0f, 1.6f, 2.8f);
            cam.transform.LookAt(new Vector3(0f, 1.3f, 0f));
            Camera cameraComponent = cam.AddComponent<Camera>();
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = new Color(0.01f, 0.012f, 0.02f);
            cam.AddComponent<AudioListener>();

            RenderSettings.ambientLight = new Color(0.04f, 0.05f, 0.09f);
            RenderSettings.ambientIntensity = 0.4f;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.02f, 0.025f, 0.04f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.015f;
            QualitySettings.shadows = ShadowQuality.All;

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/WindowScare.unity");
            Debug.Log("Window scare scene saved to Assets/Scenes/WindowScare.unity");
        }

        static GameObject InstantiateCreature()
        {
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model != null)
                return (GameObject)PrefabUtility.InstantiatePrefab(model);

            GameObject fallback = AssetDatabase.LoadAssetAtPath<GameObject>(FallbackPrefabPath);
            if (fallback != null)
            {
                Debug.LogWarning("Creature model not imported, using fallback prefab. Install glTFast to import " + ModelPath);
                return (GameObject)PrefabUtility.InstantiatePrefab(fallback);
            }

            Debug.LogWarning("Creature model not found. Install glTFast and reimport " + ModelPath);
            return null;
        }

        static GameObject CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Material material, PrimitiveType type = PrimitiveType.Cube)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null && material != null)
                renderer.material = material;

            return go;
        }

        static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                return null;

            Material material = new Material(shader);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            else if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            else
                material.color = color;
            return material;
        }
    }
}
