using UnityEngine;

namespace PvzPrototype
{
    public class OrderCounter : InteractableZone
    {
        public enum CounterState
        {
            Waiting,
            Inspecting,
            TryingOn,
            Issued,
            Refused
        }

        [SerializeField] CounterState state = CounterState.Waiting;
        [SerializeField] bool clothingOrder = true;
        [SerializeField] ClientController client;
        [SerializeField] ClientController[] clients;
        [SerializeField] ShiftManager shiftManager;

        int clientIndex;

        public CounterState State => state;

        public ClientController Client
        {
            get => client;
            set => client = value;
        }

        public ShiftManager Shift
        {
            get => shiftManager;
            set => shiftManager = value;
        }

        public ClientController[] Clients
        {
            get => clients;
            set => clients = value;
        }

        void Start()
        {
            if (clients != null && clients.Length > 0)
            {
                clientIndex = 0;
                client = clients[0];
            }
        }

        void NextClient()
        {
            if (clients == null || clients.Length == 0)
                return;

            clientIndex = (clientIndex + 1) % clients.Length;
            client = clients[clientIndex];
        }

        public override string Prompt
        {
            get
            {
                switch (state)
                {
                    case CounterState.Waiting:
                        return "E — открыть посылку | R — отказать";
                    case CounterState.Inspecting:
                        return clothingOrder
                            ? "E — предложить примерку | R — отказать"
                            : "E — выдать заказ | R — отказать";
                    case CounterState.TryingOn:
                        return "E — выдать заказ | R — отказать";
                    case CounterState.Issued:
                    case CounterState.Refused:
                        return "E — принять следующего клиента";
                    default:
                        return "E — взаимодействовать";
                }
            }
        }

        public override void Interact()
        {
            switch (state)
            {
                case CounterState.Waiting:
                    state = CounterState.Inspecting;
                    if (client != null)
                        client.OpenPackage();
                    break;
                case CounterState.Inspecting:
                    if (clothingOrder)
                    {
                        state = CounterState.TryingOn;
                        if (client != null)
                            client.TryOn();
                    }
                    else
                    {
                        IssueToClient();
                    }
                    break;
                case CounterState.TryingOn:
                    IssueToClient();
                    break;
                case CounterState.Issued:
                case CounterState.Refused:
                    state = CounterState.Waiting;
                    NextClient();
                    break;
            }
        }

        void IssueToClient()
        {
            state = CounterState.Issued;
            if (client == null)
                return;

            client.Issue();
            if (client.IsAnomaly && shiftManager != null)
                shiftManager.RegisterWrongOrder();
        }

        public void Refuse()
        {
            if (state == CounterState.Refused)
                return;

            state = CounterState.Refused;
            if (client == null)
                return;

            client.Refuse();
            if (!client.IsAnomaly && shiftManager != null)
                shiftManager.RegisterWrongOrder();
        }
    }
}
