using UnityEngine;

namespace PvzPrototype
{
    public abstract class InteractableZone : MonoBehaviour, IInteractable
    {
        public abstract string Prompt { get; }
        public abstract void Interact();
    }
}
