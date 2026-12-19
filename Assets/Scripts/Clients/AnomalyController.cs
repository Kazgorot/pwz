using UnityEngine;

namespace PvzPrototype
{
    public class AnomalyController : MonoBehaviour
    {
        public enum AnomalyKind
        {
            Mimic,
            Stalker,
            SecondFigure,
            WrongClothing,
            Phantom
        }

        [SerializeField] ClientController client;
        [SerializeField] AnomalyKind kind = AnomalyKind.Mimic;
        [SerializeField] float applyDelay = 5f;
        [SerializeField] GameObject secondFigure;

        float timer;

        public ClientController Client
        {
            get => client;
            set => client = value;
        }

        public AnomalyKind Kind
        {
            get => kind;
            set => kind = value;
        }

        public GameObject SecondFigure
        {
            get => secondFigure;
            set => secondFigure = value;
        }

        void Update()
        {
            if (client == null)
                return;

            timer += Time.deltaTime;
            if (timer >= applyDelay)
            {
                Apply();
                enabled = false;
            }
        }

        public void Apply()
        {
            if (client == null)
                return;

            switch (kind)
            {
                case AnomalyKind.Mimic:
                    client.OpenPackage();
                    break;
                case AnomalyKind.Stalker:
                    client.Attack();
                    break;
                case AnomalyKind.SecondFigure:
                    if (secondFigure != null)
                        secondFigure.SetActive(true);
                    break;
                case AnomalyKind.WrongClothing:
                    Renderer clientRenderer = client.GetComponent<Renderer>();
                    if (clientRenderer != null)
                        clientRenderer.material.color = new Color(0.25f, 0.05f, 0.05f);
                    break;
                case AnomalyKind.Phantom:
                    client.gameObject.SetActive(false);
                    break;
            }
        }
    }
}
