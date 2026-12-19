using UnityEngine;

namespace PvzPrototype
{
    public class CameraStation : InteractableZone
    {
        [SerializeField] string[] cameraNames = { "Вход", "Склад", "Парковка" };

        int currentIndex;

        public override string Prompt => "E — переключить камеру";

        public override void Interact()
        {
            if (cameraNames.Length == 0)
                return;

            currentIndex = (currentIndex + 1) % cameraNames.Length;
        }

        void OnGUI()
        {
            if (cameraNames.Length == 0)
                return;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(20f, 20f, 400f, 40f), "Камера: " + cameraNames[currentIndex], style);
        }
    }
}
