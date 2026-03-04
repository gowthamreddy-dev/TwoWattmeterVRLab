using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Core simulation engine for the Two Wattmeter Method of 3-phase power measurement.
/// Attach to a GameManager object in the scene.
/// </summary>
public class TwoWattmeterSystem : MonoBehaviour
{
    [Header("=== 3-Phase Supply Parameters ===")]
    [Range(100f, 500f)]
    public float lineVoltage = 415f;       // VL in Volts (line-to-line)

    [Range(0.1f, 100f)]
    public float loadImpedanceOhms = 10f;  // Per-phase load impedance

    [Range(0f, 90f)]
    public float phaseAngleDeg = 30f;      // Load phase angle in degrees

    [Header("=== Live Wattmeter Readings (Read Only) ===")]
    [SerializeField] private float w1Reading;   // Wattmeter 1 reading (Watts)
    [SerializeField] private float w2Reading;   // Wattmeter 2 reading (Watts)
    [SerializeField] private float totalPower;  // P = W1 + W2
    [SerializeField] private float powerFactor; // PF = cos(phi)
    [SerializeField] private float reactivePower; // Q = sqrt(3) * (W1 - W2)
    [SerializeField] private float apparentPower;  // S = sqrt(P^2 + Q^2)

    [Header("=== Circuit Wiring State ===")]
    public bool wattmeter1Connected = false;
    public bool wattmeter2Connected = false;
    public bool loadConnected = false;
    public bool supplyConnected = false;

    // Events for UI updates
    public event Action<float, float> OnWattmeterReadingsUpdated;
    public event Action<float, float, float> OnPowerResultsUpdated;
    public event Action<string> OnCircuitStatusChanged;

    private float phaseVoltage;
    private float lineCurrent;
    private float phiRad;

    void Update()
    {
        if (IsCircuitComplete())
        {
            CalculatePower();
            OnWattmeterReadingsUpdated?.Invoke(w1Reading, w2Reading);
            OnPowerResultsUpdated?.Invoke(totalPower, powerFactor, reactivePower);
        }
    }

    /// <summary>
    /// Two Wattmeter Method Formulas:
    ///   W1 = VL * IL * cos(30° - φ)
    ///   W2 = VL * IL * cos(30° + φ)
    ///   P  = W1 + W2
    ///   Q  = √3 * (W1 - W2)
    ///   PF = P / S = cos(φ)
    /// </summary>
    private void CalculatePower()
    {
        phiRad = phaseAngleDeg * Mathf.Deg2Rad;
        phaseVoltage = lineVoltage / Mathf.Sqrt(3f);
        lineCurrent = phaseVoltage / loadImpedanceOhms;

        w1Reading = lineVoltage * lineCurrent * Mathf.Cos((30f * Mathf.Deg2Rad) - phiRad);
        w2Reading = lineVoltage * lineCurrent * Mathf.Cos((30f * Mathf.Deg2Rad) + phiRad);

        totalPower = w1Reading + w2Reading;
        reactivePower = Mathf.Sqrt(3f) * (w1Reading - w2Reading);
        apparentPower = Mathf.Sqrt(totalPower * totalPower + reactivePower * reactivePower);
        powerFactor = (apparentPower > 0f) ? totalPower / apparentPower : 0f;
    }

    public bool IsCircuitComplete()
    {
        return wattmeter1Connected && wattmeter2Connected && loadConnected && supplyConnected;
    }

    // Called by VR wire interaction events
    public void ConnectWattmeter1() 
    { 
        wattmeter1Connected = true;
        OnCircuitStatusChanged?.Invoke("Wattmeter 1 Connected ✓");
    }
    public void ConnectWattmeter2() 
    { 
        wattmeter2Connected = true;
        OnCircuitStatusChanged?.Invoke("Wattmeter 2 Connected ✓");
    }
    public void ConnectLoad() 
    { 
        loadConnected = true;
        OnCircuitStatusChanged?.Invoke("Load Connected ✓");
    }
    public void ConnectSupply() 
    { 
        supplyConnected = true;
        OnCircuitStatusChanged?.Invoke("Supply Connected ✓");
    }

    // Getters for UI display
    public float GetW1() => w1Reading;
    public float GetW2() => w2Reading;
    public float GetTotalPower() => totalPower;
    public float GetPowerFactor() => powerFactor;
    public float GetReactivePower() => reactivePower;
    public float GetApparentPower() => apparentPower;
    public float GetPhaseAngle() => phaseAngleDeg;
    public float GetLineCurrent() => lineCurrent;
    public float GetLineVoltage() => lineVoltage;
}
