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

            CreateCube(root.transform, "Entry Floor", new Vector3(-8f, 0f, 0f), new Vector3(2f, 0.2f, 8f), new Color(0.08f, 0.1f, 0.14f));
            CreateCube(root.transform, "Counter Floor", new Vector3(-4f, 0f, 0f), new Vector3(3f, 0.2f, 8f), new Color(0.85f, 0.85f, 0.85f));
            CreateCube(root.transform, "Office Floor", new Vector3(0f, 0f, 0f), new Vector3(3f, 0.2f, 8f), new Color(0.14f, 0.17f, 0.23f));
            CreateCube(root.transform, "Fitting Floor", new Vector3(4f, 0f, 0f), new Vector3(3f, 0.2f, 8f), new Color(0.23f, 0.12f, 0.23f));
            CreateCube(root.transform, "Warehouse Floor", new Vector3(9f, 0f, 0f), new Vector3(6f, 0.2f, 8f), new Color(0.14f, 0.16f, 0.2f));

            Color wallColor = new Color(0.27f, 0.31f, 0.4f);
            CreateCube(root.transform, "Left Wall", new Vector3(-9.1f, 1.5f, 0f), new Vector3(0.2f, 3f, 8f), wallColor);
            CreateCube(root.transform, "Right Wall", new Vector3(12.1f, 1.5f, 0f), new Vector3(0.2f, 3f, 8f), wallColor);
            CreateCube(root.transform, "Back Wall", new Vector3(1.5f, 1.5f, -4.1f), new Vector3(21.2f, 3f, 0.2f), wallColor);

            GameObject counter = CreateCube(root.transform, "Order Counter", new Vector3(-4f, 0.75f, 0f), new Vector3(2f, 1.5f, 1f), Color.white);
            OrderCounter counterComponent = counter.AddComponent<OrderCounter>();
            counterComponent.Shift = shiftManager;

            GameObject counterPoint = new GameObject("Counter Point");
            counterPoint.transform.SetParent(root.transform, false);
            counterPoint.transform.position = new Vector3(-4f, 0f, 1.5f);

            GameObject exitPoint = new GameObject("Exit Point");
            exitPoint.transform.SetParent(root.transform, false);
            exitPoint.transform.position = new Vector3(-8f, 0f, 3f);

            GameObject normalClient = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            normalClient.name = "Normal Client";
            normalClient.transform.position = new Vector3(-8f, 1f, 0f);
            ClientController normalClientController = normalClient.AddComponent<ClientController>();
            normalClientController.CounterPoint = counterPoint.transform;
            normalClientController.ExitPoint = exitPoint.transform;
            normalClientController.IsAnomaly = false;

            GameObject anomalyClient = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            anomalyClient.name = "Anomaly Client";
            anomalyClient.transform.position = new Vector3(-8f, 1f, 2f);
            ClientController anomalyClientController = anomalyClient.AddComponent<ClientController>();
            anomalyClientController.CounterPoint = counterPoint.transform;
            anomalyClientController.ExitPoint = exitPoint.transform;
            anomalyClientController.IsAnomaly = true;
            AnomalyController anomaly = anomalyClient.AddComponent<AnomalyController>();
            anomaly.Client = anomalyClientController;

            GameObject secondFigure = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            secondFigure.name = "Second Figure";
            secondFigure.transform.position = new Vector3(-6f, 1f, 0f);
            secondFigure.SetActive(false);
            anomaly.SecondFigure = secondFigure;

            GameObject duplicateClient = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            duplicateClient.name = "Duplicate Client";
            duplicateClient.transform.position = new Vector3(-7f, 1f, 0f);
            duplicateClient.SetActive(false);
            anomaly.DuplicateClient = duplicateClient;

            GameObject roomLightObject = new GameObject("Room Light");
            roomLightObject.transform.SetParent(root.transform, false);
            Light roomLight = roomLightObject.AddComponent<Light>();
            roomLight.type = LightType.Point;
            roomLight.intensity = 1f;
            roomLightObject.transform.position = new Vector3(0f, 3f, 0f);
            anomaly.RoomLight = roomLight;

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

            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.7f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/PVZBlockout.unity");
            Debug.Log("PVZ blockout scene saved to Assets/Scenes/PVZBlockout.unity");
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
    }
}
