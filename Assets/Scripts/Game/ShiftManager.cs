using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PvzPrototype
{
    public class ShiftManager : MonoBehaviour
    {
        [SerializeField] float shiftDurationSeconds = 900f;
        [SerializeField] int maxWrongOrders = 5;
        [SerializeField] float killSequenceDuration = 2f;
        [SerializeField] AudioSource footstepsSource;
        [SerializeField] AudioClip jumpscareClip;

        public enum ShiftResult
        {
            None,
            Won,
            Lost
        }

        float timeLeft;
        bool finished;
        ShiftResult result = ShiftResult.None;
        int wrongOrders;
        bool killSequenceStarted;

        public ShiftResult Result => result;
        public int WrongOrders => wrongOrders;
        public int MaxWrongOrders => maxWrongOrders;

        public AudioSource FootstepsSource
        {
            get => footstepsSource;
            set => footstepsSource = value;
        }

        public AudioClip JumpscareClip
        {
            get => jumpscareClip;
            set => jumpscareClip = value;
        }

        public void Win()
        {
            if (finished)
                return;

            result = ShiftResult.Won;
            finished = true;
        }

        public void Lose()
        {
            if (finished)
                return;

            result = ShiftResult.Lost;
            finished = true;
        }

        public void RegisterWrongOrder()
        {
            if (finished || killSequenceStarted)
                return;

            wrongOrders++;
            if (wrongOrders >= maxWrongOrders)
            {
                killSequenceStarted = true;
                StartCoroutine(MonsterKillSequence());
            }
        }

        void Awake()
        {
            timeLeft = shiftDurationSeconds;
        }

        void Update()
        {
            if (finished)
            {
                if (Input.GetKeyDown(KeyCode.Return))
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }

            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                Win();
            }
        }

        IEnumerator MonsterKillSequence()
        {
            if (footstepsSource != null)
                footstepsSource.Play();

            yield return new WaitForSeconds(killSequenceDuration);

            if (jumpscareClip != null && footstepsSource != null)
                footstepsSource.PlayOneShot(jumpscareClip);

            Lose();
        }

        void OnGUI()
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 24;
            style.normal.textColor = Color.white;

            TimeSpan remaining = TimeSpan.FromSeconds(Mathf.CeilToInt(timeLeft));
            string time = string.Format("{0:00}:{1:00}", (int)remaining.TotalMinutes, remaining.Seconds);
            GUI.Label(new Rect(Screen.width - 260f, 20f, 240f, 40f), time, style);
            GUI.Label(new Rect(Screen.width - 260f, 70f, 240f, 40f), "Ошибки: " + wrongOrders + "/" + maxWrongOrders, style);

            if (killSequenceStarted && !finished)
                GUI.Label(new Rect(Screen.width / 2f - 200f, Screen.height / 2f - 30f, 400f, 60f), "Топот шагов...", style);

            if (finished)
            {
                string resultText = "Смена завершена";
                if (result == ShiftResult.Won)
                    resultText = "Вы выжили";
                else if (result == ShiftResult.Lost)
                    resultText = "Вы проиграли";

                resultText += " | Enter — перезапуск";
                GUI.Label(new Rect(Screen.width / 2f - 200f, Screen.height / 2f - 30f, 400f, 60f), resultText, style);
            }
        }
    }
}
