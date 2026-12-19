using System.IO;
using UnityEngine;
using UnityEditor;

namespace PvzPrototype.Editor
{
    public static class HumanoidBuilder
    {
        [MenuItem("PVZ/Create Human Blockout Prefab")]
        static void CreatePrefab()
        {
            GameObject root = new GameObject("HumanBlockout");

            Color skin = new Color(0.8f, 0.6f, 0.5f);
            Color shirt = new Color(0.2f, 0.3f, 0.5f);
            Color pants = new Color(0.1f, 0.1f, 0.12f);

            CreatePart(root.transform, "Torso", new Vector3(0f, 0.2f, 0f), new Vector3(0.6f, 0.8f, 0.3f), shirt);
            CreatePart(root.transform, "Head", new Vector3(0f, 0.85f, 0f), new Vector3(0.35f, 0.35f, 0.35f), skin);
            CreatePart(root.transform, "Left Arm", new Vector3(-0.45f, 0.2f, 0f), new Vector3(0.15f, 0.7f, 0.15f), shirt);
            CreatePart(root.transform, "Right Arm", new Vector3(0.45f, 0.2f, 0f), new Vector3(0.15f, 0.7f, 0.15f), shirt);
            CreatePart(root.transform, "Left Leg", new Vector3(-0.18f, -0.55f, 0f), new Vector3(0.18f, 0.7f, 0.18f), pants);
            CreatePart(root.transform, "Right Leg", new Vector3(0.18f, -0.55f, 0f), new Vector3(0.18f, 0.7f, 0.18f), pants);

            Directory.CreateDirectory("Assets/Prefabs");
            PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/HumanBlockout.prefab");
            Object.DestroyImmediate(root);
            Debug.Log("Human blockout prefab saved to Assets/Prefabs/HumanBlockout.prefab");
        }

        [MenuItem("PVZ/Create Monster Blockout Prefab")]
        static void CreateMonsterPrefab()
        {
            GameObject root = new GameObject("MonsterBlockout");

            Material body = CreateLitMaterial(new Color(0.05f, 0.05f, 0.06f));
            Material skin = CreateLitMaterial(new Color(0.3f, 0.3f, 0.28f));
            Material eyes = CreateGlowMaterial(Color.red);

            CreatePart(root.transform, "Torso", new Vector3(0f, 0.3f, 0f), new Vector3(0.55f, 1f, 0.3f), body);
            CreatePart(root.transform, "Head", new Vector3(0f, 1f, 0f), new Vector3(0.32f, 0.38f, 0.32f), skin);
            CreatePart(root.transform, "Left Arm", new Vector3(-0.42f, 0.25f, 0f), new Vector3(0.13f, 1.1f, 0.13f), skin);
            CreatePart(root.transform, "Right Arm", new Vector3(0.42f, 0.25f, 0f), new Vector3(0.13f, 1.1f, 0.13f), skin);
            CreatePart(root.transform, "Left Leg", new Vector3(-0.16f, -0.6f, 0f), new Vector3(0.16f, 0.8f, 0.16f), body);
            CreatePart(root.transform, "Right Leg", new Vector3(0.16f, -0.6f, 0f), new Vector3(0.16f, 0.8f, 0.16f), body);
            CreatePart(root.transform, "Left Eye", new Vector3(-0.08f, 1.05f, 0.17f), new Vector3(0.06f, 0.06f, 0.04f), eyes);
            CreatePart(root.transform, "Right Eye", new Vector3(0.08f, 1.05f, 0.17f), new Vector3(0.06f, 0.06f, 0.04f), eyes);

            GameObject glow = new GameObject("Eye Glow");
            glow.transform.SetParent(root.transform, false);
            glow.transform.localPosition = new Vector3(0f, 1.05f, 0.25f);
            Light eyeLight = glow.AddComponent<Light>();
            eyeLight.type = LightType.Point;
            eyeLight.color = Color.red;
            eyeLight.intensity = 0.6f;
            eyeLight.range = 2f;

            Directory.CreateDirectory("Assets/Prefabs");
            PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/MonsterBlockout.prefab");
            Object.DestroyImmediate(root);
            Debug.Log("Monster blockout prefab saved to Assets/Prefabs/MonsterBlockout.prefab");
        }

        static void CreatePart(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            CreatePart(parent, name, position, scale, CreateLitMaterial(color));
        }

        static void CreatePart(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null && material != null)
                renderer.material = material;
        }

        static Material CreateLitMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                return null;

            Material material = new Material(shader);
            SetMaterialColor(material, color);
            return material;
        }

        static Material CreateGlowMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                return null;

            Material material = new Material(shader);
            SetMaterialColor(material, color);
            if (shader.name == "Standard")
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color);
            }
            return material;
        }

        static void SetMaterialColor(Material material, Color color)
        {
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            else if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            else
                material.color = color;
        }
    }
}
