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

        public CounterState State => state;

        public ClientController Client
        {
            get => client;
            set => client = value;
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
                        state = CounterState.Issued;
                        if (client != null)
                            client.Issue();
                    }
                    break;
                case CounterState.TryingOn:
                    state = CounterState.Issued;
                    if (client != null)
                        client.Issue();
                    break;
                case CounterState.Issued:
                case CounterState.Refused:
                    state = CounterState.Waiting;
                    break;
            }
        }

        public void Refuse()
        {
            state = CounterState.Refused;
            if (client != null)
                client.Refuse();
        }
    }
}
