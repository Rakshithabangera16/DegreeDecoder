using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[System.Serializable]
public class DMSToDegreeQuestion
{
    [Header("Question")]
    public string questionText;

    [Header("Given DMS")]
    public int degree;        
    public int minute;        
    public float second;      

    [Header("Step-wise Answers")]
    public float minuteToDegree;     
    public float secondToMinute;     
    public float secondToDegree;     

    [Header("Final Answer")]
    public float answerDecimal;
}

public class DMSToDegreeGame : MonoBehaviour
{
    [Header("Questions")]
    public DMSToDegreeQuestion[] questions;

    [Header("UI")]
    public TextMeshProUGUI questionText;

    public TMP_InputField degreeInput;
    public TMP_InputField minuteInput;
    public TMP_InputField secondInput;

    public TMP_InputField minuteToDegreeInput;
    public TMP_InputField secondToMinuteInput;
    public TMP_InputField secondToDegreeInput;

    public TMP_InputField finalDegreeInput;

    public Button checkButton;
    public KeyBoardManager keyBoardManager;

    [Header("Result UI")]
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    [Header("Tolerance")]
    public float tolerance = 0.01f;

    private TMP_InputField[] order;
    private int currentStep = 1;
    private int currentQuestionIndex = 0;
    public GameObject infoPanel;
    public GameObject calculatorPanel;
    public GameObject mainButtons;
    public GameObject calCloseButton;
    public GameObject resultUI;
    public GameObject ansNextButton;
    public TextMeshProUGUI timer_01;

    [Header("Timer")]
    public TextMeshProUGUI timerText_01;
    public TextMeshProUGUI resultTimerText_01;
    private bool timerRunning_01 = false;
    private float startTime_01;

    [Header("Answer Symbols Prefabs")]
    public GameObject correctSymbolPrefab;
    public GameObject wrongSymbolPrefab;
    void Start()
    {
        order = new TMP_InputField[]
        {
            degreeInput,
            minuteInput,
            secondInput,
            minuteToDegreeInput,
            secondToMinuteInput,
            secondToDegreeInput,
            finalDegreeInput
        };
       
        checkButton.onClick.AddListener(CheckAnswer);
        LoadQuestion();
    }

    void Update()
    {
        if (!timerRunning_01)
        {
            return;
        }
        float elapsed = Time.time - startTime_01;
        int minutes = Mathf.FloorToInt(elapsed / 60f);
        int seconds = Mathf.FloorToInt(elapsed % 60f);

        timerText_01.text = $"{minutes:00}:{seconds:00}";
        resultTimerText_01.text = $"\n{minutes} minutes {seconds} seconds";
    }



    void LoadQuestion()
    {
        if (currentQuestionIndex == 0 && !timerRunning_01)
        {
            startTime_01 = Time.time;
            timerRunning_01 = true;
        }
        ClearInputs();
        currentStep = 1;

        foreach (var f in order)
            f.interactable = false;

        order[0].interactable = true;
        questionText.text = questions[currentQuestionIndex].questionText;
        Focus(order[0]);
    }

