using UnityEngine;

namespace PvzPrototype
{
    public class MonsterDoorController : MonoBehaviour
    {
        [SerializeField] WarehouseDoor door;
        [SerializeField] ShiftManager shiftManager;
        [SerializeField] HidingSpot hidingSpot;
        [SerializeField] AudioSource footstepsSource;
        [SerializeField] AudioClip jumpscareClip;
        [SerializeField] Transform player;
        [SerializeField] float triggerDistance = 4f;
        [SerializeField] float approachDuration = 5f;

        float timer;
        bool attackStarted;
        bool resolved;

        public WarehouseDoor Door
        {
            get => door;
            set => door = value;
        }

        public ShiftManager Shift
        {
            get => shiftManager;
            set => shiftManager = value;
        }

        public HidingSpot HidingSpot
        {
            get => hidingSpot;
            set => hidingSpot = value;
        }

        public AudioSource FootstepsSource
        {
            get => footstepsSource;
            set => footstepsSource = value;
        }

        public AudioClip JumpscareClip
        {
            get => jumpscareClip;
            set => jumpscareClip = value;
        }

        public Transform Player
        {
            get => player;
            set => player = value;
        }

        void Update()
        {
            if (resolved || shiftManager == null || door == null)
                return;

            if (!attackStarted)
            {
                if (player != null && Vector3.Distance(player.position, door.transform.position) <= triggerDistance)
                    StartAttack();
                return;
            }

            timer += Time.deltaTime;
            if (timer < approachDuration)
                return;

            bool safe = door.State == WarehouseDoor.DoorState.Locked &&
                (hidingSpot == null || hidingSpot.IsHiding);
            if (safe)
            {
                resolved = true;
                if (footstepsSource != null)
                    footstepsSource.Stop();
                return;
            }

            if (jumpscareClip != null && footstepsSource != null)
                footstepsSource.PlayOneShot(jumpscareClip);

            shiftManager.Lose();
            resolved = true;
        }

        public void StartAttack()
        {
            if (attackStarted || resolved)
                return;

            attackStarted = true;
            timer = 0f;
            if (footstepsSource != null)
                footstepsSource.Play();
        }
    }
}
