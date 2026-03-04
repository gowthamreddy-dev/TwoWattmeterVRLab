using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Manages the VR Lab session: step-by-step guidance, task validation, and scoring.
/// Acts as the central coordinator for the entire experiment flow.
/// </summary>
public class LabManager : MonoBehaviour
{
    [System.Serializable]
    public class LabStep
    {
        public string title;
        [TextArea(2, 5)]
        public string instruction;
        public GameObject highlightObject;   // Object to glow/pulse for this step
        public bool isCompleted;
    }

    [Header("Lab Steps")]
    public List<LabStep> steps = new List<LabStep>
    {
        // Populated in Inspector or at Start()
    };

    [Header("UI References")]
    public TextMeshPro stepTitleText;
    public TextMeshPro stepInstructionText;
    public TextMeshPro stepCounterText;
    public TextMeshPro scoreText;
    public GameObject completionPanel;
    public TextMeshPro finalScoreText;

    [Header("Audio")]
    public AudioClip stepCompleteSound;
    public AudioClip experimentCompleteSound;
    public AudioClip errorSound;
    private AudioSource audioSource;

    [Header("Scoring")]
    public int scorePerStep = 10;
    private int totalScore = 0;

    private int currentStepIndex = 0;
    private TwoWattmeterSystem system;
    private bool experimentComplete = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        system = FindObjectOfType<TwoWattmeterSystem>();
        InitializeDefaultSteps();
    }

    void Start()
    {
        completionPanel.SetActive(false);
        ShowCurrentStep();
    }

    private void InitializeDefaultSteps()
    {
        if (steps.Count > 0) return; // Use Inspector-defined steps if set

        steps = new List<LabStep>
        {
            new LabStep { title = "Step 1: Safety First",
                instruction = "Ensure the 3-phase supply is OFF before wiring.\nToggle the Safety Switch to the OFF position." },

            new LabStep { title = "Step 2: Connect Wattmeter 1",
                instruction = "Pick up the Red wire and connect it to Wattmeter W1's\nCurrent Coil terminal (CC1). Then connect the Voltage\nCoil wire to terminal VV1." },

            new LabStep { title = "Step 3: Connect Wattmeter 2",
                instruction = "Similarly, connect Wattmeter W2 to Phase B and C.\nW2 CC2 → Phase B line. W2 VV2 → Phase C terminal." },

            new LabStep { title = "Step 4: Connect the 3-Phase Load",
                instruction = "Connect the star-connected load (3 equal impedances).\nEnsure all three phases A, B, C are terminated." },

            new LabStep { title = "Step 5: Power On",
                instruction = "Switch the Supply ON. Observe both wattmeter needles\ndeflect. Record the readings." },

            new LabStep { title = "Step 6: Read W1",
                instruction = "Read the Wattmeter 1 (W1) value from the display.\nNote: W1 = VL × IL × cos(30° − φ)" },

            new LabStep { title = "Step 7: Read W2",
                instruction = "Read the Wattmeter 2 (W2) value.\nNote: If PF < 0.5, W2 reading will be negative." },

            new LabStep { title = "Step 8: Calculate Power Factor",
                instruction = "Use the formula:\ntan(φ) = √3 × (W1−W2)/(W1+W2)\nPF = cos(φ)\nCheck the Results Panel for step-by-step calculation." },

            new LabStep { title = "Step 9: Verify Total Power",
                instruction = "Confirm: Total Power P = W1 + W2\nReactive Power Q = √3 × (W1−W2)" },

            new LabStep { title = "Step 10: Experiment Complete",
                instruction = "Excellent! You've measured 3-phase power using the\nTwo Wattmeter Method. Press 'Finish' to see your score." }
        };
    }

    public void CompleteCurrentStep()
    {
        if (experimentComplete || currentStepIndex >= steps.Count) return;

        steps[currentStepIndex].isCompleted = true;
        totalScore += scorePerStep;

        // Disable highlight on completed step object
        if (steps[currentStepIndex].highlightObject != null)
            steps[currentStepIndex].highlightObject.SetActive(false);

        if (audioSource != null && stepCompleteSound != null)
            audioSource.PlayOneShot(stepCompleteSound);

        UpdateScoreDisplay();

        currentStepIndex++;

        if (currentStepIndex >= steps.Count)
            ShowCompletion();
        else
            ShowCurrentStep();
    }

    private void ShowCurrentStep()
    {
        if (currentStepIndex >= steps.Count) return;

        LabStep step = steps[currentStepIndex];
        stepTitleText.text = step.title;
        stepInstructionText.text = step.instruction;
        stepCounterText.text = $"Step {currentStepIndex + 1} / {steps.Count}";

        // Highlight the relevant object
        if (step.highlightObject != null)
            step.highlightObject.SetActive(true);
    }

    private void ShowCompletion()
    {
        experimentComplete = true;
        completionPanel.SetActive(true);

        if (system != null)
        {
            finalScoreText.text = $"🎉 Experiment Complete!\n\n" +
                                  $"Score: {totalScore} / {steps.Count * scorePerStep}\n\n" +
                                  $"Total Power (P)  = {system.GetTotalPower():F2} W\n" +
                                  $"Power Factor     = {system.GetPowerFactor():F3}\n" +
                                  $"Phase Angle (φ)  = {system.GetPhaseAngle():F1}°\n" +
                                  $"W1 Reading       = {system.GetW1():F2} W\n" +
                                  $"W2 Reading       = {system.GetW2():F2} W";
        }

        if (audioSource != null && experimentCompleteSound != null)
            audioSource.PlayOneShot(experimentCompleteSound);
    }

    private void UpdateScoreDisplay()
    {
        scoreText.text = $"Score: {totalScore}";
    }

    public void ResetLab()
    {
        currentStepIndex = 0;
        totalScore = 0;
        experimentComplete = false;
        completionPanel.SetActive(false);
        foreach (var step in steps) step.isCompleted = false;
        UpdateScoreDisplay();
        ShowCurrentStep();
    }

    // Called by physical "Next Step" button in VR
    public void OnNextStepPressed()
    {
        CompleteCurrentStep();
    }

    // Called by physical "Reset" button in VR  
    public void OnResetPressed()
    {
        ResetLab();
    }
}
