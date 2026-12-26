using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonInteraction : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;
    [SerializeField] private float interactionDistance = 4.25f;

    private OvenInteractable currentOven;
    private GUIStyle reticleStyle;
    private GUIStyle promptStyle;

    private void Awake()
    {
        if (viewCamera == null)
            viewCamera = GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        currentOven = null;
        if (viewCamera == null || Cursor.lockState != CursorLockMode.Locked)
            return;

        Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            currentOven = hit.collider.GetComponentInParent<OvenInteractable>();

        Keyboard keyboard = Keyboard.current;
        if (currentOven == null || keyboard == null)
            return;

        if (keyboard.eKey.wasPressedThisFrame)
            currentOven.ToggleDoor();
        else if (keyboard.qKey.wasPressedThisFrame)
            currentOven.TogglePower();
    }

    private void OnGUI()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (reticleStyle == null)
        {
            reticleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 20
            };
        }
        GUI.Label(new Rect(Screen.width / 2f - 10f, Screen.height / 2f - 12f, 20f, 24f), "+", reticleStyle);

        if (currentOven == null)
            return;

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 14,
                wordWrap = true
            };
        }

        Rect promptBox = new Rect(Screen.width / 2f - 170f, Screen.height - 112f, 340f, 96f);
        GUI.Box(promptBox, GUIContent.none);
        GUI.Label(new Rect(promptBox.x + 8f, promptBox.y + 4f, promptBox.width - 16f, promptBox.height - 8f),
            currentOven.InteractionPrompt, promptStyle);
    }
}