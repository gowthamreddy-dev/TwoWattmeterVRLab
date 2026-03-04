using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Attach to each wire/terminal GameObject in the VR scene.
/// Handles grab-and-snap wire connection interactions for circuit wiring.
/// Compatible with XR Interaction Toolkit (Meta Quest, PC VR, etc.)
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
public class VRWireConnector : MonoBehaviour
{
    public enum WireType { W1_Current, W1_Voltage, W2_Current, W2_Voltage, LoadPhaseA, LoadPhaseB, LoadPhaseC, Supply }

    [Header("Wire Configuration")]
    public WireType wireType;
    public Transform snapTarget;            // The terminal socket to snap into
    public float snapDistance = 0.05f;      // Snap radius in meters
    public GameObject connectedVisual;      // Wire mesh shown when connected
    public GameObject disconnectedVisual;   // Wire mesh shown when floating

    [Header("Audio Feedback")]
    public AudioClip connectSound;
    public AudioClip disconnectSound;
    private AudioSource audioSource;

    [Header("Haptics")]
    public float hapticAmplitude = 0.5f;
    public float hapticDuration = 0.1f;

    private XRGrabInteractable grabInteractable;
    private TwoWattmeterSystem system;
    private bool isConnected = false;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        audioSource = GetComponent<AudioSource>();
        system = FindObjectOfType<TwoWattmeterSystem>();
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        grabInteractable.selectExited.AddListener(OnReleased);
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (snapTarget == null) return;

        float dist = Vector3.Distance(transform.position, snapTarget.position);

        if (dist <= snapDistance)
        {
            Connect(args.interactorObject as XRBaseInteractor);
        }
        else
        {
            // Return wire to original position if not near a terminal
            transform.position = originalPosition;
            transform.rotation = originalRotation;
        }
    }

    private void Connect(XRBaseInteractor interactor)
    {
        if (isConnected) return;

        // Snap to terminal
        transform.position = snapTarget.position;
        transform.rotation = snapTarget.rotation;

        // Haptic feedback
        if (interactor is XRBaseControllerInteractor controllerInteractor)
        {
            controllerInteractor.SendHapticImpulse(hapticAmplitude, hapticDuration);
        }

        // Audio feedback
        if (audioSource != null && connectSound != null)
            audioSource.PlayOneShot(connectSound);

        // Visual update
        if (connectedVisual) connectedVisual.SetActive(true);
        if (disconnectedVisual) disconnectedVisual.SetActive(false);

        // Notify system
        NotifySystem();
        isConnected = true;
    }

    private void NotifySystem()
    {
        if (system == null) return;

        switch (wireType)
        {
            case WireType.W1_Current:
            case WireType.W1_Voltage:
                // Both wires needed; simplified: track per-wire or use a counter
                system.ConnectWattmeter1();
                break;
            case WireType.W2_Current:
            case WireType.W2_Voltage:
                system.ConnectWattmeter2();
                break;
            case WireType.LoadPhaseA:
            case WireType.LoadPhaseB:
            case WireType.LoadPhaseC:
                system.ConnectLoad();
                break;
            case WireType.Supply:
                system.ConnectSupply();
                break;
        }
    }

    public void Disconnect()
    {
        if (!isConnected) return;
        isConnected = false;
        transform.position = originalPosition;
        transform.rotation = originalRotation;

        if (audioSource != null && disconnectSound != null)
            audioSource.PlayOneShot(disconnectSound);

        if (connectedVisual) connectedVisual.SetActive(false);
        if (disconnectedVisual) disconnectedVisual.SetActive(true);
    }

    public bool IsConnected() => isConnected;
}
