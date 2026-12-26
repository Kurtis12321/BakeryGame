using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(BoxCollider))]
public class OvenInteractable : MonoBehaviour
{
    [SerializeField] private float doorOpenAngle = 95f;
    [SerializeField] private float doorTurnSpeed = 180f;

    private Transform doorHinge;
    private Transform warmInterior;
    private Transform upperRack;
    private Transform lowerRack;
    private GameObject cavityPanel;
    private Renderer displayRenderer;
    private Renderer interiorRenderer;
    private MaterialPropertyBlock emissionProperties;
    private Vector3 warmInteriorClosedPosition;
    private Vector3 upperRackClosedPosition;
    private Vector3 lowerRackClosedPosition;
    private bool doorIsOpen;
    private bool isPowered;

    public bool DoorIsOpen => doorIsOpen;
    public bool IsPowered => isPowered;

    public string InteractionPrompt
    {
        get
        {
            string doorAction = doorIsOpen ? "Close oven door" : "Open oven door";
            string powerAction = doorIsOpen
                ? "Close the door to use controls"
                : $"Turn oven {(isPowered ? "off" : "on")}";
            return $"E  {doorAction}\nQ  {powerAction}\nOven: {(isPowered ? "On" : "Off")}";
        }
    }

    private void Reset()
    {
        ConfigureInteractionCollider();
    }

    private void Awake()
    {
        ConfigureInteractionCollider();
        CreateDoorHinge();

        warmInterior = transform.Find("Warm Oven Interior");
        upperRack = transform.Find("Upper Oven Rack");
        lowerRack = transform.Find("Lower Oven Rack");
        if (warmInterior != null)
        {
            warmInteriorClosedPosition = warmInterior.localPosition;
            interiorRenderer = warmInterior.GetComponent<Renderer>();
        }
        if (upperRack != null)
            upperRackClosedPosition = upperRack.localPosition;
        if (lowerRack != null)
            lowerRackClosedPosition = lowerRack.localPosition;

        Transform display = transform.Find("Amber Display");
        if (display != null)
            displayRenderer = display.GetComponent<Renderer>();

        emissionProperties = new MaterialPropertyBlock();
        cavityPanel = CreateCavityPanel();
        UpdateEmissiveVisuals();
    }

    private void Update()
    {
        if (doorHinge == null)
            return;

        Quaternion targetRotation = doorIsOpen
            ? Quaternion.Euler(0f, doorOpenAngle, 0f)
            : Quaternion.identity;
        doorHinge.localRotation = Quaternion.RotateTowards(
            doorHinge.localRotation,
            targetRotation,
            doorTurnSpeed * Time.deltaTime);
    }

    public void ToggleDoor()
    {
        doorIsOpen = !doorIsOpen;
        if (doorIsOpen)
            SetPower(false);

        if (cavityPanel != null)
            cavityPanel.SetActive(doorIsOpen);
        SetInteriorPosition(warmInterior, warmInteriorClosedPosition, doorIsOpen ? -0.56f : float.NaN);
        SetInteriorPosition(upperRack, upperRackClosedPosition, doorIsOpen ? -0.57f : float.NaN);
        SetInteriorPosition(lowerRack, lowerRackClosedPosition, doorIsOpen ? -0.57f : float.NaN);
    }

    public void TogglePower()
    {
        if (!doorIsOpen)
            SetPower(!isPowered);
    }

    private void ConfigureInteractionCollider()
    {
        BoxCollider interactionCollider = GetComponent<BoxCollider>();
        if (interactionCollider == null)
            return;

        interactionCollider.center = new Vector3(0f, 1.2f, 0f);
        interactionCollider.size = new Vector3(1.8f, 2.4f, 1.06f);
    }

    private void CreateDoorHinge()
    {
        doorHinge = new GameObject("Door Hinge").transform;
        doorHinge.SetParent(transform, false);
        doorHinge.localPosition = new Vector3(-0.79f, 1.14f, -0.57f);

        string[] doorParts =
        {
            "Door Bezel",
            "Dark Glass Window",
            "Lower Door Trim",
            "Handle Mount Left",
            "Handle Mount Right",
            "Door Handle"
        };

        foreach (string partName in doorParts)
        {
            Transform part = transform.Find(partName);
            if (part != null)
                part.SetParent(doorHinge, true);
        }
    }

    private GameObject CreateCavityPanel()
    {
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "Oven Cavity Back";
        panel.transform.SetParent(transform, false);
        panel.transform.localPosition = new Vector3(0f, 1.14f, -0.54f);
        panel.transform.localScale = new Vector3(1.22f, 1.28f, 0.02f);

        Collider panelCollider = panel.GetComponent<Collider>();
        if (panelCollider != null)
            panelCollider.enabled = false;

        Transform glass = transform.Find("Door Hinge/Dark Glass Window");
        if (glass != null)
            panel.GetComponent<Renderer>().sharedMaterial = glass.GetComponent<Renderer>().sharedMaterial;

        panel.SetActive(false);
        return panel;
    }

    private void SetPower(bool powered)
    {
        isPowered = powered;
        UpdateEmissiveVisuals();
    }

    private void UpdateEmissiveVisuals()
    {
        Color glow = isPowered ? new Color(2f, 0.42f, 0.06f) : Color.black;
        SetEmission(displayRenderer, glow);
        SetEmission(interiorRenderer, glow);
    }

    private void SetEmission(Renderer target, Color color)
    {
        Material material = target != null ? target.sharedMaterial : null;
        if (material == null || !material.HasProperty("_EmissionColor"))
            return;

        if (material.shader != null)
        {
            LocalKeyword emissionKeyword = new LocalKeyword(material.shader, "_EMISSION");
            if (emissionKeyword.isValid)
                material.EnableKeyword(emissionKeyword);
        }

        target.GetPropertyBlock(emissionProperties);
        emissionProperties.SetColor("_EmissionColor", color);
        target.SetPropertyBlock(emissionProperties);
    }

    private static void SetInteriorPosition(Transform part, Vector3 closedPosition, float openZ)
    {
        if (part == null)
            return;

        Vector3 position = closedPosition;
        if (!float.IsNaN(openZ))
            position.z = openZ;
        part.localPosition = position;
    }
}