using System;
using UnityEngine;

namespace PvzPrototype
{
    public class ShiftManager : MonoBehaviour
    {
        [SerializeField] float shiftDurationSeconds = 900f;

        public enum ShiftResult
        {
            None,
            Won,
            Lost
        }

        float timeLeft;
        bool finished;
        ShiftResult result = ShiftResult.None;

        public ShiftResult Result => result;

        public void Win()
        {
            result = ShiftResult.Won;
            finished = true;
        }

        public void Lose()
        {
            result = ShiftResult.Lost;
            finished = true;
        }

        void Awake()
        {
            timeLeft = shiftDurationSeconds;
        }

        void Update()
        {
            if (finished)
                return;

            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                finished = true;
            }
        }

        void OnGUI()
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 24;
            style.normal.textColor = Color.white;

            TimeSpan remaining = TimeSpan.FromSeconds(Mathf.CeilToInt(timeLeft));
            string time = string.Format("{0:00}:{1:00}", (int)remaining.TotalMinutes, remaining.Seconds);
            GUI.Label(new Rect(Screen.width - 260f, 20f, 240f, 40f), time, style);

            if (finished)
            {
                string resultText = "Смена завершена";
                if (result == ShiftResult.Won)
                    resultText = "Вы выжили";
                else if (result == ShiftResult.Lost)
                    resultText = "Вы проиграли";

                GUI.Label(new Rect(Screen.width / 2f - 200f, Screen.height / 2f - 30f, 400f, 60f), resultText, style);
            }
        }
    }
}
