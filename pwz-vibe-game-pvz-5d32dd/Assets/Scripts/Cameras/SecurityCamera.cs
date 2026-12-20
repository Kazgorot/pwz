using UnityEngine;

namespace PvzPrototype
{
    [RequireComponent(typeof(Camera))]
    public class SecurityCamera : MonoBehaviour
    {
        [SerializeField] string cameraName = "Camera";

        public string CameraName
        {
            get => cameraName;
            set => cameraName = value;
        }

        public RenderTexture Texture { get; private set; }

        void Awake()
        {
            Camera cam = GetComponent<Camera>();
            Texture = new RenderTexture(512, 512, 16);
            cam.targetTexture = Texture;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
        }
    }
}
