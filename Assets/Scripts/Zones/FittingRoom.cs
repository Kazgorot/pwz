using UnityEngine;

namespace PvzPrototype
{
    public class FittingRoom : InteractableZone
    {
        [SerializeField] Transform peekPoint;
        [SerializeField] FirstPersonController firstPerson;
        [SerializeField] PlayerInteraction playerInteraction;

        Camera cam;
        bool isPeeking;
        float exitCooldown;
        Vector3 defaultLocalPosition;
        Quaternion defaultLocalRotation;

        public bool IsPeeking => isPeeking;

        public Transform PeekPoint
        {
            get => peekPoint;
            set => peekPoint = value;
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

        public override string Prompt => isPeeking ? "E — отойти от шторки" : "E — подглядывать";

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
            if (!isPeeking)
                return;

            exitCooldown -= Time.deltaTime;
            if (exitCooldown <= 0f && Input.GetKeyDown(KeyCode.E))
                Interact();
        }

        void LateUpdate()
        {
            if (!isPeeking || cam == null || peekPoint == null)
                return;

            cam.transform.position = peekPoint.position;
            cam.transform.rotation = peekPoint.rotation;
        }

        public override void Interact()
        {
            isPeeking = !isPeeking;

            if (isPeeking)
            {
                exitCooldown = 0.2f;
                if (firstPerson != null)
                    firstPerson.enabled = false;
                if (playerInteraction != null)
                    playerInteraction.enabled = false;

                if (cam != null && peekPoint != null)
                {
                    cam.transform.position = peekPoint.position;
                    cam.transform.rotation = peekPoint.rotation;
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
            if (!isPeeking)
                return;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(20f, 70f, 500f, 40f), "Подглядывание через щель шторки. E — отойти", style);
        }
    }
}
