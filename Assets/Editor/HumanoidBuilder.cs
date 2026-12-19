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

        static void CreatePart(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = color;
        }
    }
}
