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
            Texture2D wallTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/ceiling_tiles.png");
            Texture2D ceilingTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/ceiling_tiles.png");
            Texture2D accentTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Textures/accent_wall.png");

            Material floorMaterial = CreateMaterial(floorTexture, new Color(0.55f, 0.55f, 0.55f));
            Material wallMaterial = CreateMaterial(wallTexture, new Color(0.85f, 0.83f, 0.8f));
            Material ceilingMaterial = CreateMaterial(ceilingTexture, new Color(0.95f, 0.95f, 0.95f));
            Material accentMaterial = CreateMaterial(accentTexture, new Color(0.65f, 0.3f, 0.6f));
            Material upperFloorMaterial = CreateMaterial(floorTexture, new Color(0.14f, 0.17f, 0.23f));

            CreateCube(root.transform, "Office Floor", new Vector3(-6f, 0f, -4.5f), new Vector3(8f, 0.2f, 5f), upperFloorMaterial);
            CreateCube(root.transform, "Upper Right Room Floor", new Vector3(4f, 0f, -4.5f), new Vector3(12f, 0.2f, 5f), upperFloorMaterial);
            CreateCube(root.transform, "Main Hall Floor", new Vector3(0f, 0f, 2.5f), new Vector3(20f, 0.2f, 9f), floorMaterial);
            CreateCube(root.transform, "Ceiling", new Vector3(0f, 3.1f, 0f), new Vector3(20f, 0.2f, 14f), ceilingMaterial);

            CreateCube(root.transform, "Back Wall", new Vector3(0f, 1.5f, -7.1f), new Vector3(20.2f, 3f, 0.2f), wallMaterial);
            CreateCube(root.transform, "Left Wall", new Vector3(-10.1f, 1.5f, 0f), new Vector3(0.2f, 3f, 14.2f), wallMaterial);

            CreateCube(root.transform, "Right Wall Back", new Vector3(10.1f, 1.5f, -3f), new Vector3(0.2f, 3f, 8f), wallMaterial);
            CreateCube(root.transform, "Right Wall Front", new Vector3(10.1f, 1.5f, 5f), new Vector3(0.2f, 3f, 4f), wallMaterial);
            CreateWindow(root.transform, "Yard Window", new Vector3(10.1f, 1.5f, 2f), new Vector3(0.2f, 3f, 2f));

            CreateCube(root.transform, "Front Wall Left", new Vector3(-7.5f, 1.5f, 7.1f), new Vector3(5f, 3f, 0.2f), wallMaterial);
            CreateCube(root.transform, "Front Wall Middle", new Vector3(-0.5f, 1.5f, 7.1f), new Vector3(5f, 3f, 0.2f), wallMaterial);
            CreateCube(root.transform, "Front Wall Right", new Vector3(7f, 1.5f, 7.1f), new Vector3(6f, 3f, 0.2f), wallMaterial);
            CreateWindow(root.transform, "Parking Window", new Vector3(-4f, 1.5f, 7.1f), new Vector3(2f, 3f, 0.2f));
            CreateOpenDoor(root.transform, "Entry Door", new Vector3(3f, 1.5f, 7.1f), new Vector3(2f, 3f, 0.2f));

            CreateCube(root.transform, "Partition Left", new Vector3(-8.5f, 1.5f, -2f), new Vector3(3f, 3f, 0.2f), wallMaterial);
            CreateCube(root.transform, "Partition Middle", new Vector3(0f, 1.5f, -2f), new Vector3(10f, 3f, 0.2f), wallMaterial);
            CreateCube(root.transform, "Accent Wall", new Vector3(2f, 1.5f, -1.9f), new Vector3(4f, 3f, 0.1f), accentMaterial);
            CreateCube(root.transform, "Partition Right", new Vector3(8.5f, 1.5f, -2f), new Vector3(3f, 3f, 0.2f), wallMaterial);
            GameObject officeDoor = CreateCube(root.transform, "Office Hall Door", new Vector3(-6f, 1.5f, -2f), new Vector3(2f, 3f, 0.2f), new Color(0.4f, 0.4f, 0.4f));
            WarehouseDoor officeDoorComponent = officeDoor.AddComponent<WarehouseDoor>();
            officeDoorComponent.DoorVisual = officeDoor.transform;
            officeDoorComponent.Interact();
            CreateOpenDoor(root.transform, "Upper Right Hall Door", new Vector3(6f, 1.5f, -2f), new Vector3(2f, 3f, 0.2f));

            CreateCube(root.transform, "Office Partition Back", new Vector3(-2f, 1.5f, -6.5f), new Vector3(0.2f, 3f, 1f), wallMaterial);
            CreateCube(root.transform, "Office Partition Front", new Vector3(-2f, 1.5f, -3f), new Vector3(0.2f, 3f, 2f), wallMaterial);

            GameObject door = CreateCube(root.transform, "Warehouse Door", new Vector3(-2f, 1.5f, -5f), new Vector3(0.2f, 3f, 2f), new Color(0.08f, 0.1f, 0.14f));
            WarehouseDoor doorComponent = door.AddComponent<WarehouseDoor>();
            doorComponent.DoorVisual = door.transform;

            MonsterDoorController monsterDoor = door.AddComponent<MonsterDoorController>();
            monsterDoor.Door = doorComponent;
            monsterDoor.Shift = shiftManager;
            AudioSource footsteps = door.AddComponent<AudioSource>();
            footsteps.clip = footstepsClip;
            monsterDoor.FootstepsSource = footsteps;
            monsterDoor.JumpscareClip = jumpscareClip;

            GameObject monitor = CreateCube(root.transform, "Camera Station", new Vector3(-9.5f, 1.5f, -5f), new Vector3(0.2f, 1f, 1.5f), new Color(0.05f, 0.08f, 0.12f));
            CameraStation cameraStation = monitor.AddComponent<CameraStation>();
            SecurityCamera entryCamera = CreateSecurityCamera(root.transform, "Entry Security Camera", new Vector3(3f, 2.5f, 6.5f), new Vector3(30f, 180f, 0f), "Вход");
            SecurityCamera warehouseCamera = CreateSecurityCamera(root.transform, "Warehouse Security Camera", new Vector3(8f, 2.5f, -6f), new Vector3(30f, 0f, 0f), "Склад");
            SecurityCamera parkingCamera = CreateSecurityCamera(root.transform, "Parking Security Camera", new Vector3(-4f, 2.5f, 8f), new Vector3(30f, 0f, 0f), "Парковка");
            cameraStation.SecurityCameras = new[] { entryCamera, warehouseCamera, parkingCamera };
            cameraStation.MonitorRenderer = monitor.GetComponent<Renderer>();

            GameObject counter = CreateCube(root.transform, "Order Counter", new Vector3(2f, 0.75f, 1.5f), new Vector3(4f, 1.5f, 1f), Color.white);
            OrderCounter counterComponent = counter.AddComponent<OrderCounter>();
            counterComponent.Shift = shiftManager;

            GameObject counterPoint = new GameObject("Counter Point");
            counterPoint.transform.SetParent(root.transform, false);
            counterPoint.transform.position = new Vector3(2f, 0f, 3f);

            GameObject exitPoint = new GameObject("Exit Point");
            exitPoint.transform.SetParent(root.transform, false);
            exitPoint.transform.position = new Vector3(3f, 0f, 6f);

            GameObject normalClientTemplate = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            normalClientTemplate.name = "Normal Client Template";
            normalClientTemplate.transform.position = new Vector3(3f, 1f, 6f);
            normalClientTemplate.AddComponent<ClientController>();
            normalClientTemplate.SetActive(false);

            GameObject anomalyClientTemplate = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            anomalyClientTemplate.name = "Anomaly Client Template";
            anomalyClientTemplate.transform.position = new Vector3(5f, 1f, 6f);
            ClientController anomalyTemplateController = anomalyClientTemplate.AddComponent<ClientController>();
            AnomalyController anomalyTemplate = anomalyClientTemplate.AddComponent<AnomalyController>();
            anomalyTemplate.Client = anomalyTemplateController;

            GameObject secondFigure = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            secondFigure.name = "Second Figure";
            secondFigure.transform.position = new Vector3(-4f, 1f, 4f);
            secondFigure.SetActive(false);
            anomalyTemplate.SecondFigure = secondFigure;

            GameObject duplicateClient = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            duplicateClient.name = "Duplicate Client";
            duplicateClient.transform.position = new Vector3(-6f, 1f, 4f);
            duplicateClient.SetActive(false);
            anomalyTemplate.DuplicateClient = duplicateClient;

            GameObject roomLightObject = new GameObject("Room Light");
            roomLightObject.transform.SetParent(root.transform, false);
            Light roomLight = roomLightObject.AddComponent<Light>();
            roomLight.type = LightType.Point;
            roomLight.color = new Color(0.65f, 0.3f, 0.6f);
            roomLight.intensity = 0.8f;
            roomLight.range = 8f;
            roomLightObject.transform.position = new Vector3(-6f, 3f, -5f);
            anomalyTemplate.RoomLight = roomLight;

            GameObject hallLightObject = new GameObject("Hall Light");
            hallLightObject.transform.SetParent(root.transform, false);
            Light hallLight = hallLightObject.AddComponent<Light>();
            hallLight.type = LightType.Point;
            hallLight.intensity = 0.5f;
            hallLight.range = 10f;
            hallLightObject.transform.position = new Vector3(0f, 3f, 2f);

            AudioSource anomalyFootsteps = anomalyClientTemplate.AddComponent<AudioSource>();
            anomalyFootsteps.clip = footstepsClip;
            anomalyTemplate.FootstepsSource = anomalyFootsteps;
            anomalyTemplate.JumpscareClip = jumpscareClip;
            anomalyTemplate.Kind = AnomalyController.AnomalyKind.SecondFigure;
            anomalyClientTemplate.SetActive(false);

            GameObject clientSpawnerObject = new GameObject("Client Spawner");
            ClientSpawner clientSpawner = clientSpawnerObject.AddComponent<ClientSpawner>();
            clientSpawner.NormalClientTemplate = normalClientTemplate;
            clientSpawner.AnomalyClientTemplate = anomalyClientTemplate;
            clientSpawner.OrderCounter = counterComponent;
            clientSpawner.CounterPoint = counterPoint.transform;
            clientSpawner.ExitPoint = exitPoint.transform;
            clientSpawner.NormalSpawnPosition = new Vector3(3f, 1f, 6f);
            clientSpawner.AnomalySpawnPosition = new Vector3(5f, 1f, 6f);

            officeDoorComponent.Counter = counterComponent;

            GameObject cabin = CreateCube(root.transform, "Fitting Room 1", new Vector3(-9f, 1.5f, 0f), new Vector3(2f, 3f, 2f), new Color(0.1f, 0.05f, 0.1f));
            cabin.AddComponent<FittingRoom>();
            CreateCube(root.transform, "Fitting Room 2", new Vector3(-9f, 1.5f, 2.5f), new Vector3(2f, 3f, 2f), new Color(0.1f, 0.05f, 0.1f));
            CreateCube(root.transform, "Fitting Room 3", new Vector3(-9f, 1.5f, 5f), new Vector3(2f, 3f, 2f), new Color(0.1f, 0.05f, 0.1f));

            for (int i = 0; i < 2; i++)
                CreateCube(root.transform, "Shelf " + i, new Vector3(9f, 0.75f, -6f + i * 2f), new Vector3(0.8f, 1.5f, 2f), new Color(0.23f, 0.26f, 0.32f));

            doorComponent.Counter = counterComponent;

            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.1f, 4f);
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 2f;
            character.center = new Vector3(0f, 1f, 0f);
            FirstPersonController firstPerson = player.AddComponent<FirstPersonController>();
            PlayerInteraction playerInteraction = player.AddComponent<PlayerInteraction>();
            monsterDoor.Player = player.transform;

            GameObject cam = new GameObject("Main Camera");
            cam.tag = "MainCamera";
            cam.transform.SetParent(player.transform, false);
            cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            cam.AddComponent<Camera>();
            cam.AddComponent<AudioListener>();
            AudioSource ambience = cam.AddComponent<AudioSource>();
            ambience.clip = ambienceClip;
            ambience.loop = true;
            ambience.playOnAwake = true;
            firstPerson.CameraTransform = cam.transform;

            FittingRoom fittingRoom = cabin.GetComponent<FittingRoom>();
            GameObject peekPoint = new GameObject("Peek Point");
            peekPoint.transform.SetParent(root.transform, false);
            peekPoint.transform.position = new Vector3(-8f, 1.6f, 0f);
            peekPoint.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            fittingRoom.PeekPoint = peekPoint.transform;
            fittingRoom.FirstPerson = firstPerson;
            fittingRoom.PlayerInteraction = playerInteraction;

            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.3f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/PVZBlockoutNew.unity");
            Debug.Log("PVZ blockout scene saved to Assets/Scenes/PVZBlockoutNew.unity");
        }

        static SecurityCamera CreateSecurityCamera(Transform parent, string name, Vector3 position, Vector3 rotation, string cameraName)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.rotation = Quaternion.Euler(rotation);
            go.AddComponent<Camera>();
            SecurityCamera securityCamera = go.AddComponent<SecurityCamera>();
            securityCamera.CameraName = cameraName;
            return securityCamera;
        }

        static Material CreateMaterial(Texture2D texture, Color fallbackColor)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("HDRP/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            Material material = new Material(shader);

            if (texture != null)
            {
                texture.wrapMode = TextureWrapMode.Repeat;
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
            if (renderer != null)
            {
                Material instance = new Material(renderer.material);
                if (material.mainTexture != null)
                {
                    instance.mainTexture = material.mainTexture;
                    instance.mainTextureScale = material.mainTextureScale;
                }
                else
                {
                    instance.color = material.color;
                }
                renderer.material = instance;
            }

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

        static GameObject CreateOpenDoor(Transform parent, string name, Vector3 position, Vector3 scale)
        {
            GameObject door = CreateCube(parent, name, position, scale, new Color(0.4f, 0.4f, 0.4f));
            door.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            Collider doorCollider = door.GetComponent<Collider>();
            if (doorCollider != null)
                doorCollider.enabled = false;

            return door;
        }

        static GameObject CreateWindow(Transform parent, string name, Vector3 position, Vector3 scale)
        {
            return CreateCube(parent, name, position, scale, new Color(0.2f, 0.6f, 0.8f));
        }
    }
}
