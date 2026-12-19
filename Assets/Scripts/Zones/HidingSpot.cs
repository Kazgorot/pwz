using UnityEngine;

namespace PvzPrototype
{
    public class HidingSpot : InteractableZone
    {
        [SerializeField] Transform hidePoint;
        [SerializeField] FirstPersonController firstPerson;
        [SerializeField] PlayerInteraction playerInteraction;

        Camera cam;
        bool isHiding;
        float exitCooldown;
        Vector3 defaultLocalPosition;
        Quaternion defaultLocalRotation;

        public bool IsHiding => isHiding;

        public Transform HidePoint
        {
            get => hidePoint;
            set => hidePoint = value;
        }

        public FirstPersonController FirstPerson
        {
            get => firstPerson;
            set => firstPerson = value;
        }

        public PlayerInteraction PlayerInteraction
        {
            get => playerInteraction;
            set => playerInteraction = value;
        }

        public override string Prompt => isHiding ? "E — выйти из укрытия" : "E — спрятаться";

        void Start()
        {
            if (Camera.main != null)
            {
                cam = Camera.main;
                defaultLocalPosition = cam.transform.localPosition;
                defaultLocalRotation = cam.transform.localRotation;
            }
        }

        void Update()
        {
            if (!isHiding)
                return;

            exitCooldown -= Time.deltaTime;
            if (exitCooldown <= 0f && Input.GetKeyDown(KeyCode.E))
                Interact();
        }

        void LateUpdate()
        {
            if (!isHiding || cam == null || hidePoint == null)
                return;

            cam.transform.position = hidePoint.position;
            cam.transform.rotation = hidePoint.rotation;
        }

        public override void Interact()
        {
            isHiding = !isHiding;

            if (isHiding)
            {
                exitCooldown = 0.2f;
                if (firstPerson != null)
                    firstPerson.enabled = false;
                if (playerInteraction != null)
                    playerInteraction.enabled = false;

                if (cam != null && hidePoint != null)
                {
                    cam.transform.position = hidePoint.position;
                    cam.transform.rotation = hidePoint.rotation;
                }
            }
            else
            {
                if (firstPerson != null)
                    firstPerson.enabled = true;
                if (playerInteraction != null)
                    playerInteraction.enabled = true;

                if (cam != null)
                {
                    cam.transform.localPosition = defaultLocalPosition;
                    cam.transform.localRotation = defaultLocalRotation;
                }
            }
        }

        void OnGUI()
        {
            if (!isHiding)
                return;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(20f, 110f, 500f, 40f), "Вы в укрытии. E — выйти", style);
        }
    }
}
