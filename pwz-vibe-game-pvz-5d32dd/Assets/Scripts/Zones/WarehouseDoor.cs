using UnityEngine;

namespace PvzPrototype
{
    public class WarehouseDoor : InteractableZone
    {
        public enum DoorState
        {
            Closed,
            Open,
            Locked
        }

        [SerializeField] DoorState state = DoorState.Closed;
        [SerializeField] Transform doorVisual;
        [SerializeField] OrderCounter counter;
        [SerializeField] HidingSpot hidingSpot;

        public Transform DoorVisual
        {
            get => doorVisual;
            set => doorVisual = value;
        }

        public OrderCounter Counter
        {
            get => counter;
            set => counter = value;
        }

        public HidingSpot HidingSpot
        {
            get => hidingSpot;
            set => hidingSpot = value;
        }

        public DoorState State => state;

        public override string Prompt
        {
            get
            {
                switch (state)
                {
                    case DoorState.Closed:
                        return "E — открыть дверь | L — запереть";
                    case DoorState.Open:
                        return "E — закрыть дверь | L — запереть";
                    case DoorState.Locked:
                        return hidingSpot != null
                            ? "E — спрятаться | L — открыть замок"
                            : "E — открыть замок";
                    default:
                        return "E — взаимодействовать";
                }
            }
        }

        public override void Interact()
        {
            switch (state)
            {
                case DoorState.Closed:
                    state = DoorState.Open;
                    break;
                case DoorState.Open:
                    state = DoorState.Closed;
                    break;
                case DoorState.Locked:
                    if (hidingSpot != null)
                    {
                        hidingSpot.Interact();
                        return;
                    }
                    state = DoorState.Closed;
                    break;
            }

            ApplyState();
        }

        public void Lock()
        {
            if (state == DoorState.Locked)
                return;

            state = DoorState.Locked;
            ApplyState();

            if (counter != null)
                counter.Refuse();
        }

        public void Unlock()
        {
            if (state != DoorState.Locked)
                return;

            state = DoorState.Closed;
            ApplyState();
        }

        void ApplyState()
        {
            bool isOpen = state == DoorState.Open;

            if (doorVisual != null)
                doorVisual.localRotation = isOpen
                    ? Quaternion.Euler(0f, 90f, 0f)
                    : Quaternion.identity;

            Collider doorCollider = GetComponent<Collider>();
            if (doorCollider != null)
                doorCollider.enabled = !isOpen;
        }
    }
}
