using UnityEngine;

namespace PvzPrototype
{
    public class ClientSpawner : MonoBehaviour
    {
        [SerializeField] GameObject normalClientTemplate;
        [SerializeField] GameObject anomalyClientTemplate;
        [SerializeField] OrderCounter orderCounter;
        [SerializeField] Transform counterPoint;
        [SerializeField] Transform exitPoint;
        [SerializeField] Vector3 normalSpawnPosition = new Vector3(3f, 1f, 6f);
        [SerializeField] Vector3 anomalySpawnPosition = new Vector3(5f, 1f, 6f);
        [SerializeField] float minDelay = 20f;
        [SerializeField] float maxDelay = 40f;

        GameObject currentClient;
        bool waiting;
        float timer;
        bool nextIsAnomaly;

        public GameObject NormalClientTemplate
        {
            get => normalClientTemplate;
            set => normalClientTemplate = value;
        }

        public GameObject AnomalyClientTemplate
        {
            get => anomalyClientTemplate;
            set => anomalyClientTemplate = value;
        }

        public OrderCounter OrderCounter
        {
            get => orderCounter;
            set => orderCounter = value;
        }

        public Transform CounterPoint
        {
            get => counterPoint;
            set => counterPoint = value;
        }

        public Transform ExitPoint
        {
            get => exitPoint;
            set => exitPoint = value;
        }

        public Vector3 NormalSpawnPosition
        {
            get => normalSpawnPosition;
            set => normalSpawnPosition = value;
        }

        public Vector3 AnomalySpawnPosition
        {
            get => anomalySpawnPosition;
            set => anomalySpawnPosition = value;
        }

        void Start()
        {
            Spawn(false);
        }

        void Update()
        {
            if (currentClient != null)
                return;

            if (!waiting)
            {
                waiting = true;
                timer = Random.Range(minDelay, maxDelay);
                return;
            }

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                waiting = false;
                Spawn(nextIsAnomaly);
            }
        }

        void Spawn(bool isAnomaly)
        {
            GameObject template = isAnomaly ? anomalyClientTemplate : normalClientTemplate;
            if (template == null || orderCounter == null)
                return;

            Vector3 position = isAnomaly ? anomalySpawnPosition : normalSpawnPosition;
            GameObject instance = Instantiate(template, position, Quaternion.identity);
            instance.name = isAnomaly ? "Anomaly Client" : "Normal Client";
            instance.SetActive(true);

            ClientController controller = instance.GetComponent<ClientController>();
            if (controller == null)
                return;

            controller.CounterPoint = counterPoint;
            controller.ExitPoint = exitPoint;
            controller.IsAnomaly = isAnomaly;

            if (isAnomaly)
            {
                AnomalyController templateAnomaly = template.GetComponent<AnomalyController>();
                AnomalyController anomaly = instance.GetComponent<AnomalyController>();
                if (templateAnomaly != null && anomaly != null)
                {
                    anomaly.Client = controller;
                    anomaly.SecondFigure = templateAnomaly.SecondFigure;
                    anomaly.DuplicateClient = templateAnomaly.DuplicateClient;
                    anomaly.RoomLight = templateAnomaly.RoomLight;
                    anomaly.FootstepsSource = instance.GetComponent<AudioSource>();
                    anomaly.JumpscareClip = templateAnomaly.JumpscareClip;
                    anomaly.Kind = templateAnomaly.Kind;
                }
            }

            orderCounter.SetClient(controller);
            currentClient = instance;
            nextIsAnomaly = !isAnomaly;
        }
    }
}
