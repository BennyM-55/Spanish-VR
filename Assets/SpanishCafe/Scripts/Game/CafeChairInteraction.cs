using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SpanishCafe
{
    [DisallowMultipleComponent]
    public class CafeChairInteraction : MonoBehaviour
    {
        public Transform player;
        public Transform seatPoint;
        public Transform standPoint;
        public Animator playerAnimator;
        public float interactionDistance = 2f;
        public string sittingParameter = "IsSitting";
        [TextArea] public string sitPrompt = "Presiona F para sentarte";

        private MonoBehaviour movementScript;
        private CharacterController characterController;
        private bool wasMovementEnabled;
        private bool wasControllerEnabled;
        private bool sitting;
        private Vector3 previousPosition;
        private Quaternion previousRotation;
        private CafeDialogueUI ui;

        void Start()
        {
            ui = CafeDialogueUI.Instance;

            if (player == null)
            {
                foreach (var component in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                {
                    if (component.GetType().Name == "BoZoPlayerMovement")
                    {
                        player = component.transform;
                        break;
                    }
                }
                if (player == null)
                {
                    var tagged = GameObject.FindWithTag("Player");
                    if (tagged != null) player = tagged.transform;
                }
            }

            if (player == null) return;
            characterController = player.GetComponent<CharacterController>();
            if (playerAnimator == null) playerAnimator = player.GetComponentInChildren<Animator>();
            foreach (var component in player.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (component.GetType().Name == "BoZoPlayerMovement")
                {
                    movementScript = component;
                    break;
                }
            }
        }

        void OnDestroy()
        {
            if (ui == null) ui = CafeDialogueUI.Instance;
            if (ui != null) ui.ShowPrompt(this, null);
        }

        void Update()
        {
            if (player == null || seatPoint == null)
            {
                HidePrompt();
                return;
            }

            if (ui == null) ui = CafeDialogueUI.Instance;
            bool dialogueOpen = ui != null && ui.IsOpen;

            Vector3 delta = player.position - seatPoint.position;
            delta.y = 0;
            bool near = delta.magnitude <= interactionDistance;

            if (!sitting && !dialogueOpen && near) ShowSitPrompt();
            else HidePrompt();

            if (!SitKeyPressed() || dialogueOpen) return;

            if (sitting)
            {
                Stand();
                return;
            }

            if (near) Sit();
        }

        void ShowSitPrompt()
        {
            if (ui == null) return;
            ui.ShowPrompt(this, sitPrompt);
        }

        void HidePrompt()
        {
            if (ui == null) return;
            ui.ShowPrompt(this, null);
        }

        void Sit()
        {
            previousPosition = player.position;
            previousRotation = player.rotation;
            wasMovementEnabled = movementScript != null && movementScript.enabled;
            wasControllerEnabled = characterController != null && characterController.enabled;

            if (movementScript != null) movementScript.enabled = false;
            if (characterController != null) characterController.enabled = false;

            player.SetPositionAndRotation(seatPoint.position, seatPoint.rotation);
            SetSittingAnimation(true);
            sitting = true;
            HidePrompt();
        }

        void Stand()
        {
            SetSittingAnimation(false);
            player.SetPositionAndRotation(
                standPoint != null ? standPoint.position : previousPosition,
                standPoint != null ? standPoint.rotation : previousRotation
            );
            if (characterController != null) characterController.enabled = wasControllerEnabled;
            if (movementScript != null) movementScript.enabled = wasMovementEnabled;
            sitting = false;
        }

        void SetSittingAnimation(bool value)
        {
            if (playerAnimator == null || playerAnimator.runtimeAnimatorController == null) return;
            foreach (var parameter in playerAnimator.parameters)
            {
                if (parameter.name == sittingParameter && parameter.type == AnimatorControllerParameterType.Bool)
                {
                    playerAnimator.SetBool(sittingParameter, value);
                    return;
                }
            }
        }

        static bool SitKeyPressed()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.F);
#else
            return false;
#endif
        }
    }
}
