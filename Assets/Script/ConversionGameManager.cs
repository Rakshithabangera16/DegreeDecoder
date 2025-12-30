/*using System;
using UnityEngine;
using TMPro; // Use TextMeshPro for modern Unity UI
using System.Collections.Generic;

// ====================================================================
// 1. DEGREE CONVERSION UTILITY CLASS
// Performs the core mathematical conversions.
// ====================================================================
public static class DegreeConverter
{
    // Converts Decimal Degrees to Degrees, Minutes, Seconds (DMS)
    public static (int deg, int min, float sec) DecimalToDMS(float decimalDegree)
    {
        // Use the absolute value for calculation to keep the minutes and seconds positive
        float absDegree = Mathf.Abs(decimalDegree);

        // 1. Degrees (D)
        int degrees = (int)Mathf.Floor(absDegree);
        float decimalPart = absDegree - degrees; // The decimal part of the degree

        // 2. Minutes (M)
        float minutesDecimal = decimalPart * 60f;
        int minutes = (int)Mathf.Floor(minutesDecimal);

        // 3. Seconds (S)
        float secondsDecimal = (minutesDecimal - minutes) * 60f;

        // Round seconds to 2 decimal places for better consistency
        float seconds = (float)Math.Round(secondsDecimal, 2);

        // Re-apply the original sign to the degrees component
        if (decimalDegree < 0)
        {
            degrees = -degrees;
        }

        return (degrees, minutes, seconds);
    }

    // Converts Degrees, Minutes, Seconds (DMS) to Decimal Degrees
    public static float DMSToDecimal(int degrees, int minutes, float seconds)
    {
        // Check the sign of the degrees to handle negative coordinates
        int sign = Math.Sign(degrees);
        float absDegrees = Mathf.Abs(degrees);

        // Note: Minutes and seconds are always positive in the calculation part
        float decimalDegree = absDegrees + (minutes / 60f) + (seconds / 3600f);

        // Apply the sign back
        return decimalDegree * sign;
    }
}

// ====================================================================
// 2. QUESTION STRUCTURE
// Holds the data for each conversion problem.
// ====================================================================
[Serializable]
public class ConversionQuestion
{
    public string questionText;
    public bool isToDMS; // True for Degree -> DMS, False for DMS -> Degree
    public float decimalValue; // Input for D->M
    public int degrees;
    public int minutes;
    public float decimalMinutePart; // The decimal part of the minute calculation (e.g., 0.4 from 47.4)
    public float seconds;
}


// ====================================================================
// 3. GAME MANAGER
// Handles game state, UI interaction, and step-by-step validation.
// ====================================================================
public class ConversionGameManager : MonoBehaviour
{
    // --- Configuration & State ---
    public enum ConversionType { None = 0, DegreeToDMS = 1, DMSToDegree = 2 }
    private ConversionType currentType = ConversionType.None;
    private int currentQuestionIndex = 0;
    private const int QUESTIONS_PER_TYPE = 5;

    [Header("Question Data")]
    public ConversionQuestion[] questions = new ConversionQuestion[]
    {
        // D -> DMS Questions (Index 0-4)
        // Value: 98.79° -> 98° 47' 24"
        new ConversionQuestion { questionText = "Convert 98.79° to D° M′ S″", isToDMS = true, decimalValue = 98.79f, decimalMinutePart = 0.40f },
        // Value: 89.246° -> 89° 14' 45.6"
        new ConversionQuestion { questionText = "Convert 89.246° to D° M′ S″", isToDMS = true, decimalValue = 89.246f, decimalMinutePart = 0.76f },
        // Value: 143.15° -> 143° 9' 0"
        new ConversionQuestion { questionText = "Convert 143.15° to D° M′ S″", isToDMS = true, decimalValue = 143.15f, decimalMinutePart = 0.00f },
        // Value: -57.854° -> -57° 51' 14.4"
        new ConversionQuestion { questionText = "Convert -57.854° to D° M′ S″", isToDMS = true, decimalValue = -57.854f, decimalMinutePart = 0.24f },
        // Value: 204.273° -> 204° 16' 22.8"
        new ConversionQuestion { questionText = "Convert 204.273° to D° M′ S″", isToDMS = true, decimalValue = 204.273f, decimalMinutePart = 0.38f },
        
        // DMS -> D Questions (Index 5-9)
        new ConversionQuestion { questionText = "Convert -44° 59′ 2″ to Decimal Degrees", isToDMS = false, degrees = -44, minutes = 59, seconds = 2f, decimalMinutePart = 0f },
        new ConversionQuestion { questionText = "Convert 52° 33′ 46″ to Decimal Degrees", isToDMS = false, degrees = 52, minutes = 33, seconds = 46f, decimalMinutePart = 0f },
        new ConversionQuestion { questionText = "Convert 101° 52′ 14″ to Decimal Degrees", isToDMS = false, degrees = 101, minutes = 52, seconds = 14f, decimalMinutePart = 0f },
        new ConversionQuestion { questionText = "Convert 21° 21′ 21″ to Decimal Degrees", isToDMS = false, degrees = 21, minutes = 21, seconds = 21f, decimalMinutePart = 0f },
        new ConversionQuestion { questionText = "Convert 175° 05′ 55″ to Decimal Degrees", isToDMS = false, degrees = 175, minutes = 5, seconds = 55f, decimalMinutePart = 0f },
    };

    // --- UI References (Must be linked in the Unity Editor) ---
    [Header("UI Panels")]
    public GameObject typeSelectionPanel;
    public GameObject gamePanel;
    public TextMeshProUGUI mainQuestionText;
    public TextMeshProUGUI feedbackText;

    [Header("Input Fields (All TMPro)")]
    public TMP_InputField input_Degree;          // D (whole degree) or Final Decimal Result
    public TMP_InputField input_DecimalDegreePart; // DD (decimal part of degree, e.g., 0.79)
    public TMP_InputField input_Minute;
    public TMP_InputField input_DecimalMinutePart; // DM (decimal part of minute, e.g., 0.4)
    public TMP_InputField input_Second;

    [Header("Per-Step Feedback Icons (TMPro Text)")]
    public TextMeshProUGUI feedback_Degree;
    public TextMeshProUGUI feedback_DecimalDegreePart;
    public TextMeshProUGUI feedback_Minute;
    public TextMeshProUGUI feedback_DecimalMinutePart;
    public TextMeshProUGUI feedback_Second;

    // Ordered list of input fields for step-by-step validation
    private List<(TMP_InputField input, TextMeshProUGUI feedback)> dmsStepOrder;
    private int currentStepIndex = 0;

    // Internal correct answers for the current question
    private int correctDeg, correctMin;
    private float correctSec, correctDecimalResult;
    private const float DECIMAL_TOLERANCE = 0.0001f; // Tolerance for floating-point comparison
    private const float SECOND_TOLERANCE = 0.05f; // Tolerance for the final second input

    // --- Start & Initialization ---

    void Awake()
    {
        // Initialize the ordered list of input fields and feedback elements
        dmsStepOrder = new List<(TMP_InputField, TextMeshProUGUI)> {
            (input_Degree, feedback_Degree),
            (input_DecimalDegreePart, feedback_DecimalDegreePart),
            (input_Minute, feedback_Minute),
            (input_DecimalMinutePart, feedback_DecimalMinutePart),
            (input_Second, feedback_Second)
        };

        ShowTypeSelection();
    }

    // --- Game Flow Methods ---

    public void ShowTypeSelection()
    {
        typeSelectionPanel.SetActive(true);
        gamePanel.SetActive(false);
        currentType = ConversionType.None;
        currentQuestionIndex = 0;
        feedbackText.text = "Select a Conversion Type.";
        ClearPerStepFeedback();
    }

    public void SetConversionType(int typeIndex)
    {
        currentType = (ConversionType)typeIndex;
        gamePanel.SetActive(true);
        typeSelectionPanel.SetActive(false);

        // Set the starting index based on the selection block
        currentQuestionIndex = (currentType == ConversionType.DegreeToDMS) ? 0 : QUESTIONS_PER_TYPE;

        ConfigureGameUI(currentType);
        GenerateNewQuestion();
    }

    private void ConfigureGameUI(ConversionType type)
    {
        bool isDMS = (type == ConversionType.DegreeToDMS);

        // Show/Hide step inputs for D->M (step-by-step) vs. DMS->D (single answer)
        input_DecimalDegreePart.gameObject.SetActive(isDMS);
        input_Minute.gameObject.SetActive(isDMS);
        input_DecimalMinutePart.gameObject.SetActive(isDMS);
        input_Second.gameObject.SetActive(isDMS);
    }

    private void GenerateNewQuestion()
    {
        int blockStart = (currentType == ConversionType.DegreeToDMS) ? 0 : QUESTIONS_PER_TYPE;
        int blockEnd = blockStart + QUESTIONS_PER_TYPE;

        if (currentQuestionIndex >= blockEnd)
        {
            mainQuestionText.text = $"Completed all {QUESTIONS_PER_TYPE} questions for this section! Returning to selection.";
            feedbackText.text = "";
            Invoke(nameof(ShowTypeSelection), 3f);
            return;
        }

        ConversionQuestion q = questions[currentQuestionIndex];

        // 1. Reset UI and State
        currentStepIndex = 0;
        ClearAllInputs();
        ClearPerStepFeedback();

        feedbackText.text = $"Question {currentQuestionIndex - blockStart + 1} of {QUESTIONS_PER_TYPE}";
        mainQuestionText.text = q.questionText;

        // 2. Pre-calculate Correct Answers
        if (q.isToDMS) // Degree to DMS
        {
            var result = DegreeConverter.DecimalToDMS(q.decimalValue);
            correctDeg = result.deg;
            correctMin = result.min;
            correctSec = result.sec;

            // Enable only the first input (Degree) for D->M conversion
            dmsStepOrder[0].input.interactable = true;
        }
        else // DMS to Degree
        {
            correctDecimalResult = DegreeConverter.DMSToDecimal(q.degrees, q.minutes, q.seconds);

            // Enable only the main input (input_Degree) for M->D conversion
            input_Degree.interactable = true;
        }
    }

    private void ClearPerStepFeedback()
    {
        foreach (var step in dmsStepOrder)
        {
            if (step.feedback != null) step.feedback.text = "";
        }
    }

    private void SetPerStepFeedback(TextMeshProUGUI feedback, bool correct)
    {
        if (feedback == null) return;
        feedback.text = correct ? "<color=green>✓</color>" : "<color=red>✗</color>";
    }


    // --- Check Answer Methods ---

    public void CheckCurrentStepAnswer()
    {
        if (currentType == ConversionType.DegreeToDMS)
        {
            CheckDegreeToDMSStep();
        }
        else if (currentType == ConversionType.DMSToDegree)
        {
            CheckDMSToDegreeFinalAnswer();
        }
    }

    private void CheckDegreeToDMSStep()
    {
        if (currentStepIndex >= dmsStepOrder.Count) return;

        TMP_InputField currentInput = dmsStepOrder[currentStepIndex].input;
        TextMeshProUGUI currentFeedback = dmsStepOrder[currentStepIndex].feedback;

        if (string.IsNullOrEmpty(currentInput.text) || !float.TryParse(currentInput.text, out float playerInput))
        {
            feedbackText.text = "Invalid input. Please enter a number.";
            SetPerStepFeedback(currentFeedback, false);
            return;
        }

        bool isCorrect = false;
        ConversionQuestion q = questions[currentQuestionIndex];

        // Use the absolute value of the original decimal degree for fractional calculations
        float absOriginalDecimal = Mathf.Abs(q.decimalValue);

        // --- VALIDATION LOGIC FOR 5 STEPS (D, DD, M, DM, S) ---
        if (currentStepIndex == 0) // Step 0: Degree (D)
        {
            // Note: input for Degree can be negative if the original degree was negative
            isCorrect = (int)playerInput == correctDeg;
        }
        else if (currentStepIndex == 1) // Step 1: Decimal Degree Part (DD)
        {
            // Target is the ABSOLUTE decimal part of the original degree
            float targetValue = absOriginalDecimal - Mathf.Floor(absOriginalDecimal);
            isCorrect = Mathf.Abs(playerInput - targetValue) < DECIMAL_TOLERANCE;
        }
        else if (currentStepIndex == 2) // Step 2: Minute (M)
        {
            isCorrect = (int)playerInput == correctMin;
        }
        else if (currentStepIndex == 3) // Step 3: Decimal Minute Part (DM)
        {
            // We use the pre-calculated decimal minute part from the question data (or recalculate robustly)

            // Robust recalculation logic (using the exact method as DegreeConverter):
            float decimalDegreePart = absOriginalDecimal - Mathf.Floor(absOriginalDecimal);
            float minutesDecimal = decimalDegreePart * 60f;
            float calculatedTargetValue = minutesDecimal - correctMin;

            isCorrect = Mathf.Abs(playerInput - calculatedTargetValue) < DECIMAL_TOLERANCE;
        }
        else if (currentStepIndex == 4) // Step 4: Second (S)
        {
            // The seconds component (correctSec) is already calculated.
            isCorrect = Mathf.Abs(playerInput - correctSec) < SECOND_TOLERANCE;
        }

        // --- APPLY FEEDBACK AND PROGRESS ---
        if (isCorrect)
        {
            feedbackText.text = "Correct! (✓)";
            SetPerStepFeedback(currentFeedback, true);
            currentInput.interactable = false;
            currentStepIndex++;

            if (currentStepIndex < dmsStepOrder.Count)
            {
                dmsStepOrder[currentStepIndex].input.interactable = true;
            }
            else
            {
                feedbackText.text = "Conversion Complete! Starting next question in 2s.";
                currentQuestionIndex++;
                Invoke(nameof(GenerateNewQuestion), 2f);
            }
        }
        else
        {
            feedbackText.text = "Incorrect. (✗) Review your calculation for this step.";
            SetPerStepFeedback(currentFeedback, false);
        }
    }

    private void CheckDMSToDegreeFinalAnswer()
    {
        // For DMS to Degree, we only check the input_Degree field (acting as the result field).
        if (string.IsNullOrEmpty(input_Degree.text) || !float.TryParse(input_Degree.text, out float playerInput))
        {
            feedbackText.text = "Invalid input. Please enter a number for the decimal degree.";
            return;
        }

        // Round both for comparison tolerance
        float roundedPlayerInput = (float)Math.Round(playerInput, 5);
        float roundedTarget = (float)Math.Round(correctDecimalResult, 5);

        if (Mathf.Abs(roundedPlayerInput - roundedTarget) < DECIMAL_TOLERANCE)
        {
            feedbackText.text = "Correct! (✓) Starting next question in 2s.";
            input_Degree.interactable = false;
            currentQuestionIndex++;
            Invoke(nameof(GenerateNewQuestion), 2f);
        }
        else
        {
            feedbackText.text = $"Incorrect. (✗) The correct answer was approximately {correctDecimalResult:F5}°";
        }
    }

    void ClearAllInputs()
    {
        foreach (var step in dmsStepOrder)
        {
            if (step.input != null)
            {
                step.input.text = "";
                step.input.interactable = false;
            }
        }
    }
}*/