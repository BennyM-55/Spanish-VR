using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SpanishCafe
{
    [DisallowMultipleComponent]
    public class CafeTutorialPopups : MonoBehaviour
    {
        [Header("References")]
        public Transform player;
        public MouseLock mouseLock;

        [Header("Tutorial Images")]
        public Sprite tutorial1Image;
        public Sprite tutorial2Image;

        [Header("Tutorial Text")]
        [TextArea] public string tutorial1Text = "Go to Lupita at the counter and press E to talk to her.";
        [TextArea] public string tutorial2Text = "Now go to Mateo at the table. Press F to sit down in the chair, then press E to talk to Mateo.";

        [Header("Settings")]
        public float firstMoveDistance = 0.35f;
        [Range(0.35f, 1f)] public float popupScale = 0.65f;
        public bool rememberAcrossRuns = true;
        public string tutorial1Key = "SpanishCafe_Tutorial1_Shown";
        public string tutorial2Key = "SpanishCafe_Tutorial2_Shown";

        private CafeDialogueUI dialogueUI;
        private Vector3 startPosition;
        private bool tutorial1Shown;
        private bool tutorial2Shown;
        private bool popupOpen;
        private bool wasDialogueOpen;

        private Canvas canvas;
        private GameObject overlay;
        private GameObject popup;
        private Image screenshotImage;
        private TMP_Text bodyText;
        private TMP_Text titleText;
        private Button closeButton;
        private Behaviour movementScript;
        private bool movementWasEnabled;

        void Start()
        {
            dialogueUI = CafeDialogueUI.Instance;
            if (mouseLock == null) mouseLock = FindAnyObjectByType<MouseLock>();
            if (player == null) player = FindPlayer();
            if (player != null) startPosition = player.position;

            if (rememberAcrossRuns)
            {
                tutorial1Shown = PlayerPrefs.GetInt(tutorial1Key, 0) == 1;
                tutorial2Shown = PlayerPrefs.GetInt(tutorial2Key, 0) == 1;
            }

            BuildUI();
            HidePopup();
            wasDialogueOpen = dialogueUI != null && dialogueUI.IsOpen;
        }

        void Update()
        {
            if (popup != null) popup.transform.localScale = Vector3.one * popupScale;
            if (dialogueUI == null) dialogueUI = CafeDialogueUI.Instance;
            if (player == null) player = FindPlayer();

            bool open = dialogueUI != null && dialogueUI.IsOpen;

            if (!popupOpen)
            {
                if (!tutorial1Shown && !open && Time.timeScale > 0f && FirstMovementDetected())
                    ShowTutorial1();
                else if (!tutorial2Shown && wasDialogueOpen && !open && LupitaStageComplete())
                    ShowTutorial2();
            }

            if (popupOpen)
            {
#if ENABLE_INPUT_SYSTEM
                bool closePressed = UnityEngine.InputSystem.Keyboard.current != null &&
                    (UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame ||
                     UnityEngine.InputSystem.Keyboard.current.enterKey.wasPressedThisFrame ||
                     UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame);
#elif ENABLE_LEGACY_INPUT_MANAGER
                bool closePressed = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space);
#else
                bool closePressed = false;
#endif
                if (closePressed) ClosePopup();
            }

            wasDialogueOpen = open;
        }

        bool FirstMovementDetected()
        {
#if ENABLE_INPUT_SYSTEM
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && (keyboard.wKey.isPressed || keyboard.aKey.isPressed ||
                keyboard.sKey.isPressed || keyboard.dKey.isPressed ||
                keyboard.upArrowKey.isPressed || keyboard.downArrowKey.isPressed ||
                keyboard.leftArrowKey.isPressed || keyboard.rightArrowKey.isPressed)) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) ||
                Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) ||
                Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow)) return true;
