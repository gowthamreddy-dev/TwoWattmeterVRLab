using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Controls the 3D wattmeter dial and digital display in VR.
/// Attach to each wattmeter GameObject (W1 and W2).
/// Requires TextMeshPro for readable in-VR text.
/// </summary>
public class WattmeterDisplay : MonoBehaviour
{
    public enum WattmeterID { W1, W2 }

    [Header("Which Wattmeter")]
    public WattmeterID id;

    [Header("Display References")]
    public TextMeshPro digitalReadout;      // Main watt reading text
    public TextMeshPro labelText;           // "W1" or "W2" label
    public Transform needleTransform;       // Analog needle pivot
    public float maxNeedleAngle = 120f;     // Degrees of needle sweep
    public float maxWatts = 5000f;          // Full-scale deflection

    [Header("Color Feedback")]
    public Renderer displayBacklight;
    public Color normalColor = Color.green;
    public Color negativeColor = Color.red;  // W2 can go negative for leading PF
    public Color inactiveColor = Color.gray;

    [Header("Animation")]
    public float needleSmoothTime = 0.3f;

    private TwoWattmeterSystem system;
    private float currentNeedleAngle = 0f;
    private float needleVelocity = 0f;
    private float targetWatts = 0f;
    private bool isActive = false;

    void Start()
    {
        system = FindObjectOfType<TwoWattmeterSystem>();

        if (system != null)
        {
            system.OnWattmeterReadingsUpdated += HandleReadings;
            system.OnCircuitStatusChanged += HandleCircuitStatus;
        }

        SetInactive();
        labelText.text = id.ToString(); // "W1" or "W2"
    }

    private void HandleReadings(float w1, float w2)
    {
        float reading = (id == WattmeterID.W1) ? w1 : w2;
        UpdateDisplay(reading);
    }

    private void HandleCircuitStatus(string status)
    {
        // Activate displays only when circuit is complete
        if (system.IsCircuitComplete() && !isActive)
        {
            isActive = true;
            SetActive();
        }
    }

    private void UpdateDisplay(float watts)
    {
        targetWatts = watts;

        // Digital readout
        digitalReadout.text = $"{watts:F1} W";
        digitalReadout.color = watts >= 0 ? Color.white : negativeColor;

        // Backlight color
        if (displayBacklight != null)
            displayBacklight.material.color = watts >= 0 ? normalColor : negativeColor;
    }

    void Update()
    {
        // Smooth needle animation
        float targetAngle = Mathf.Clamp(
            (targetWatts / maxWatts) * maxNeedleAngle,
            -maxNeedleAngle * 0.1f,  // Allow slight negative deflection
            maxNeedleAngle
        );

        currentNeedleAngle = Mathf.SmoothDamp(
            currentNeedleAngle, targetAngle, ref needleVelocity, needleSmoothTime
        );

        if (needleTransform != null)
            needleTransform.localRotation = Quaternion.Euler(0f, 0f, -currentNeedleAngle);
    }

    private void SetActive()
    {
        if (displayBacklight != null) displayBacklight.material.color = normalColor;
        digitalReadout.gameObject.SetActive(true);
    }

    private void SetInactive()
    {
        if (displayBacklight != null) displayBacklight.material.color = inactiveColor;
        digitalReadout.text = "-- W";
        digitalReadout.color = Color.gray;
    }

    void OnDestroy()
    {
        if (system != null)
        {
            system.OnWattmeterReadingsUpdated -= HandleReadings;
            system.OnCircuitStatusChanged -= HandleCircuitStatus;
        }
    }
}
