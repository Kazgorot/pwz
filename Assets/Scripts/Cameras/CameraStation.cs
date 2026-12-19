using UnityEngine;

namespace PvzPrototype
{
    public class CameraStation : InteractableZone
    {
        [SerializeField] SecurityCamera[] securityCameras;
        [SerializeField] Renderer monitorRenderer;

        int currentIndex;

        public SecurityCamera[] SecurityCameras
        {
            get => securityCameras;
            set => securityCameras = value;
        }

        public Renderer MonitorRenderer
        {
            get => monitorRenderer;
            set => monitorRenderer = value;
        }

        public override string Prompt => "E — переключить камеру";

        void Start()
        {
            ApplyCamera();
        }

        public override void Interact()
        {
            if (securityCameras == null || securityCameras.Length == 0)
                return;

            currentIndex = (currentIndex + 1) % securityCameras.Length;
            ApplyCamera();
        }

        void ApplyCamera()
        {
            if (securityCameras == null || securityCameras.Length == 0 || monitorRenderer == null)
                return;

            currentIndex = Mathf.Clamp(currentIndex, 0, securityCameras.Length - 1);
            SecurityCamera securityCamera = securityCameras[currentIndex];
            if (securityCamera != null && securityCamera.Texture != null)
                monitorRenderer.material.mainTexture = securityCamera.Texture;
        }

        void OnGUI()
        {
            if (securityCameras == null || securityCameras.Length == 0)
                return;

            string cameraName = securityCameras[currentIndex] != null
                ? securityCameras[currentIndex].CameraName
                : "Camera";

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(20f, 20f, 400f, 40f), "Камера: " + cameraName, style);
        }
    }
}
