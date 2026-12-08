using UnityEngine;

namespace SpanishCafe
{
    public class MateoQuestIndicator : MonoBehaviour
    {
        [Header("Assign in the Inspector")]
        public GameObject exclamationCanvas;
        public Transform player;
        public Camera playerCamera;

        [Header("Animation")]
        public float floatSpeed = 2f;
        public float floatHeight = 0.15f;

        private CafeConversationStarter mateo;
        private CafeDialogueUI dialogue;
        private Vector3 originalLocalPosition;
        private bool showing;
        private bool reachedMateo;
        private bool lupitaCompleted;

        void Start()
        {
            mateo = GetComponent<CafeConversationStarter>();
            dialogue = CafeDialogueUI.Instance;
            if (playerCamera == null) playerCamera = Camera.main;
            if (player == null && mateo != null) player = mateo.player;
            if (exclamationCanvas == null)
            {
                Debug.LogWarning("MateoQuestIndicator: Assign Exclamation Canvas on Mateo.", this);
                enabled = false;
                return;
            }
            originalLocalPosition = exclamationCanvas.transform.localPosition;
            SetVisible(false);
            dialogue.LessonCompleted += OnLessonCompleted;
        }

        void OnDestroy()
        {
            if (dialogue != null) dialogue.LessonCompleted -= OnLessonCompleted;
        }

        void OnLessonCompleted(int lesson)
        {
            if (lesson == 1 && !reachedMateo) lupitaCompleted = true;
        }

        void Update()
        {
            if (dialogue == null) return;
            if (dialogue.IsOpen && dialogue.ActiveLesson == 2)
                reachedMateo = true;

            bool visible = lupitaCompleted && !reachedMateo && !dialogue.IsOpen;
            if (visible != showing) SetVisible(visible);
        }

        void LateUpdate()
        {
            if (!showing || exclamationCanvas == null) return;
            Transform icon = exclamationCanvas.transform;
            icon.localPosition = originalLocalPosition + Vector3.up *
                (Mathf.Sin(Time.time * floatSpeed) * floatHeight);
            if (playerCamera == null) playerCamera = Camera.main;
            if (playerCamera != null) icon.rotation = playerCamera.transform.rotation;
        }

        void SetVisible(bool visible)
        {
            showing = visible;
            if (exclamationCanvas != null) exclamationCanvas.SetActive(visible);
        }
    }
}
