using UnityEngine;

namespace PvzPrototype
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] float maxDistance = 3f;

        Camera cam;
        InteractableZone current;

        void Awake()
        {
            if (Camera.main != null)
                cam = Camera.main;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                bool unlock = Cursor.lockState == CursorLockMode.Locked;
                Cursor.lockState = unlock ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = unlock;
            }

            current = null;
            if (cam == null)
                return;

            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
                current = hit.collider.GetComponentInParent<InteractableZone>();

            if (current == null)
                return;

            if (Input.GetKeyDown(KeyCode.E))
                current.Interact();

            OrderCounter counter = current as OrderCounter;
            if (counter != null && Input.GetKeyDown(KeyCode.R))
                counter.Refuse();

            WarehouseDoor door = current as WarehouseDoor;
            if (door != null && Input.GetKeyDown(KeyCode.L))
            {
                if (door.State == WarehouseDoor.DoorState.Locked)
                    door.Unlock();
                else
                    door.Lock();
            }
        }

        void OnGUI()
        {
            if (current == null)
                return;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 22;
            style.normal.textColor = Color.white;

            Rect box = new Rect(Screen.width / 2f - 300f, Screen.height - 110f, 600f, 60f);
            GUI.Box(box, GUIContent.none);
            GUI.Label(box, current.Prompt, style);
        }
    }
}
