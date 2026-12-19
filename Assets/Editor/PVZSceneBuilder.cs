using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace PvzPrototype.Editor
{
    public static class PVZSceneBuilder
    {
        [MenuItem("PVZ/Build Blockout Scene")]
        static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject root = new GameObject("PVZ Blockout");

            GameObject shiftObject = new GameObject("Shift Manager");
            ShiftManager shiftManager = shiftObject.AddComponent<ShiftManager>();

            AudioClip footstepsClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/footsteps.wav");
            AudioClip jumpscareClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/jumpscare.wav");
            AudioClip ambienceClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ambience.wav");
            AudioSource shiftFootsteps = shiftObject.AddComponent<AudioSource>();
            shiftFootsteps.clip = footstepsClip;
            shiftFootsteps.playOnAwake = false;
            shiftManager.FootstepsSource = shiftFootsteps;
            shiftManager.JumpscareClip = jumpscareClip;

            Texture2D floorTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/floor_tiles.png");
            Texture2D wallTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/wall_paint.png");
            Texture2D ceilingTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/ceiling_tiles.png");
            Texture2D accentTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/accent_wall.png");

            Material floorMaterial = CreateMaterial(floorTexture, new Color(0.55f, 0.55f, 0.55f));
            Material wallMaterial = CreateMaterial(wallTexture, new Color(0.85f, 0.83f, 0.8f));
            Material ceilingMaterial = CreateMaterial(ceilingTexture, new Color(0.95f, 0.95f, 0.95f));
            Material accentMaterial = CreateMaterial(accentTexture, new Color(0.65f, 0.3f, 0.6f));

            CreateCube(root.transform, "Floor", new Vector3(2.5f, 0f, 0f), new Vector3(23f, 0.2f, 12f), floorMaterial);
            CreateCube(root.transform, "Ceiling", new Vector3(2.5f, 3.6f, 0f), new Vector3(23f, 0.2f, 12f), ceilingMaterial);

            CreateCube(root.transform, "Left Wall", new Vector3(-9.1f, 1.75f, 0f), new Vector3(0.2f, 3.5f, 12f), wallMaterial);
            CreateCube(root.transform, "Right Wall", new Vector3(14.1f, 1.75f, 0f), new Vector3(0.2f, 3.5f, 12f), wallMaterial);
            CreateCube(root.transform, "Back Wall", new Vector3(2.5f, 1.75f, -6.1f), new Vector3(23f, 3.5f, 0.2f), wallMaterial);
            CreateCube(root.transform, "Front Wall", new Vector3(4f, 1.75f, 6.1f), new Vector3(20f, 3.5f, 0.2f), wallMaterial);

            CreatePartition(root.transform, "Partition Entry Counter", -6f, wallMaterial);
            CreatePartition(root.transform, "Partition Counter Office", -2f, wallMaterial);
            CreatePartition(root.transform, "Partition Office Fitting", 2f, wallMaterial);
            CreatePartition(root.transform, "Partition Fitting Warehouse", 6f, wallMaterial);

            CreateCube(root.transform, "Accent Wall", new Vector3(4f, 1.75f, -5.9f), new Vector3(4f, 3.5f, 0.1f), accentMaterial);

            GameObject counter = CreateCube(root.transform, "Order Counter", new Vector3(-4f, 0.75f, 0f), new Vector3(2f, 1.5f, 1f), Color.white);
            OrderCounter counterComponent = counter.AddComponent<OrderCounter>();
            counterComponent.Shift = shiftManager;

            GameObject counterPoint = new GameObject("Counter Point");
            counterPoint.transform.SetParent(root.transform, false);
            counterPoint.transform.position = new Vector3(-4f, 0f, 1.5f);

            GameObject exitPoint = new GameObject("Exit Point");
            exitPoint.transform.SetParent(root.transform, false);
            exitPoint.transform.position = new Vector3(-8f, 0f, 3f);

            GameObject normalClient = CreateClient("Normal Client", new Vector3(-8f, 1f, 0f));
            ClientController normalClientController = normalClient.AddComponent<ClientController>();
            normalClientController.CounterPoint = counterPoint.transform;
            normalClientController.ExitPoint = exitPoint.transform;
            normalClientController.IsAnomaly = false;

            GameObject anomalyClient = CreateClient("Anomaly Client", new Vector3(-8f, 1f, 2f));
            ClientController anomalyClientController = anomalyClient.AddComponent<ClientController>();
            anomalyClientController.CounterPoint = counterPoint.transform;
            anomalyClientController.ExitPoint = exitPoint.transform;
            anomalyClientController.IsAnomaly = true;
            AnomalyController anomaly = anomalyClient.AddComponent<AnomalyController>();
            anomaly.Client = anomalyClientController;

            GameObject secondFigure = CreateClient("Second Figure", new Vector3(-6f, 1f, 0f), "Assets/Models/ScaryMonsterCreature.glb");
            secondFigure.SetActive(false);
            anomaly.SecondFigure = secondFigure;

            GameObject duplicateClient = CreateClient("Duplicate Client", new Vector3(-7f, 1f, 0f));
            duplicateClient.SetActive(false);
            anomaly.DuplicateClient = duplicateClient;

            GameObject roomLightObject = new GameObject("Office Light");
            roomLightObject.transform.SetParent(root.transform, false);
            Light roomLight = roomLightObject.AddComponent<Light>();
            roomLight.type = LightType.Point;
            roomLight.color = new Color(1f, 0.85f, 0.65f);
            roomLight.intensity = 1.4f;
            roomLight.range = 10f;
            roomLight.shadows = LightShadows.Soft;
            roomLightObject.transform.position = new Vector3(0f, 3.2f, 0f);
            anomaly.RoomLight = roomLight;
            anomaly.RoomLightIntensity = 1.4f;

            GameObject counterLightObject = new GameObject("Counter Light");
            counterLightObject.transform.SetParent(root.transform, false);
            Light counterLight = counterLightObject.AddComponent<Light>();
            counterLight.type = LightType.Point;
            counterLight.color = new Color(1f, 0.8f, 0.55f);
            counterLight.intensity = 1.6f;
            counterLight.range = 8f;
            counterLight.shadows = LightShadows.Soft;
            counterLightObject.transform.position = new Vector3(-4f, 3.2f, 1f);

            GameObject warehouseLightObject = new GameObject("Warehouse Light");
            warehouseLightObject.transform.SetParent(root.transform, false);
            Light warehouseLight = warehouseLightObject.AddComponent<Light>();
            warehouseLight.type = LightType.Point;
            warehouseLight.color = new Color(0.55f, 0.65f, 0.9f);
            warehouseLight.intensity = 0.35f;
            warehouseLight.range = 9f;
            warehouseLightObject.transform.position = new Vector3(9f, 3.2f, 0f);
            FlickerLight warehouseFlicker = warehouseLightObject.AddComponent<FlickerLight>();
            warehouseFlicker.TargetLight = warehouseLight;

            AudioSource anomalyFootsteps = anomalyClient.AddComponent<AudioSource>();
            anomalyFootsteps.clip = footstepsClip;
            anomaly.FootstepsSource = anomalyFootsteps;
            anomaly.JumpscareClip = jumpscareClip;
            anomaly.Kind = AnomalyController.AnomalyKind.SecondFigure;
            counterComponent.Clients = new[] { normalClientController, anomalyClientController };

            GameObject monitor = CreateCube(root.transform, "Camera Station", new Vector3(0f, 1.2f, -2f), new Vector3(1.5f, 1f, 0.2f), new Color(0.05f, 0.08f, 0.12f));
            CameraStation cameraStation = monitor.AddComponent<CameraStation>();
            SecurityCamera entryCamera = CreateSecurityCamera(root.transform, "Entry Security Camera", new Vector3(-8f, 2.5f, -3.5f), new Vector3(30f, 0f, 0f), "Вход");
            SecurityCamera warehouseCamera = CreateSecurityCamera(root.transform, "Warehouse Security Camera", new Vector3(8f, 2.5f, -3.5f), new Vector3(30f, 0f, 0f), "Склад");
            SecurityCamera parkingCamera = CreateSecurityCamera(root.transform, "Parking Security Camera", new Vector3(-8f, 2.5f, 3.5f), new Vector3(30f, 180f, 0f), "Парковка");
            cameraStation.SecurityCameras = new[] { entryCamera, warehouseCamera, parkingCamera };
            cameraStation.MonitorRenderer = monitor.GetComponent<Renderer>();

            GameObject cabin = CreateCube(root.transform, "Fitting Cabin", new Vector3(3f, 1.5f, -2f), new Vector3(0.8f, 3f, 1.5f), new Color(0.1f, 0.05f, 0.1f));
            cabin.AddComponent<FittingRoom>();
            CreateCube(root.transform, "Fitting Cabin 2", new Vector3(4f, 1.5f, -2f), new Vector3(0.8f, 3f, 1.5f), new Color(0.1f, 0.05f, 0.1f));
            CreateCube(root.transform, "Fitting Cabin 3", new Vector3(5f, 1.5f, -2f), new Vector3(0.8f, 3f, 1.5f), new Color(0.1f, 0.05f, 0.1f));

            for (int i = 0; i < 3; i++)
                CreateCube(root.transform, "Shelf " + i, new Vector3(8f, 0.75f, -2f + i * 2f), new Vector3(4f, 1.5f, 0.8f), new Color(0.23f, 0.26f, 0.32f));

            GameObject door = CreateCube(root.transform, "Warehouse Door", new Vector3(11f, 1.5f, 3f), new Vector3(2f, 3f, 0.2f), new Color(0.08f, 0.1f, 0.14f));
            WarehouseDoor doorComponent = door.AddComponent<WarehouseDoor>();
            doorComponent.DoorVisual = door.transform;

            MonsterDoorController monsterDoor = door.AddComponent<MonsterDoorController>();
            monsterDoor.Door = doorComponent;
            monsterDoor.Shift = shiftManager;
            AudioSource footsteps = door.AddComponent<AudioSource>();
            footsteps.clip = footstepsClip;
            monsterDoor.FootstepsSource = footsteps;
            monsterDoor.JumpscareClip = jumpscareClip;

            GameObject hidingSpot = CreateCube(root.transform, "Hiding Spot", new Vector3(10f, 1f, 2f), new Vector3(1f, 2f, 1f), new Color(0.1f, 0.12f, 0.16f));
            HidingSpot hidingSpotComponent = hidingSpot.AddComponent<HidingSpot>();
            monsterDoor.HidingSpot = hidingSpotComponent;

            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.1f, 2f);
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 2f;
            character.center = new Vector3(0f, 1f, 0f);
            FirstPersonController firstPerson = player.AddComponent<FirstPersonController>();
            PlayerInteraction playerInteraction = player.AddComponent<PlayerInteraction>();

            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            cam.transform.SetParent(player.transform, false);
            cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            Camera mainCamera = cam.AddComponent<Camera>();
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.01f, 0.012f, 0.02f);
            cam.AddComponent<AudioListener>();
            AudioSource ambience = cam.AddComponent<AudioSource>();
            ambience.clip = ambienceClip;
            ambience.loop = true;
            ambience.playOnAwake = true;
            firstPerson.CameraTransform = cam.transform;

            FittingRoom fittingRoom = cabin.GetComponent<FittingRoom>();
            GameObject peekPoint = new GameObject("Peek Point");
            peekPoint.transform.SetParent(root.transform, false);
            peekPoint.transform.position = new Vector3(3f, 1.6f, -1f);
            peekPoint.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            fittingRoom.PeekPoint = peekPoint.transform;
            fittingRoom.FirstPerson = firstPerson;
            fittingRoom.PlayerInteraction = playerInteraction;

            GameObject hidePoint = new GameObject("Hide Point");
            hidePoint.transform.SetParent(root.transform, false);
            hidePoint.transform.position = new Vector3(10f, 1.6f, 2f);
            hidePoint.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            hidingSpotComponent.HidePoint = hidePoint.transform;
            hidingSpotComponent.FirstPerson = firstPerson;
            hidingSpotComponent.PlayerInteraction = playerInteraction;

            GameObject moonObject = new GameObject("Moon Light");
            moonObject.transform.SetParent(root.transform, false);
            Light moon = moonObject.AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(0.35f, 0.45f, 0.7f);
            moon.intensity = 0.08f;
            moonObject.transform.rotation = Quaternion.Euler(60f, -30f, 0f);

            RenderSettings.ambientLight = new Color(0.04f, 0.05f, 0.09f);
            RenderSettings.ambientIntensity = 0.4f;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.02f, 0.025f, 0.04f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.015f;
            QualitySettings.shadows = ShadowQuality.All;

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/PVZBlockout.unity");
            Debug.Log("PVZ blockout scene saved to Assets/Scenes/PVZBlockout.unity");
        }

        static void CreatePartition(Transform parent, string name, float x, Material material)
        {
            CreateCube(parent, name + " Back", new Vector3(x, 1.75f, -3.5f), new Vector3(0.2f, 3.5f, 5f), material);
            CreateCube(parent, name + " Front", new Vector3(x, 1.75f, 3.5f), new Vector3(0.2f, 3.5f, 5f), material);
        }

        static Material CreateMaterial(Texture2D texture, Color fallbackColor)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            if (shader == null)
                return null;

            Material material = new Material(shader);
            if (texture != null)
            {
                material.mainTexture = texture;
                material.mainTextureScale = new Vector2(4f, 4f);
            }
            else
            {
                material.color = fallbackColor;
            }
            return material;
        }

        static GameObject CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null && material != null)
                renderer.material = material;

            return go;
        }

        static GameObject CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
                renderer.material.color = color;

            return go;
        }

        static GameObject CreateClient(string name, Vector3 position, string prefabPath = "Assets/Prefabs/HumanBlockout.prefab")
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null && prefabPath != "Assets/Prefabs/HumanBlockout.prefab")
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/HumanBlockout.prefab");
            GameObject go;
            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                go.name = name;
                go.transform.position = position;
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.name = name;
                go.transform.position = position;
            }
            return go;
        }

        static SecurityCamera CreateSecurityCamera(Transform parent, string name, Vector3 position, Vector3 rotation, string cameraName)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(rotation);
            Camera cameraComponent = go.AddComponent<Camera>();
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = new Color(0.01f, 0.012f, 0.02f);
            SecurityCamera securityCamera = go.AddComponent<SecurityCamera>();
            securityCamera.CameraName = cameraName;
            return securityCamera;
        }
    }
}
