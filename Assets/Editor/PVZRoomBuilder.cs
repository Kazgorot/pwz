using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;

namespace PvzPrototype.Editor
{
    public class PvzTexSet
    {
        public string Id;
        public Texture2D Diffuse;
        public Texture2D Normal;

        public PvzTexSet(string id)
        {
            Id = id;
            Diffuse = AssetDatabase.LoadAssetAtPath<Texture2D>(PVZRoomBuilder.TexRoot + id + "/" + id + "_diff_1k.jpg");
            Normal = AssetDatabase.LoadAssetAtPath<Texture2D>(PVZRoomBuilder.TexRoot + id + "/" + id + "_nor_gl_1k.jpg");
        }
    }

    public static class PVZRoomBuilder
    {
        public const string TexRoot = "Assets/PVZ/Textures/";
        const string RoomsPath = "Assets/PVZ/Rooms/";
        const float TileMeters = 2f;
        const float WallHeight = 3f;
        const float DoorHeight = 2.2f;

        static readonly string[] TextureIds = { "concrete_wall_006", "dark_planks", "concrete_floor_worn_001", "metal_plate" };
        static readonly Dictionary<string, PvzTexSet> SetCache = new Dictionary<string, PvzTexSet>();
        static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

        [MenuItem("PVZ/Build Room Assets")]
        static void BuildAll()
        {
            FixTextureImports();
            SetCache.Clear();
            MaterialCache.Clear();
            Directory.CreateDirectory(RoomsPath);
            SaveRoom(BuildCounterRoom(), "PVZ_Room_Counter");
            SaveRoom(BuildOfficeFittingRoom(), "PVZ_Room_OfficeFitting");
            SaveRoom(BuildWarehouseRoom(), "PVZ_Room_Warehouse");
            Debug.Log("PVZ room prefabs saved to " + RoomsPath);
        }

        static void SaveRoom(GameObject room, string name)
        {
            PrefabUtility.SaveAsPrefabAsset(room, RoomsPath + name + ".prefab");
            UnityEngine.Object.DestroyImmediate(room);
        }

        static PvzTexSet GetSet(string id)
        {
            PvzTexSet set;
            if (!SetCache.TryGetValue(id, out set))
            {
                set = new PvzTexSet(id);
                SetCache[id] = set;
            }
            return set;
        }

        static PvzTexSet WallTex { get { return GetSet("concrete_wall_006"); } }
        static PvzTexSet PlanksTex { get { return GetSet("dark_planks"); } }
        static PvzTexSet FloorTex { get { return GetSet("concrete_floor_worn_001"); } }
        static PvzTexSet MetalTex { get { return GetSet("metal_plate"); } }

        static Material Tiled(PvzTexSet set, Color tint, float u, float v)
        {
            string key = set.Id + "|" + tint + "|" + u.ToString("0.##") + "|" + v.ToString("0.##");
            Material mat;
            if (!MaterialCache.TryGetValue(key, out mat))
            {
                mat = new Material(Shader.Find("Standard"));
                mat.mainTexture = set.Diffuse;
                mat.SetTexture("_BumpMap", set.Normal);
                mat.SetTextureScale("_MainTex", new Vector2(u, v));
                mat.SetTextureScale("_BumpMap", new Vector2(u, v));
                mat.color = tint;
                mat.SetFloat("_Glossiness", 0.05f);
                mat.SetFloat("_Metallic", 0f);
                MaterialCache[key] = mat;
            }
            return mat;
        }

        static Material Flat(Color color, float smoothness)
        {
            string key = "flat|" + color + "|" + smoothness;
            Material mat;
            if (!MaterialCache.TryGetValue(key, out mat))
            {
                mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                mat.SetFloat("_Glossiness", smoothness);
                mat.SetFloat("_Metallic", 0f);
                MaterialCache[key] = mat;
            }
            return mat;
        }

