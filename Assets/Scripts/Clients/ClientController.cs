using UnityEngine;

namespace PvzPrototype
{
    public class ClientController : MonoBehaviour
    {
        public enum ClientState
        {
            Approaching,
            Waiting,
            Inspecting,
            TryingOn,
            Leaving,
            Attacking
        }

        [SerializeField] Transform counterPoint;
        [SerializeField] Transform exitPoint;
        [SerializeField] float moveSpeed = 2f;
        [SerializeField] float waitDuration = 8f;
        [SerializeField] bool isAnomaly;

        ClientState state = ClientState.Approaching;
        float waitTimer;

        public ClientState State => state;

        public bool IsAnomaly
        {
            get => isAnomaly;
            set => isAnomaly = value;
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

        void Update()
        {
            switch (state)
            {
                case ClientState.Approaching:
                    if (MoveTowards(counterPoint))
                        state = ClientState.Waiting;
                    break;
                case ClientState.Waiting:
                case ClientState.Inspecting:
                case ClientState.TryingOn:
                    waitTimer += Time.deltaTime;
                    if (waitTimer >= waitDuration)
                        state = ClientState.Leaving;
                    break;
                case ClientState.Leaving:
                    if (MoveTowards(exitPoint))
                        Destroy(gameObject);
                    break;
                case ClientState.Attacking:
                    break;
            }
        }

        public void OpenPackage()
        {
            if (state == ClientState.Waiting)
            {
                state = ClientState.Inspecting;
                waitTimer = 0f;
            }
        }

        public void TryOn()
        {
            if (state == ClientState.Inspecting)
            {
                state = ClientState.TryingOn;
                waitTimer = 0f;
            }
        }

        public void Issue()
        {
            if (state == ClientState.Inspecting || state == ClientState.TryingOn)
                state = ClientState.Leaving;
        }

        public void Refuse()
        {
            if (state != ClientState.Attacking)
                state = ClientState.Leaving;
        }

        public void Attack()
        {
            state = ClientState.Attacking;
        }

        bool MoveTowards(Transform target)
        {
            if (target == null)
                return true;

            Vector3 direction = target.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.04f)
                return true;

            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
            return false;
        }
    }
}
