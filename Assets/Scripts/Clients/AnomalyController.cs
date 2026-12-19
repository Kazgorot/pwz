using UnityEngine;

namespace PvzPrototype
{
    public class AnomalyController : MonoBehaviour
    {
        public enum AnomalyKind
        {
            Mimic,
            Stalker
        }

        [SerializeField] ClientController client;
        [SerializeField] AnomalyKind kind = AnomalyKind.Mimic;
        [SerializeField] float applyDelay = 5f;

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
            }
        }
    }
}
