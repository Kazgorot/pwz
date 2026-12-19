using UnityEngine;

namespace PvzPrototype
{
    public class FlickerLight : MonoBehaviour
    {
        [SerializeField] Light targetLight;
        [SerializeField] float minInterval = 2f;
        [SerializeField] float maxInterval = 6f;
        [SerializeField] float flickerDuration = 0.6f;
        [SerializeField] float dimFactor = 0.2f;

        float baseIntensity = 1f;
        float timer;
        float flickerTimer;
        bool flickering;

        public Light TargetLight
        {
            get => targetLight;
            set
            {
                targetLight = value;
                if (targetLight != null)
                    baseIntensity = targetLight.intensity;
            }
        }

        void OnEnable()
        {
            if (targetLight != null)
                baseIntensity = targetLight.intensity;
            timer = Random.Range(minInterval, maxInterval);
        }

        void Update()
        {
            if (targetLight == null)
                return;

            if (!flickering)
            {
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    flickering = true;
                    flickerTimer = 0f;
                }
                return;
            }

            flickerTimer += Time.deltaTime;
            targetLight.intensity = Random.value < 0.5f ? baseIntensity * dimFactor : baseIntensity;
            if (flickerTimer >= flickerDuration)
            {
                flickering = false;
                targetLight.intensity = baseIntensity;
                timer = Random.Range(minInterval, maxInterval);
            }
        }

        void OnDisable()
        {
            if (targetLight != null)
                targetLight.intensity = baseIntensity;
        }
    }
}