#endif
            if (player == null) return false;
            Vector3 delta = player.position - startPosition;
            delta.y = 0f;
            return delta.magnitude >= firstMoveDistance;
        }

        bool LupitaStageComplete()
        {
            CafeContent.EnsureLoaded();

            if (CafeFlow.HasMenu)
            {
                int unit = Mathf.Max(1, CafeFlow.Unit);
                var lupita = CafeFlow.Find(unit, 1);
                var mateo = CafeFlow.Find(unit, 2);
                bool lupitaDone = lupita != null && CafeProgress.Finished(lupita.ProgressKey);
                bool mateoDone = mateo != null && CafeProgress.Finished(mateo.ProgressKey);
                return lupitaDone && !mateoDone;
            }

            foreach (var level in CafeContent.Levels)
            {
                if (level.lesson != 1) continue;
                if (!CafeProgress.Finished(level.ProgressKey)) continue;
                var mateo = CafeFlow.Find(level.unit, 2);
                if (mateo != null && !CafeProgress.Finished(mateo.ProgressKey))
                    return true;
            }
            return false;
        }

        void ShowTutorial1()
        {
            tutorial1Shown = true;
            SaveFlag(tutorial1Key);
            ShowPopup("Where to go first", tutorial1Image, tutorial1Text);
        }

        void ShowTutorial2()
        {
            tutorial2Shown = true;
            SaveFlag(tutorial2Key);
            ShowPopup("Next step", tutorial2Image, tutorial2Text);
        }

        void SaveFlag(string key)
        {
            if (!rememberAcrossRuns) return;
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
        }

        void BuildUI()
        {
            if (canvas != null) return;

            var canvasGo = new GameObject("Cafe Tutorial Canvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            overlay = new GameObject("Overlay");
            overlay.transform.SetParent(canvas.transform, false);
            var overlayRect = overlay.AddComponent<RectTransform>();
            overlayRect.anchorMin = Vector2.zero;
            overlayRect.anchorMax = Vector2.one;
            overlayRect.offsetMin = Vector2.zero;
            overlayRect.offsetMax = Vector2.zero;
            var overlayImage = overlay.AddComponent<Image>();
            overlayImage.color = new Color(0f, 0f, 0f, 0.75f);

            popup = new GameObject("Popup");
            popup.transform.SetParent(overlay.transform, false);
            var popupRect = popup.AddComponent<RectTransform>();
            popupRect.anchorMin = new Vector2(0.5f, 0.5f);
            popupRect.anchorMax = new Vector2(0.5f, 0.5f);
            popupRect.sizeDelta = new Vector2(760f, 620f);
            popupRect.anchoredPosition = Vector2.zero;
            popupRect.localScale = Vector3.one * popupScale;
            var popupImage = popup.AddComponent<Image>();
            popupImage.color = new Color(0.12f, 0.12f, 0.12f, 0.98f);

            CreateTitle(popup.transform);
            CreateScreenshot(popup.transform);
            CreateBodyText(popup.transform);
            CreateCloseButton(popup.transform);
        }

        void CreateTitle(Transform parent)
        {
            var go = new GameObject("Title");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(680f, 60f);
            rect.anchoredPosition = new Vector2(0f, -20f);

            titleText = go.AddComponent<TextMeshProUGUI>();
            titleText.fontSize = 28f;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.white;
            titleText.text = "What to do";
        }

        void CreateScreenshot(Transform parent)
        {
            var go = new GameObject("Screenshot");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(680f, 360f);
            rect.anchoredPosition = new Vector2(0f, -90f);

            screenshotImage = go.AddComponent<Image>();
            screenshotImage.preserveAspect = true;
            screenshotImage.color = Color.white;
        }

        void CreateBodyText(Transform parent)
        {
            var go = new GameObject("BodyText");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(680f, 110f);
            rect.anchoredPosition = new Vector2(0f, 82f);

            bodyText = go.AddComponent<TextMeshProUGUI>();
            bodyText.fontSize = 24f;
            bodyText.alignment = TextAlignmentOptions.Center;
            bodyText.enableWordWrapping = true;
            bodyText.color = Color.white;
        }

        void CreateCloseButton(Transform parent)
        {
            var go = new GameObject("CloseButton");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(200f, 56f);
            rect.anchoredPosition = new Vector2(0f, 18f);

            var image = go.AddComponent<Image>();
            image.color = new Color(0.86f, 0.47f, 0.31f, 1f);
            closeButton = go.AddComponent<Button>();
            closeButton.targetGraphic = image;
            closeButton.onClick.AddListener(ClosePopup);
            var trigger = go.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            entry.callback.AddListener(data => {
                if (data is PointerEventData pointer && pointer.button == PointerEventData.InputButton.Left)
                    ClosePopup();
            });
            trigger.triggers.Add(entry);

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            var text = textGo.AddComponent<TextMeshProUGUI>();
            text.text = "Close";
            text.fontSize = 24f;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Center;
        }

        void ShowPopup(string title, Sprite screenshot, string message)
        {
            if (overlay == null) BuildUI();

            titleText.text = title;
            screenshotImage.sprite = screenshot;
            screenshotImage.enabled = screenshot != null;
            bodyText.text = message;

            overlay.SetActive(true);
            popupOpen = true;

            SetMovementEnabled(false);
            if (mouseLock == null) mouseLock = FindAnyObjectByType<MouseLock>();
            if (mouseLock != null) mouseLock.DisableMouseLock();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void HidePopup()
        {
            if (overlay != null) overlay.SetActive(false);
            popupOpen = false;
        }

        public void ClosePopup()
        {
            if (!popupOpen) return;
            HidePopup();
            SetMovementEnabled(true);
            if (mouseLock != null) mouseLock.ResumeAndLockMouse();
        }

        void SetMovementEnabled(bool enabled)
        {
            if (player == null) return;

            if (movementScript == null)
            {
                foreach (var component in player.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (component.GetType().Name == "BoZoPlayerMovement")
                    {
                        movementScript = component;
                        break;
                    }
                }
            }

            if (movementScript == null) return;

            if (!enabled)
            {
                movementWasEnabled = movementScript.enabled;
                movementScript.enabled = false;
            }
            else
            {
                movementScript.enabled = movementWasEnabled;
            }
        }

        Transform FindPlayer()
        {
            foreach (var script in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (script.GetType().Name == "BoZoPlayerMovement") return script.transform;

            var tagged = GameObject.FindWithTag("Player");
            if (tagged != null) return tagged.transform;

            var controller = FindAnyObjectByType<CharacterController>();
            if (controller != null) return controller.transform;

            return Camera.main != null ? Camera.main.transform : null;
        }

        [ContextMenu("Reset T1 Only")]
        public void ResetTutorial1()
        {
            tutorial1Shown = false;
            if (player != null) startPosition = player.position;
            PlayerPrefs.DeleteKey(tutorial1Key);
            PlayerPrefs.Save();
        }

        [ContextMenu("Reset Tutorial Progress")]
        public void ResetTutorialProgress()
        {
            tutorial1Shown = false;
            tutorial2Shown = false;
            if (rememberAcrossRuns)
            {
                PlayerPrefs.DeleteKey(tutorial1Key);
                PlayerPrefs.DeleteKey(tutorial2Key);
                PlayerPrefs.Save();
            }
        }
    }
}
