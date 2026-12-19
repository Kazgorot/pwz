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

        public Transform DoorVisual
        {
            get => doorVisual;
            set => doorVisual = value;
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
                        return "E — открыть замок";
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
                    state = DoorState.Closed;
                    break;
            }

            ApplyState();
        }

        public void Lock()
        {
            state = DoorState.Locked;
            ApplyState();
        }

        void ApplyState()
        {
            if (doorVisual != null)
                doorVisual.localRotation = state == DoorState.Open
                    ? Quaternion.Euler(0f, 90f, 0f)
                    : Quaternion.identity;
        }
    }
}