    public void CheckAnswer()
    {
        var q = questions[currentQuestionIndex];

        switch (currentStep)
        {
            case 1:
                if (TryInt(degreeInput.text, out int d) && d == q.degree)
                {
                    ShowSymbol(degreeInput, true);
                    Next();
                }
                else
                {
                    ShowSymbol(degreeInput, false);
                }
                break;

            case 2:
                if (TryInt(minuteInput.text, out int m) && m == q.minute)
                {
                    ShowSymbol(minuteInput, true);
                    Next();
                }
                else
                {
                    ShowSymbol(minuteInput, false);
                }
                break;

            case 3:
                if (TryFloat(secondInput.text, out float s) &&
                    Mathf.Abs(s - q.second) <= 0.5f)
                {
                    ShowSymbol(secondInput, true);
                    Next();
                }
                else
                {
                    ShowSymbol(secondInput, false);
                }
                break;

            case 4:
                if (TryFloat(minuteToDegreeInput.text, out float md) &&
                    Mathf.Abs(md - (q.minute / 60f)) <= tolerance)
                {
                    ShowSymbol(minuteToDegreeInput, true);
                    Next();
                }
                else
                {
                    ShowSymbol(minuteToDegreeInput, false);
                }
                break;

            case 5:
                if (TryFloat(secondToMinuteInput.text, out float sm) &&
                    Mathf.Abs(sm - (q.second / 60f)) <= tolerance)
                {
                    ShowSymbol(secondToMinuteInput, true);
                    Next();
                }
                else
                {
                    ShowSymbol(secondToMinuteInput, false);
                }
                break;

            case 6:
                if (TryFloat(secondToDegreeInput.text, out float sd) &&
                    Mathf.Abs(sd - (q.second / 3600f)) <= tolerance)
                {
                    ShowSymbol(secondToDegreeInput, true);
                    Next();
                }
                else
                {
                    ShowSymbol(secondToDegreeInput, false);
                }
                break;

            case 7:
                if (TryFloat(finalDegreeInput.text, out float fd) &&
                    Mathf.Abs(fd - q.answerDecimal) <= tolerance)
                {
                    ShowSymbol(finalDegreeInput, true);
                    finalDegreeInput.interactable = false;
                    timerRunning_01 = false;
                    ShowResult(q);
                }
                else
                {
                    ShowSymbol(finalDegreeInput, false);
                }
                break;
        }
        keyBoardManager.OnCloseButtonClick();
    }

    void Next()
    {
        order[currentStep - 1].interactable = false;
        currentStep++;

        if (currentStep <= order.Length)
        {
            order[currentStep - 1].interactable = true;
            Focus(order[currentStep - 1]);
        }
    }

    void ShowResult(DMSToDegreeQuestion q)
    {
        resultText.text =
            $"{q.degree}° {q.minute}’ {q.second}” = {q.answerDecimal:F2}°";

        resultPanel.SetActive(true);
        ansNextButton.SetActive(false);
        StartCoroutine(ResultScreen());
    }

    IEnumerator ResultScreen()
    {
        yield return new WaitForSeconds(0.5f);
        resultUI.SetActive(true);
    }
    public void OnResultClose()
    {
        resultPanel.SetActive(false);
        StartCoroutine(NextQuestion());
    }

    IEnumerator NextQuestion()
    {
        yield return new WaitForSeconds(0.4f);
        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Length)
            LoadQuestion();
        else
            Debug.Log("✅ DMS → DEGREE COMPLETED");
    }

    void ClearInputs()
    {
        foreach (var f in order)
            f.text = "";
    }

    void Focus(TMP_InputField f)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(f.gameObject);
        f.ActivateInputField();
        f.caretPosition = f.text.Length;

        if (keyBoardManager != null)
        {
            keyBoardManager.ShowKeyboard();
        }
    }

    bool TryInt(string s, out int value)
    {
        return int.TryParse(s.Trim(), out value);
    }

    bool TryFloat(string s, out float value)
    {
        s = s.Replace(",", ".").Trim();
        return float.TryParse(s, out value);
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
    public void OnInformationButtonClick()
    {
        infoPanel.SetActive(true);
        mainButtons.SetActive(false);
    }

    public void OnInformationCloseButtonClick()
    {
        infoPanel.SetActive(false);
        mainButtons.SetActive(true);
    }
    public void OnInputSelected()
    {
        if (keyBoardManager != null)
            keyBoardManager.ShowKeyboard();
    }
    public void HomeButtonClick()
    {
        SceneManager.LoadScene("SelectionPage");
    }

    void ShowSymbol(TMP_InputField field, bool isCorrect)
    {
        GameObject prefab = isCorrect ? correctSymbolPrefab : wrongSymbolPrefab;

        // Instantiate new symbol (DO NOT reuse)
        GameObject symbol = Instantiate(prefab, field.transform);

        // Local position (Transform, NOT RectTransform)
        symbol.transform.localPosition = new Vector3(128f, -14f, 0f);
        symbol.transform.localRotation = Quaternion.identity;
        symbol.transform.localScale = Vector3.one;

        symbol.SetActive(true);

        // Wrong symbol disappears after 2 seconds
        if (!isCorrect)
        {
            StartCoroutine(HideWrongSymbol(symbol));
        }
    }

    IEnumerator HideWrongSymbol(GameObject symbol)
    {
        yield return new WaitForSeconds(2f);

        if (symbol != null)
            Destroy(symbol);
    }
}
