using UnityEngine;

namespace PvzPrototype
{
    public class AnomalyController : MonoBehaviour
    {
        public enum AnomalyKind
        {
            NotBlinking,
            Mirror,
            TooClose,
            NoReaction,
            ForeignVoice,
            KnowsName,
            AskToHide,
            AskToRefuse,
            KnockingOutside,
            DisappearsInLight,
            AppearsInDark,
            NoScareReaction,
            WetClothes,
            DryClothes,
            ForeignUniform,
            LongSleeves,
            Hood,
            DifferentClothesOnCamera,
            DoesNotGetWet,
            PackageWithoutRequest,
            Mask,
            ChangingFace,
            WrongProportions,
            DifferentShadow,
            NoReflection,
            DelayedReflection,
            ShadowWrongDirection,
            TwoShadows,
            SecondFigure,
            FigureOnlyOnCamera,
            ClientOnlyOnCamera,
            ClientWithoutCamera,
            ChangesPose,
            FollowsClient,
            FigureOnParking,
            ClientBehindPlayer,
            ClientVoiceAtDoor,
            PlayerVoiceAtDoor,
            PreviousEmployeeVoice,
            FootstepsWithoutClient,
            ScannerSoundWithoutPackage,
            DoorOpensInside,
            LockOpensItself,
            FigureBehindShelf,
            VoiceFromPackage,
            DisappearsOnIssue,
            TwoIdenticalClients,
            Echo,
            Phantom,
            FinalClient
        }

        [SerializeField] ClientController client;
        [SerializeField] AnomalyKind kind = AnomalyKind.NotBlinking;
        [SerializeField] float applyDelay = 5f;
        [SerializeField] GameObject secondFigure;
        [SerializeField] GameObject duplicateClient;
        [SerializeField] Light roomLight;
        [SerializeField] float roomLightIntensity = 1f;
        [SerializeField] AudioSource footstepsSource;
        [SerializeField] AudioClip jumpscareClip;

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

        public GameObject DuplicateClient
        {
            get => duplicateClient;
            set => duplicateClient = value;
        }

        public Light RoomLight
        {
            get => roomLight;
            set => roomLight = value;
        }

