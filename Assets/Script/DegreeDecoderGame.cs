using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System;
using UnityEngine.EventSystems;
using static UnityEngine.UIElements.UxmlAttributeDescription;

[System.Serializable]
public class DegreeQuestion
{
    public string questionText;
    public bool isToDMS; 
    public float decimalValue; 
    public float degrees;
    public int minutes;
    public float decimalMinutePart; 
    public float seconds;
}


public class DegreeDecoderGame : MonoBehaviour
{
    [Header("Question Data")]
    public DegreeQuestion[] questions;
    public static DegreeDecoderGame instance;

    [Header("UI References")]
    public TextMeshProUGUI questionText;
    //public TextMeshProUGUI timerText;
    public TMP_InputField degreeInput;
    public TMP_InputField minuteInput;
    public TMP_InputField secondInput;
    public TMP_InputField decimalInput;
    //public Image feedbackIcon;
    //public Sprite correctSprite;
    //public Sprite wrongSprite;
    public Button checkButton;
    //public Button nextButton;
    public GameObject calculatorPanel;
    public CalculatorManager calcManager;

    [Header("Game Settings")]
    public float decimalTolerance = 0.01f;
    public float secondsTolerance = 1.0f;

    private int currentQuestionIndex = 0;
    private int questionsToAnswer = 5;
    private float timer = 0f;
    private bool timerRunning = false;
    private int questionsAnswered = 0;
    public GameObject calCloseButton;
    public GameObject mainButtons;
    private int currentStep = 0;
    private bool waitingForNext = false;
    TMP_InputField[] order;
    void Awake()
    {
        Debug.Log("sss");
        if (questions == null)
        {
            questions = new DegreeQuestion[10];

            questions[0] = new DegreeQuestion { questionText = "Convert 98.79° to D° M′ S″", isToDMS = true, decimalValue = 98.79f, degrees = 5.04f, minutes = 47 ,decimalMinutePart =0.4f,seconds=24};
            questions[1] = new DegreeQuestion { questionText = "Convert 89.246° to D° M′ S″", isToDMS = true, decimalValue = 89.246f, degrees = 5.04f, minutes = 47, decimalMinutePart = 0.4f, seconds = 24 };
            questions[2] = new DegreeQuestion { questionText = "Convert 143.15° to D° M′ S″", isToDMS = true, decimalValue = 143.15f, degrees = 5.04f, minutes = 47, decimalMinutePart = 0.4f, seconds = 24 };
            questions[3] = new DegreeQuestion { questionText = "Convert -57.854° to D° M′ S″", isToDMS = true, decimalValue = -57.854f, degrees = 5.04f, minutes = 47, decimalMinutePart = 0.4f, seconds = 24 };
            questions[4] = new DegreeQuestion { questionText = "Convert 204.273° to D° M′ S″", isToDMS = true, decimalValue = 204.273f, degrees = 5.04f, minutes = 47, decimalMinutePart = 0.4f, seconds = 24 };

        }

        if (checkButton != null) checkButton.onClick.AddListener(CheckAnswer);
       
    }

    void Start()
    {
        instance = this;
        order = new TMP_InputField[]
        {
        degreeInput,     
        decimalInput,    
        minuteInput,     
        secondInput      
        };
        foreach (var f in order)
        {
            f.interactable = false;
        }
        order[0].interactable = true;
        FocusInput(order[0]);

        currentStep = 0;
        waitingForNext = false;
        questionsAnswered = 0;
        timerRunning = false;
        timer = 0f;

        ClearAllInputs();

        if (GameMode.mode == 1)
        {
            StartDecimalToDMS();
        }
        else if (GameMode.mode == 2)
            StartDMSToDecimal();
    }

