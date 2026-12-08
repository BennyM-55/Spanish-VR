using UnityEngine;
using UnityEngine.EventSystems;
using SpanishCafe;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MouseLock : MonoBehaviour
{
    private bool canLock = true;
    private bool wasBlocked;
    private int resumeFrame = -1;
    private CafeDialogueUI dialogueUI;

    void Start()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLInput.stickyCursorLock = false;
#endif
        dialogueUI = CafeDialogueUI.Instance;
        UnlockMouse();
    }

    private bool Blocked
    {
        get
        {
            if (dialogueUI == null) dialogueUI = CafeDialogueUI.Instance;
            return !canLock || Time.timeScale == 0f ||
                (dialogueUI != null && dialogueUI.IsOpen);
        }
    }

    void Update()
    {
        if (resumeFrame == Time.frameCount) return;
        if (Blocked || wasBlocked)
        {
            UnlockMouse();
            return;
        }

#if ENABLE_INPUT_SYSTEM
        bool escape = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        bool escape = Input.GetKeyDown(KeyCode.Escape);
        bool click = Input.GetMouseButtonDown(0);
#else
        bool escape = false;
        bool click = false;
#endif
        if (escape)
            UnlockMouse();
        else if (click && (EventSystem.current == null ||
                 !EventSystem.current.IsPointerOverGameObject()))
            LockMouse();
    }

    void LateUpdate()
    {
        bool blocked = Blocked;
        if (blocked || wasBlocked)
            UnlockMouse();
        wasBlocked = blocked;
    }

    public void LockMouse()
    {
        if (Blocked || wasBlocked) return;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockMouse()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void DisableMouseLock()
    {
        canLock = false;
        UnlockMouse();
    }

    public void ResumeAndLockMouse()
    {
        canLock = true;
        if (Blocked) return;
        wasBlocked = false;
        resumeFrame = Time.frameCount;
        LockMouse();
    }

    public void EnableMouseLock()
    {
        canLock = true;
    }
}