        static Material Metal(Color color)
        {
            string key = "metal|" + color;
            Material mat;
            if (!MaterialCache.TryGetValue(key, out mat))
            {
                mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                mat.SetFloat("_Glossiness", 0.3f);
                mat.SetFloat("_Metallic", 0.8f);
                MaterialCache[key] = mat;
            }
            return mat;
        }

        static Material EmissiveScreen(Color emission)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.02f, 0.03f, 0.02f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emission);
            return mat;
        }

        static GameObject Cube(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null)
                go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static GameObject Cylinder(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, Vector3 euler)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.transform.localRotation = Quaternion.Euler(euler);
            if (mat != null)
                go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static GameObject Anchor(Transform parent, string name, Vector3 pos, float rotY)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, rotY, 0f);
            return go;
        }

        static void PointLight(Transform parent, string name, Vector3 pos, Color color, float intensity, float range)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
        }

        static void Lamp(Transform parent, string name, Vector3 pos, Color lightColor, float intensity, float range)
        {
            Cylinder(parent, name + " Shade", pos + new Vector3(0f, 0.15f, 0f), new Vector3(0.45f, 0.25f, 0.45f), Flat(new Color(0.85f, 0.85f, 0.8f), 0.3f), Vector3.zero);
            Cube(parent, name + " Cord", pos + new Vector3(0f, 0.45f, 0f), new Vector3(0.03f, 0.3f, 0.03f), Flat(new Color(0.05f, 0.05f, 0.05f), 0.1f));
            PointLight(parent, name, pos, lightColor, intensity, range);
        }

        static void WallSegmentX(Transform parent, string name, float centerX, float z, float length, float height, float yBase, PvzTexSet set, Color tint)
        {
            Cube(parent, name, new Vector3(centerX, yBase + height / 2f, z), new Vector3(length, height, 0.2f), Tiled(set, tint, length / TileMeters, height / TileMeters));
            if (yBase <= 0.01f)
                Cube(parent, name + " Baseboard", new Vector3(centerX, 0.175f, z), new Vector3(length, 0.15f, 0.26f), Flat(new Color(0.8f, 0.8f, 0.75f), 0.2f));
        }

        static void WallSegmentZ(Transform parent, string name, float x, float centerZ, float length, float height, float yBase, PvzTexSet set, Color tint)
        {
            Cube(parent, name, new Vector3(x, yBase + height / 2f, centerZ), new Vector3(0.2f, height, length), Tiled(set, tint, length / TileMeters, height / TileMeters));
            if (yBase <= 0.01f)
                Cube(parent, name + " Baseboard", new Vector3(x, 0.175f, centerZ), new Vector3(0.26f, 0.15f, length), Flat(new Color(0.8f, 0.8f, 0.75f), 0.2f));
        }

        static void WallX(Transform parent, string name, float z, float width, float gapCenter, float gapWidth, PvzTexSet set, Color tint)
        {
            if (gapWidth <= 0f)
            {
                WallSegmentX(parent, name, 0f, z, width, WallHeight, 0f, set, tint);
                return;
            }
            float leftEdge = -width / 2f;
            float rightEdge = width / 2f;
            float gapLeft = gapCenter - gapWidth / 2f;
            float gapRight = gapCenter + gapWidth / 2f;
            if (gapLeft - leftEdge > 0.01f)
                WallSegmentX(parent, name + " Left", (leftEdge + gapLeft) / 2f, z, gapLeft - leftEdge, WallHeight, 0f, set, tint);
            if (rightEdge - gapRight > 0.01f)
                WallSegmentX(parent, name + " Right", (gapRight + rightEdge) / 2f, z, rightEdge - gapRight, WallHeight, 0f, set, tint);
            WallSegmentX(parent, name + " Lintel", gapCenter, z, gapWidth, WallHeight - DoorHeight, DoorHeight, set, tint);
        }

        static void WallZ(Transform parent, string name, float x, float depth, float gapCenter, float gapWidth, PvzTexSet set, Color tint)
        {
            if (gapWidth <= 0f)
            {
                WallSegmentZ(parent, name, x, 0f, depth, WallHeight, 0f, set, tint);
                return;
            }
            float backEdge = -depth / 2f;
            float frontEdge = depth / 2f;
            float gapBack = gapCenter - gapWidth / 2f;
            float gapFront = gapCenter + gapWidth / 2f;
            if (gapBack - backEdge > 0.01f)
                WallSegmentZ(parent, name + " Back", x, (backEdge + gapBack) / 2f, gapBack - backEdge, WallHeight, 0f, set, tint);
            if (frontEdge - gapFront > 0.01f)
                WallSegmentZ(parent, name + " Front", x, (gapFront + frontEdge) / 2f, frontEdge - gapFront, WallHeight, 0f, set, tint);
            WallSegmentZ(parent, name + " Lintel", x, gapCenter, gapWidth, WallHeight - DoorHeight, DoorHeight, set, tint);
        }

        static GameObject NewRoom(string name, float width, float depth, Color floorTint)
        {
            GameObject root = new GameObject(name);
            Cube(root.transform, "Floor", Vector3.zero, new Vector3(width, 0.2f, depth), Tiled(FloorTex, floorTint, width / TileMeters, depth / TileMeters));
            return root;
        }

        static void BoardedWindow(Transform parent, string name, float x, float y, float z)
        {
            Cube(parent, name + " Night", new Vector3(x + 0.02f, y, z), new Vector3(0.05f, 1.2f, 1.6f), Flat(new Color(0.02f, 0.03f, 0.05f), 0.1f));
            for (int i = 0; i < 3; i++)
                Cube(parent, name + " Plank " + i, new Vector3(x + 0.12f, y - 0.45f + i * 0.45f, z), new Vector3(0.08f, 0.28f, 1.9f), Tiled(PlanksTex, Color.white, 1f, 0.5f));
        }

        static void CrtMonitor(Transform parent, string name, Vector3 pos, bool on)
        {
            Cube(parent, name + " Casing", pos, new Vector3(0.55f, 0.45f, 0.5f), Flat(new Color(0.07f, 0.07f, 0.08f), 0.2f));
            Material screenMat = on ? EmissiveScreen(new Color(0.25f, 0.9f, 0.35f)) : Flat(new Color(0.02f, 0.02f, 0.02f), 0.4f);
            Cube(parent, name + " Screen", pos + new Vector3(0f, 0.03f, 0.26f), new Vector3(0.45f, 0.32f, 0.02f), screenMat);
        }

        static void FittingCabin(Transform parent, string name, float centerX)
        {
            float z = -3f;
            Material frameMat = Tiled(PlanksTex, new Color(0.6f, 0.55f, 0.55f), 1f, 1f);
            Material curtainMat = Flat(new Color(0.12f, 0.05f, 0.12f), 0.1f);
            Cube(parent, name + " Side L", new Vector3(centerX - 0.6f, 1.2f, z), new Vector3(0.08f, 2.2f, 1.4f), frameMat);
            Cube(parent, name + " Side R", new Vector3(centerX + 0.6f, 1.2f, z), new Vector3(0.08f, 2.2f, 1.4f), frameMat);
            Cube(parent, name + " Back", new Vector3(centerX, 1.2f, z - 0.66f), new Vector3(1.28f, 2.2f, 0.08f), frameMat);
            Cube(parent, name + " Top", new Vector3(centerX, 2.3f, z), new Vector3(1.28f, 0.08f, 1.4f), frameMat);
            Cube(parent, name + " Curtain L", new Vector3(centerX - 0.32f, 1.15f, z + 0.68f), new Vector3(0.5f, 2.0f, 0.04f), curtainMat);
            Cube(parent, name + " Curtain R", new Vector3(centerX + 0.32f, 1.15f, z + 0.68f), new Vector3(0.5f, 2.0f, 0.04f), curtainMat);
        }

        static void Shelf(Transform parent, string name, float centerX, float z)
        {
            Cube(parent, name, new Vector3(centerX, 0.9f, z), new Vector3(6f, 1.6f, 1f), Tiled(MetalTex, new Color(0.5f, 0.52f, 0.55f), 3f, 1f));
            for (int i = 0; i < 5; i++)
                Cube(parent, name + " Parcel " + i, new Vector3(centerX - 2.5f + i * 1.25f, 1.9f, z), new Vector3(0.6f, 0.4f, 0.6f), Flat(new Color(0.45f, 0.32f, 0.18f), 0.1f));
        }

        static void ScatterPapers(Transform parent, int count, float area, int seed)
        {
            System.Random random = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                float x = (float)(random.NextDouble() - 0.5) * area;
                float z = (float)(random.NextDouble() - 0.5) * area;
                GameObject paper = Cube(parent, "Paper " + i, new Vector3(x, 0.105f, z), new Vector3(0.21f, 0.005f, 0.297f), Flat(new Color(0.8f, 0.78f, 0.7f), 0.1f));
                paper.transform.localRotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
            }
        }

        static GameObject BuildCounterRoom()
        {
            GameObject root = NewRoom("PVZ Room - Counter", 8f, 8f, new Color(0.55f, 0.55f, 0.55f));
            Transform t = root.transform;
            Color wallTint = new Color(0.75f, 0.78f, 0.75f);
            Color accentTint = new Color(0.6f, 0.25f, 0.4f);

            WallX(t, "Wall Back", -4f, 8f, 0f, 0f, WallTex, accentTint);
            WallZ(t, "Wall Left", -4f, 8f, 0f, 0f, WallTex, wallTint);
            WallZ(t, "Wall Right", 4f, 8f, 0f, 0f, WallTex, wallTint);
            WallX(t, "Wall Front", 4f, 8f, -2.5f, 1.4f, WallTex, wallTint);

            Cube(t, "Entrance Door", new Vector3(-2.5f, 1.1f, 4f), new Vector3(1.3f, 2.2f, 0.12f), Tiled(PlanksTex, Color.white, 0.7f, 1.1f));
            BoardedWindow(t, "Boarded Window", -3.9f, 1.7f, 0f);

            Cube(t, "Order Counter", new Vector3(0f, 0.75f, 0f), new Vector3(3f, 1.5f, 0.8f), Flat(new Color(0.85f, 0.85f, 0.82f), 0.2f));
            Cube(t, "Counter Top", new Vector3(0f, 1.54f, 0f), new Vector3(3.2f, 0.08f, 1f), Flat(new Color(0.92f, 0.92f, 0.9f), 0.3f));
            Cube(t, "Service Window Glass", new Vector3(0f, 2f, 0f), new Vector3(2.6f, 1.1f, 0.04f), Flat(new Color(0.55f, 0.65f, 0.7f), 0.9f));
            Cube(t, "Window Frame L", new Vector3(-1.35f, 2f, 0f), new Vector3(0.1f, 1.3f, 0.12f), Flat(new Color(0.9f, 0.9f, 0.88f), 0.2f));
            Cube(t, "Window Frame R", new Vector3(1.35f, 2f, 0f), new Vector3(0.1f, 1.3f, 0.12f), Flat(new Color(0.9f, 0.9f, 0.88f), 0.2f));
            Cube(t, "Window Frame Top", new Vector3(0f, 2.65f, 0f), new Vector3(2.9f, 0.1f, 0.14f), Flat(new Color(0.9f, 0.9f, 0.88f), 0.2f));

            Cube(t, "Chair Seat", new Vector3(-2.5f, 0.55f, 1.5f), new Vector3(0.5f, 0.08f, 0.5f), Tiled(PlanksTex, Color.white, 0.3f, 0.3f));
            Cube(t, "Chair Back", new Vector3(-2.5f, 0.95f, 1.75f), new Vector3(0.5f, 0.6f, 0.08f), Tiled(PlanksTex, Color.white, 0.3f, 0.3f));
            Cube(t, "Chair Leg L", new Vector3(-2.7f, 0.32f, 1.5f), new Vector3(0.06f, 0.45f, 0.06f), Flat(new Color(0.15f, 0.1f, 0.07f), 0.1f));
            Cube(t, "Chair Leg R", new Vector3(-2.3f, 0.32f, 1.5f), new Vector3(0.06f, 0.45f, 0.06f), Flat(new Color(0.15f, 0.1f, 0.07f), 0.1f));

            Cube(t, "Box 1", new Vector3(2.8f, 0.35f, -2.5f), new Vector3(0.7f, 0.5f, 0.6f), Flat(new Color(0.45f, 0.32f, 0.18f), 0.1f));
            Cube(t, "Box 2", new Vector3(2.9f, 0.25f, -1.6f), new Vector3(0.5f, 0.3f, 0.5f), Flat(new Color(0.42f, 0.3f, 0.17f), 0.1f));
            Cube(t, "Notice Frame", new Vector3(2f, 1.9f, -3.85f), new Vector3(1f, 0.7f, 0.05f), Flat(new Color(0.05f, 0.05f, 0.05f), 0.1f));
            Cube(t, "Notice Paper", new Vector3(2f, 1.9f, -3.81f), new Vector3(0.9f, 0.6f, 0.02f), Flat(new Color(0.75f, 0.72f, 0.62f), 0.1f));
            ScatterPapers(t, 8, 6f, 7);

            Cube(t, "Parking Ground", new Vector3(0f, -0.05f, 7f), new Vector3(10f, 0.2f, 6f), Flat(new Color(0.03f, 0.035f, 0.05f), 0.1f));
            Cube(t, "Parking Car", new Vector3(2f, 0.6f, 8f), new Vector3(1.8f, 1.2f, 4f), Flat(new Color(0.05f, 0.06f, 0.08f), 0.4f));
            Cube(t, "Security Camera", new Vector3(3.6f, 2.7f, -3.6f), new Vector3(0.25f, 0.15f, 0.35f), Flat(new Color(0.8f, 0.8f, 0.78f), 0.2f));

            Lamp(t, "Counter Light", new Vector3(0f, 2.4f, 0f), new Color(1f, 0.95f, 0.85f), 1.2f, 9f);
            Lamp(t, "Entry Light", new Vector3(-2.5f, 2.4f, 2.5f), new Color(0.7f, 0.8f, 1f), 0.5f, 6f);

            Anchor(t, "Counter Point", new Vector3(0f, 0.1f, 1.4f), 180f);
            Anchor(t, "Player Point", new Vector3(0f, 0.1f, -1.5f), 0f);
            Anchor(t, "Exit Point", new Vector3(-2.5f, 0.1f, 3f), 0f);
            Anchor(t, "Parking Point", new Vector3(0f, 0.1f, 6f), 0f);
            Anchor(t, "CAM Counter", new Vector3(3.6f, 2.7f, -3.6f), 135f);
            return root;
        }

        static GameObject BuildOfficeFittingRoom()
        {
            GameObject root = NewRoom("PVZ Room - Office Fitting", 10f, 8f, new Color(0.5f, 0.5f, 0.5f));
            Transform t = root.transform;
            Color wallTint = new Color(0.7f, 0.75f, 0.7f);

            WallX(t, "Wall Back", -4f, 10f, 0f, 0f, WallTex, wallTint);
            WallX(t, "Wall Front", 4f, 10f, 0f, 0f, WallTex, wallTint);
            WallZ(t, "Wall Left", -5f, 8f, 0f, 0f, WallTex, wallTint);
            WallZ(t, "Wall Right", 5f, 8f, 0f, 0f, WallTex, wallTint);
            WallZ(t, "Partition", 0f, 8f, 2f, 1.2f, WallTex, new Color(0.6f, 0.55f, 0.65f));

            BoardedWindow(t, "Boarded Window", -4.9f, 1.7f, 1.5f);

            Cube(t, "Desk Top", new Vector3(-2.5f, 0.85f, -2.5f), new Vector3(3f, 0.08f, 0.9f), Tiled(PlanksTex, new Color(0.7f, 0.65f, 0.6f), 1.5f, 0.5f));
            Cube(t, "Desk Cabinet", new Vector3(-3.9f, 0.45f, -2.5f), new Vector3(0.8f, 0.8f, 0.8f), Flat(new Color(0.35f, 0.38f, 0.32f), 0.2f));
            Cube(t, "Desk Drawer 1", new Vector3(-3.9f, 0.6f, -2.09f), new Vector3(0.7f, 0.25f, 0.02f), Flat(new Color(0.28f, 0.3f, 0.26f), 0.2f));
            Cube(t, "Desk Drawer 2", new Vector3(-3.9f, 0.25f, -2.09f), new Vector3(0.7f, 0.25f, 0.02f), Flat(new Color(0.28f, 0.3f, 0.26f), 0.2f));
            Cube(t, "Desk Leg", new Vector3(-1.1f, 0.42f, -2.5f), new Vector3(0.08f, 0.8f, 0.8f), Flat(new Color(0.2f, 0.2f, 0.2f), 0.1f));

            CrtMonitor(t, "CRT 1", new Vector3(-3.6f, 1.115f, -2.5f), true);
            CrtMonitor(t, "CRT 2", new Vector3(-2.9f, 1.115f, -2.5f), true);
            CrtMonitor(t, "CRT 3", new Vector3(-2.2f, 1.115f, -2.5f), false);
            CrtMonitor(t, "CRT 4", new Vector3(-1.5f, 1.115f, -2.5f), true);
            Cube(t, "Keyboard", new Vector3(-2.5f, 0.92f, -1.9f), new Vector3(0.45f, 0.03f, 0.15f), Flat(new Color(0.1f, 0.1f, 0.1f), 0.2f));

            Cube(t, "Office Chair Seat", new Vector3(-2.5f, 0.55f, -1.2f), new Vector3(0.5f, 0.1f, 0.5f), Flat(new Color(0.1f, 0.1f, 0.12f), 0.2f));
            Cube(t, "Office Chair Back", new Vector3(-2.5f, 0.95f, -0.95f), new Vector3(0.5f, 0.6f, 0.1f), Flat(new Color(0.1f, 0.1f, 0.12f), 0.2f));
            Cylinder(t, "Office Chair Base", new Vector3(-2.5f, 0.12f, -1.2f), new Vector3(0.6f, 0.1f, 0.6f), Flat(new Color(0.08f, 0.08f, 0.08f), 0.2f), Vector3.zero);
            Cube(t, "Office Chair Pole", new Vector3(-2.5f, 0.32f, -1.2f), new Vector3(0.06f, 0.4f, 0.06f), Flat(new Color(0.08f, 0.08f, 0.08f), 0.2f));

            Cube(t, "Filing Cabinet", new Vector3(-4.6f, 0.7f, 0.5f), new Vector3(0.6f, 1.2f, 0.5f), Flat(new Color(0.4f, 0.42f, 0.4f), 0.2f));
            Cube(t, "Filing Drawer 1", new Vector3(-4.6f, 1.05f, 0.76f), new Vector3(0.5f, 0.3f, 0.02f), Flat(new Color(0.32f, 0.34f, 0.32f), 0.2f));
            Cube(t, "Filing Drawer 2", new Vector3(-4.6f, 0.65f, 0.76f), new Vector3(0.5f, 0.3f, 0.02f), Flat(new Color(0.32f, 0.34f, 0.32f), 0.2f));
            Cube(t, "Filing Drawer 3", new Vector3(-4.6f, 0.25f, 0.76f), new Vector3(0.5f, 0.3f, 0.02f), Flat(new Color(0.32f, 0.34f, 0.32f), 0.2f));

            Cylinder(t, "Wall Clock", new Vector3(-1f, 2.3f, -3.85f), new Vector3(0.4f, 0.06f, 0.4f), Flat(new Color(0.85f, 0.85f, 0.8f), 0.3f), new Vector3(90f, 0f, 0f));
            Cube(t, "Clock Hand", new Vector3(-1f, 2.35f, -3.8f), new Vector3(0.02f, 0.12f, 0.01f), Flat(new Color(0.05f, 0.05f, 0.05f), 0.1f));

            System.Random random = new System.Random(11);
            for (int i = 0; i < 5; i++)
            {
                float px = -4f + (float)random.NextDouble() * 3f;
                float py = 1.4f + (float)random.NextDouble() * 1.2f;
                GameObject note = Cube(t, "Wall Note " + i, new Vector3(px, py, -3.88f), new Vector3(0.21f, 0.297f, 0.01f), Flat(new Color(0.75f, 0.72f, 0.62f), 0.1f));
                note.transform.localRotation = Quaternion.Euler(0f, 0f, (float)(random.NextDouble() - 0.5) * 20f);
            }
            ScatterPapers(t, 6, 7f, 13);

            FittingCabin(t, "Cabin 1", 1.6f);
            FittingCabin(t, "Cabin 2", 3.6f);
            Cube(t, "Bench", new Vector3(4.6f, 0.42f, 0.5f), new Vector3(0.5f, 0.1f, 2f), Tiled(PlanksTex, Color.white, 0.3f, 1f));
            Cube(t, "Bench Leg 1", new Vector3(4.6f, 0.18f, -0.3f), new Vector3(0.4f, 0.35f, 0.08f), Flat(new Color(0.15f, 0.1f, 0.07f), 0.1f));
            Cube(t, "Bench Leg 2", new Vector3(4.6f, 0.18f, 1.3f), new Vector3(0.4f, 0.35f, 0.08f), Flat(new Color(0.15f, 0.1f, 0.07f), 0.1f));
            Cube(t, "Mirror Frame", new Vector3(4.88f, 1.6f, 2.5f), new Vector3(0.06f, 1.3f, 0.9f), Flat(new Color(0.1f, 0.1f, 0.1f), 0.2f));
            Cube(t, "Mirror Glass", new Vector3(4.84f, 1.6f, 2.5f), new Vector3(0.02f, 1.2f, 0.8f), Flat(new Color(0.6f, 0.65f, 0.7f), 0.9f));

            Cube(t, "Camera Office", new Vector3(-4.6f, 2.7f, -3.6f), new Vector3(0.25f, 0.15f, 0.35f), Flat(new Color(0.8f, 0.8f, 0.78f), 0.2f));
            Cube(t, "Camera Hall", new Vector3(4.6f, 2.7f, 3.6f), new Vector3(0.25f, 0.15f, 0.35f), Flat(new Color(0.8f, 0.8f, 0.78f), 0.2f));

            Lamp(t, "Office Light", new Vector3(-2.5f, 2.4f, 0f), new Color(1f, 0.95f, 0.85f), 1.3f, 10f);
            Lamp(t, "Fitting Light", new Vector3(3f, 2.4f, -1f), new Color(0.8f, 0.6f, 0.9f), 0.5f, 5f);
            PointLight(t, "Monitor Glow", new Vector3(-2.5f, 1.4f, -2f), new Color(0.4f, 1f, 0.5f), 0.4f, 3f);

            Anchor(t, "Camera Station", new Vector3(-2.5f, 0.9f, -1.8f), 0f);
            Anchor(t, "Peek Point", new Vector3(1.6f, 1.6f, -2.1f), 180f);
            Anchor(t, "Client Spot Fitting", new Vector3(2.5f, 0.1f, -1.5f), 180f);
            Anchor(t, "CAM 1 Office", new Vector3(-4.6f, 2.7f, -3.6f), 45f);
            Anchor(t, "CAM 2 Hall", new Vector3(4.6f, 2.7f, 3.6f), 225f);
            return root;
        }

        static GameObject BuildWarehouseRoom()
        {
            GameObject root = NewRoom("PVZ Room - Warehouse", 10f, 10f, new Color(0.4f, 0.4f, 0.42f));
            Transform t = root.transform;
            Color wallTint = new Color(0.5f, 0.52f, 0.5f);

            WallX(t, "Wall Back", -5f, 10f, 0f, 0f, WallTex, wallTint);
            WallX(t, "Wall Front", 5f, 10f, 0f, 0f, WallTex, wallTint);
            WallZ(t, "Wall Left", -5f, 10f, 0f, 0f, WallTex, wallTint);
            WallZ(t, "Wall Right", 5f, 10f, 3f, 1.6f, MetalTex, new Color(0.6f, 0.6f, 0.62f));

            Cube(t, "Warehouse Door", new Vector3(5f, 1.15f, 3f), new Vector3(0.12f, 2.3f, 1.5f), Tiled(MetalTex, new Color(0.45f, 0.47f, 0.5f), 0.8f, 1.2f));
            Cube(t, "Door Lock", new Vector3(4.9f, 1.2f, 2.4f), new Vector3(0.1f, 0.2f, 0.15f), Metal(new Color(0.6f, 0.5f, 0.15f)));

            Shelf(t, "Shelf 1", -1f, -3f);
            Shelf(t, "Shelf 2", -1f, 0f);
            Shelf(t, "Shelf 3", -1f, 2.5f);

            Cube(t, "Crate 1", new Vector3(3.5f, 0.6f, -1.5f), new Vector3(1f, 1f, 1f), Tiled(PlanksTex, new Color(0.7f, 0.6f, 0.5f), 0.5f, 0.5f));
            Cube(t, "Crate 2", new Vector3(3.6f, 1.4f, -1.4f), new Vector3(0.8f, 0.8f, 0.8f), Tiled(PlanksTex, new Color(0.65f, 0.55f, 0.45f), 0.4f, 0.4f));
            Cube(t, "Loose Parcel 1", new Vector3(2.5f, 0.3f, 1.5f), new Vector3(0.6f, 0.4f, 0.5f), Flat(new Color(0.45f, 0.32f, 0.18f), 0.1f));
            Cube(t, "Loose Parcel 2", new Vector3(-3f, 0.25f, 3.5f), new Vector3(0.5f, 0.3f, 0.6f), Flat(new Color(0.42f, 0.3f, 0.17f), 0.1f));
            ScatterPapers(t, 4, 8f, 17);

            Cube(t, "Security Camera", new Vector3(-4.6f, 2.7f, -4.6f), new Vector3(0.25f, 0.15f, 0.35f), Flat(new Color(0.8f, 0.8f, 0.78f), 0.2f));

            Lamp(t, "Warehouse Light", new Vector3(0f, 2.4f, 0f), new Color(1f, 0.9f, 0.75f), 0.6f, 10f);
            Lamp(t, "Door Light", new Vector3(4f, 2.4f, 3f), new Color(0.8f, 0.85f, 1f), 0.4f, 5f);

            Anchor(t, "Warehouse Door Point", new Vector3(4.5f, 0.1f, 3f), 90f);
            Anchor(t, "Hide Point", new Vector3(3.2f, 1.6f, 0f), 90f);
            Anchor(t, "CAM 3 Warehouse", new Vector3(-4.6f, 2.7f, -4.6f), 45f);
            return root;
        }

        static void FixTextureImports()
        {
            foreach (string id in TextureIds)
            {
                SetNormalImport(TexRoot + id + "/" + id + "_nor_gl_1k.jpg");
                SetRepeatImport(TexRoot + id + "/" + id + "_diff_1k.jpg");
                SetRepeatImport(TexRoot + id + "/" + id + "_rough_1k.jpg");
            }
            AssetDatabase.SaveAssets();
        }

        static void SetNormalImport(string path)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                return;
            if (importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.SaveAndReimport();
            }
        }

        static void SetRepeatImport(string path)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                return;
            if (importer.wrapMode != TextureWrapMode.Repeat)
            {
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.SaveAndReimport();
            }
        }
    }
}
