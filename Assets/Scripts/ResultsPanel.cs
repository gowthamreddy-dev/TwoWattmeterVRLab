using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Manages the VR Results Panel that shows calculated power values.
/// Also drives the interactive Power Factor calculation quiz/step.
/// Attach to a floating UI panel in the VR lab.
/// </summary>
public class ResultsPanel : MonoBehaviour
{
    [Header("Display Fields")]
    public TextMeshPro w1Text;
    public TextMeshPro w2Text;
    public TextMeshPro totalPowerText;
    public TextMeshPro reactivePowerText;
    public TextMeshPro apparentPowerText;
    public TextMeshPro powerFactorText;
    public TextMeshPro phaseAngleText;
    public TextMeshPro statusText;

    [Header("Power Factor Calculation Step")]
    public GameObject pfCalculationPanel;  // Interactive step-by-step panel
    public TextMeshPro pfFormula1Text;     // Shows: tan(φ) = √3(W1-W2)/(W1+W2)
    public TextMeshPro pfFormula2Text;     // Shows: φ = arctan(...)
    public TextMeshPro pfFormula3Text;     // Shows: PF = cos(φ)

    [Header("Phasor Diagram")]
    public PhasorDiagram phasorDiagram;   // Optional: 3D phasor visual

    [Header("Result Highlight")]
    public Renderer panelBackRenderer;
    public Color readyColor = new Color(0.1f, 0.6f, 0.2f, 1f);
    public Color waitingColor = new Color(0.2f, 0.2f, 0.2f, 1f);

    private TwoWattmeterSystem system;
    private bool resultsVisible = false;

    void Start()
    {
        system = FindObjectOfType<TwoWattmeterSystem>();

        if (system != null)
        {
            system.OnWattmeterReadingsUpdated += UpdateReadings;
            system.OnPowerResultsUpdated += UpdatePowerResults;
            system.OnCircuitStatusChanged += UpdateStatus;
        }

        pfCalculationPanel.SetActive(false);
        SetWaitingState();
    }

    private void UpdateReadings(float w1, float w2)
    {
        w1Text.text = $"W₁ = {w1:F2} W";
        w2Text.text = $"W₂ = {w2:F2} W";
        ShowPFCalculationSteps(w1, w2);
    }

    private void UpdatePowerResults(float P, float pf, float Q)
    {
        float S = Mathf.Sqrt(P * P + Q * Q);

        totalPowerText.text    = $"Total Power (P)    = {P:F2} W";
        reactivePowerText.text = $"Reactive Power (Q) = {Q:F2} VAR";
        apparentPowerText.text = $"Apparent Power (S) = {S:F2} VA";
        powerFactorText.text   = $"Power Factor       = {pf:F3}";
        phaseAngleText.text    = $"Phase Angle (φ)    = {system.GetPhaseAngle():F1}°";

        if (!resultsVisible)
        {
            resultsVisible = true;
            if (panelBackRenderer != null) panelBackRenderer.material.color = readyColor;
            StartCoroutine(AnimateReveal());
        }
    }

    /// <summary>
    /// Shows the step-by-step derivation of PF using Two Wattmeter formulas.
    /// </summary>
    private void ShowPFCalculationSteps(float w1, float w2)
    {
        pfCalculationPanel.SetActive(true);

        float tanPhi = Mathf.Sqrt(3f) * (w1 - w2) / (w1 + w2);
        float phiDeg = Mathf.Atan(tanPhi) * Mathf.Rad2Deg;
        float pf = Mathf.Cos(phiDeg * Mathf.Deg2Rad);

        pfFormula1Text.text = $"Step 1: tan(φ) = √3 × (W₁ - W₂) / (W₁ + W₂)\n" +
                              $"       tan(φ) = √3 × ({w1:F1} - {w2:F1}) / ({w1:F1} + {w2:F1})\n" +
                              $"       tan(φ) = {tanPhi:F4}";

        pfFormula2Text.text = $"Step 2: φ = arctan({tanPhi:F4})\n" +
                              $"       φ = {phiDeg:F2}°";

        pfFormula3Text.text = $"Step 3: Power Factor = cos(φ)\n" +
                              $"       PF = cos({phiDeg:F2}°) = {pf:F3}";
    }

    private void UpdateStatus(string status)
    {
        statusText.text = status;
    }

    private void SetWaitingState()
    {
        statusText.text = "Connect the circuit to begin...";
        totalPowerText.text    = "Total Power (P)    = -- W";
        reactivePowerText.text = "Reactive Power (Q) = -- VAR";
        apparentPowerText.text = "Apparent Power (S) = -- VA";
        powerFactorText.text   = "Power Factor       = --";
        w1Text.text = "W₁ = -- W";
        w2Text.text = "W₂ = -- W";
        if (panelBackRenderer != null) panelBackRenderer.material.color = waitingColor;
    }

    private IEnumerator AnimateReveal()
    {
        // Staggered text reveal for cinematic feel
        TextMeshPro[] fields = { w1Text, w2Text, totalPowerText, reactivePowerText, apparentPowerText, powerFactorText };
        foreach (var field in fields)
        {
            field.color = Color.yellow;
            yield return new WaitForSeconds(0.15f);
            field.color = Color.white;
        }
    }

    void OnDestroy()
    {
        if (system != null)
        {
            system.OnWattmeterReadingsUpdated -= UpdateReadings;
            system.OnPowerResultsUpdated -= UpdatePowerResults;
            system.OnCircuitStatusChanged -= UpdateStatus;
        }
    }
}