        public float RoomLightIntensity
        {
            get => roomLightIntensity;
            set => roomLightIntensity = value;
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
                case AnomalyKind.NotBlinking:
                    FreezeClient(true);
                    break;
                case AnomalyKind.Mirror:
                    RotateClient(180f);
                    break;
                case AnomalyKind.TooClose:
                    MoveClient(new Vector3(-4f, 1f, 1.5f));
                    break;
                case AnomalyKind.NoReaction:
                    FreezeClient(true);
                    break;
                case AnomalyKind.ForeignVoice:
                    PlayJumpscare();
                    break;
                case AnomalyKind.KnowsName:
                    PlayFootsteps();
                    break;
                case AnomalyKind.AskToHide:
                    MoveClient(new Vector3(10f, 1f, 2f));
                    break;
                case AnomalyKind.AskToRefuse:
                    RefuseClient();
                    break;
                case AnomalyKind.KnockingOutside:
                    PlayFootsteps();
                    break;
                case AnomalyKind.DisappearsInLight:
                    HideClient();
                    break;
                case AnomalyKind.AppearsInDark:
                    ShowClient(); ToggleLights(false);
                    break;
                case AnomalyKind.NoScareReaction:
                    FreezeClient(true); PlayJumpscare();
                    break;
                case AnomalyKind.WetClothes:
                    ChangeClientColor(new Color(0.1f, 0.2f, 0.3f));
                    break;
                case AnomalyKind.DryClothes:
                    ChangeClientColor(Color.white);
                    break;
                case AnomalyKind.ForeignUniform:
                    ChangeClientColor(new Color(0.2f, 0.3f, 0.1f));
                    break;
                case AnomalyKind.LongSleeves:
                    ScaleClient(1.5f);
                    break;
                case AnomalyKind.Hood:
                    ChangeClientColor(Color.black);
                    break;
                case AnomalyKind.DifferentClothesOnCamera:
                    ChangeClientColor(new Color(0.5f, 0.1f, 0.1f));
                    break;
                case AnomalyKind.DoesNotGetWet:
                    ChangeClientColor(Color.white);
                    break;
                case AnomalyKind.PackageWithoutRequest:
                    OpenPackage();
                    break;
                case AnomalyKind.Mask:
                    ChangeClientColor(Color.black);
                    break;
                case AnomalyKind.ChangingFace:
                    ChangeClientColor(new Color(0.5f, 0.5f, 0.5f));
                    break;
                case AnomalyKind.WrongProportions:
                    ScaleClient(1.8f);
                    break;
                case AnomalyKind.DifferentShadow:
                    MoveSecondFigure(new Vector3(-6f, 1f, 0f));
                    break;
                case AnomalyKind.NoReflection:
                    HideClient();
                    break;
                case AnomalyKind.DelayedReflection:
                    MoveClient(new Vector3(-4f, 1f, 1.5f));
                    break;
                case AnomalyKind.ShadowWrongDirection:
                    MoveSecondFigure(new Vector3(-6f, 1f, 2f));
                    break;
                case AnomalyKind.TwoShadows:
                    ShowDuplicate();
                    break;
                case AnomalyKind.SecondFigure:
                    ShowSecondFigure();
                    break;
                case AnomalyKind.FigureOnlyOnCamera:
                    MoveSecondFigure(new Vector3(8f, 1f, -3f));
                    break;
                case AnomalyKind.ClientOnlyOnCamera:
                    HideClient(); ShowSecondFigure();
                    break;
                case AnomalyKind.ClientWithoutCamera:
                    ShowClient();
                    break;
                case AnomalyKind.ChangesPose:
                    RotateClient(90f);
                    break;
                case AnomalyKind.FollowsClient:
                    MoveSecondFigure(new Vector3(-8f, 1f, 0f));
                    break;
                case AnomalyKind.FigureOnParking:
                    MoveSecondFigure(new Vector3(-8f, 1f, 3f));
                    break;
                case AnomalyKind.ClientBehindPlayer:
                    MoveClient(new Vector3(0f, 1f, 3f));
                    break;
                case AnomalyKind.ClientVoiceAtDoor:
                    PlayFootsteps();
                    break;
                case AnomalyKind.PlayerVoiceAtDoor:
                    PlayJumpscare();
                    break;
                case AnomalyKind.PreviousEmployeeVoice:
                    PlayFootsteps();
                    break;
                case AnomalyKind.FootstepsWithoutClient:
                    PlayFootsteps();
                    break;
                case AnomalyKind.ScannerSoundWithoutPackage:
                    PlayFootsteps();
                    break;
                case AnomalyKind.DoorOpensInside:
                    MoveSecondFigure(new Vector3(11f, 1.5f, 3f));
                    break;
                case AnomalyKind.LockOpensItself:
                    ShowSecondFigure();
                    break;
                case AnomalyKind.FigureBehindShelf:
                    MoveSecondFigure(new Vector3(8f, 1f, 0f));
                    break;
                case AnomalyKind.VoiceFromPackage:
                    PlayJumpscare();
                    break;
                case AnomalyKind.DisappearsOnIssue:
                    HideClient();
                    break;
                case AnomalyKind.TwoIdenticalClients:
                    ShowDuplicate();
                    break;
                case AnomalyKind.Echo:
                    OpenPackage();
                    break;
                case AnomalyKind.Phantom:
                    HideClient(); ToggleLights(false);
                    break;
                case AnomalyKind.FinalClient:
                    ShowSecondFigure(); ChangeClientColor(Color.black); PlayJumpscare();
                    break;
            }
        }

        void OpenPackage()
        {
            if (client != null)
                client.OpenPackage();
        }

        void RefuseClient()
        {
            if (client != null)
                client.Refuse();
        }

        void FreezeClient(bool freeze)
        {
            if (client != null)
                client.enabled = !freeze;
        }

        void HideClient()
        {
            if (client != null)
                client.gameObject.SetActive(false);
        }

        void ShowClient()
        {
            if (client != null)
                client.gameObject.SetActive(true);
        }

        void ChangeClientColor(Color color)
        {
            if (client == null)
                return;

            Renderer clientRenderer = client.GetComponent<Renderer>();
            if (clientRenderer != null)
                clientRenderer.material.color = color;
        }

        void MoveClient(Vector3 position)
        {
            if (client != null)
                client.transform.position = position;
        }

        void RotateClient(float y)
        {
            if (client != null)
                client.transform.rotation = Quaternion.Euler(0f, y, 0f);
        }

        void ScaleClient(float scale)
        {
            if (client != null)
                client.transform.localScale = Vector3.one * scale;
        }

        void ShowSecondFigure()
        {
            if (secondFigure != null)
                secondFigure.SetActive(true);
        }

        void MoveSecondFigure(Vector3 position)
        {
            if (secondFigure == null)
                return;

            secondFigure.transform.position = position;
            secondFigure.SetActive(true);
        }

        void ShowDuplicate()
        {
            if (duplicateClient != null)
                duplicateClient.SetActive(true);
        }

        void ToggleLights(bool on)
        {
            if (roomLight != null)
                roomLight.intensity = on ? roomLightIntensity : 0f;
        }

        void PlayFootsteps()
        {
            if (footstepsSource != null)
                footstepsSource.Play();
        }

        void PlayJumpscare()
        {
            if (jumpscareClip != null && footstepsSource != null)
                footstepsSource.PlayOneShot(jumpscareClip);
        }
    }
}
