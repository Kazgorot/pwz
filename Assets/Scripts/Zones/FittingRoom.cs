using UnityEngine;

namespace PvzPrototype
{
    public class FittingRoom : InteractableZone
    {
        bool isPeeking;

        public bool IsPeeking => isPeeking;
        public override string Prompt => isPeeking ? "E — отойти от шторки" : "E — подглядывать";

        public override void Interact()
        {
            isPeeking = !isPeeking;
        }

        void OnGUI()
        {
            if (!isPeeking)
                return;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(20f, 70f, 500f, 40f), "Подглядывание через щель шторки", style);
        }
    }
}