    void Update()
    {
        if (timerRunning)
        {
            timer += Time.deltaTime;
            UpdateTimerText();
        }
    }
    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        int ms = Mathf.FloorToInt((timer * 100f) % 100f);
    }

    public void StartDecimalToDMS()
    {
        currentQuestionIndex = 0;
        questionsToAnswer = 5;
        questionsAnswered = 0;
        timer = 0f;
        timerRunning = true;
        ShowQuestion();
    }

    public void StartDMSToDecimal()
    {
        currentQuestionIndex = 5;
        questionsToAnswer = 5;
        questionsAnswered = 0;
        timer = 0f;
        timerRunning = true;
        ShowQuestion();
    }

    void ShowQuestion()
    {
        if (currentQuestionIndex < 0 || currentQuestionIndex >= questions.Length)
        {
            Debug.LogWarning("Question index out of range.");
            return;
        }

        var q = questions[currentQuestionIndex];

        if (questionText != null) questionText.text = q.questionText;

        ClearAllInputs();

        currentStep = 0;
        waitingForNext = true;

        if (q.isToDMS)
        {
            SetInputInteractable(degreeInput, true);
            SetInputInteractable(minuteInput, false);
            SetInputInteractable(secondInput, false);
            SetInputInteractable(decimalInput, false);
        }
        else
        {
            SetInputInteractable(decimalInput, true);
            SetInputInteractable(degreeInput, false);
            SetInputInteractable(minuteInput, false);
            SetInputInteractable(secondInput, false);
        }

        if (checkButton != null) checkButton.interactable = true;
    }

    void SetInputInteractable(TMP_InputField f, bool interactable)
    {
        if (f == null) return;
        f.interactable = interactable;
    }

    void SetActiveFieldGroup(bool showDMS)
    {
        if (degreeInput) degreeInput.gameObject.SetActive(showDMS);
        if (minuteInput) minuteInput.gameObject.SetActive(showDMS);
        if (secondInput) secondInput.gameObject.SetActive(showDMS);
        if (decimalInput) decimalInput.gameObject.SetActive(!showDMS);
    }

    void ClearAllInputs()
    {
        degreeInput.text = "";
        minuteInput.text = "";
        secondInput.text = "";
        decimalInput.text = "";

        degreeInput.interactable = true;
        minuteInput.interactable = true;
        secondInput.interactable = true;
        decimalInput.interactable = true;
    }

    public void CheckAnswer()
    {
        if (waitingForNext) return;
        if (currentQuestionIndex < 0 || currentQuestionIndex >= questions.Length) return;

        var q = questions[currentQuestionIndex];

        if (order == null || order.Length != 4) return;

        if (q.isToDMS)
        {
            var (correctD, correctM, correctS) = DegreeConverter.DecimalToDMS(q.degrees);
            switch (currentStep)
            {
                case 0: 
                    {
                        int userD = ParseIntSafe(degreeInput.text);
                        if (userD == int.MinValue) return;
                        if (userD == correctD)
                        {
                            LockCurrentAndUnlockNext();
                        }
                        else
                        {
                            Debug.Log($"Degree wrong: {userD} != {correctD}");
                        }
                        return;
                    }
                case 1: 
                    {
                        int userDI = ParseIntSafe(decimalInput.text);
                        if (userDI == int.MinValue) return;
                        if (userDI == correctM)
                        {
                            LockCurrentAndUnlockNext();
                        }
                        else
                        {
                            Debug.Log($"Minute wrong: {userDI} != {correctM}");
                        }
                        return;
                    }
                case 2: 
                    {
                        int userM = ParseIntSafe(minuteInput.text);
                        if (userM == int.MinValue) return;
                        if (userM == correctM)
                        {
                            LockCurrentAndUnlockNext();
                        }
                        else
                        {
                            Debug.Log($"Minute wrong: {userM} != {correctM}");
                        }
                        return;
                    }
                case 3: 
                    {
                        float userS = ParseFloatSafe(secondInput.text);
                        if (float.IsNaN(userS)) return;
                        if (Mathf.Abs(userS - correctS) <= secondsTolerance)
                        {
                            LockCurrentWithoutNext();
                            if (checkButton != null) checkButton.interactable = false;
                            StartCoroutine(AdvanceToNextQuestion());
                        }
                        else
                        {
                            Debug.Log($"Seconds wrong: {userS} != {correctS}");
                        }
                        return;
                    }
            }
        }
        else 
        {
            if (currentStep == 0)
            {
                LockCurrentAndUnlockNext();
                return;
            }
           
            if (currentStep == 1)
            {
                float userDecimal = ParseFloatSafe(decimalInput.text);
                if (float.IsNaN(userDecimal)) return;

                float correctDecimal = DegreeConverter.DMSToDecimal((int)q.degrees, (int)q.minutes, q.seconds);
                float diff = Mathf.Abs(userDecimal - correctDecimal);
                if (diff <= decimalTolerance)
                {
                    LockCurrentAndUnlockNext();
                    if (checkButton != null) checkButton.interactable = false;
                    StartCoroutine(AdvanceToNextQuestion());
                }
                else
                {
                    Debug.Log($"Decimal incorrect: {userDecimal} vs {correctDecimal} (diff {diff})");
                }
                return;
            }
        }
    }

    void LockCurrentAndUnlockNext()
    {
        if (currentStep < 0 || currentStep >= order.Length) return;

        var cur = order[currentStep];
        if (cur != null)
        {
            cur.interactable = false;
            cur.DeactivateInputField();
        }

        currentStep++;

        if (currentStep < order.Length)
        {
            var next = order[currentStep];
            if (next != null)
            {
                next.interactable = true;
                FocusInput(next);
            }
        }
    }

    void LockCurrentWithoutNext()
    {
        if (currentStep < 0 || currentStep >= order.Length) return;

        var cur = order[currentStep];
        if (cur != null)
        {
            cur.interactable = false;
            cur.DeactivateInputField();
        }
        currentStep++;
    }

    void FocusInput(TMP_InputField f)
    {
        if (f == null) return;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(f.gameObject);

        f.Select();
        f.ActivateInputField();
    }

    IEnumerator AdvanceToNextQuestion()
    {
        waitingForNext = true;
        if (checkButton != null) checkButton.interactable = false;

        yield return new WaitForSeconds(0.4f);

        currentQuestionIndex++;

        int blockStart = (questions[currentQuestionIndex - 1].isToDMS) ? 0 : 5;
        int blockEnd = blockStart + questionsToAnswer;

        questionsAnswered++;

        if (questionsAnswered >= questionsToAnswer || currentQuestionIndex >= blockEnd)
        {
            EndBlock();
            yield break;
        }
        ShowQuestion();
        waitingForNext = false;
    }

    IEnumerator WaitAndNext()
    {
        checkButton.interactable = false;
        yield return new WaitForSeconds(0.5f);
        NextQuestion();
    }

    public void NextQuestion()
    {
        currentQuestionIndex++;

        int blockStart = (questions[currentQuestionIndex - 1].isToDMS) ? 0 : 5;
        int blockEnd = blockStart + questionsToAnswer;

        if (questionsAnswered >= questionsToAnswer || currentQuestionIndex >= blockEnd)
        {
            EndBlock();
            return;
        }

        ShowQuestion();
    }

    void EndBlock()
    {
        timerRunning = false;
        if (degreeInput) degreeInput.gameObject.SetActive(false);
        if (minuteInput) minuteInput.gameObject.SetActive(false);
        if (secondInput) secondInput.gameObject.SetActive(false); 
        if (decimalInput) decimalInput.gameObject.SetActive(false);

        if (checkButton) checkButton.gameObject.SetActive(false);
        //if (nextButton) nextButton.gameObject.SetActive(false);
    }

    /* string FormatTimer(float t)
     {
         int minutes = Mathf.FloorToInt(t / 60f);
         int seconds = Mathf.FloorToInt(t % 60f);
         int ms = Mathf.FloorToInt((t * 100f) % 100f);
         return $"{minutes:00}:{seconds:00}:{ms:00}";
     }*/

    int ParseIntSafe(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return int.MinValue;

        int v;
        if (int.TryParse(s.Trim(), out v)) return v;

        return int.MinValue;   
    }


    float ParseFloatSafe(string s, float defaultVal = float.NaN)
    {
        if (string.IsNullOrWhiteSpace(s)) return float.NaN;

        s = s.Replace(",", ".").Trim();
       
        float v;
        if (float.TryParse(s, out v)) return v;

        return float.NaN;   
    }

    public void OnCalculatorButtonClick()
    {
        calculatorPanel.SetActive(true);
        mainButtons.SetActive(false);
    }

    public void OnCalCloseButtonClick()
    {
        calCloseButton.SetActive(false);
        mainButtons.SetActive(true);
        calculatorPanel.SetActive(false);
    }
}

