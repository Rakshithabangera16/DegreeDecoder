using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class DegreeToDMSQuestion
{
    public string questionText;
    public int answerDegree;
    public float decimalDegreeInput;
    public int answerMinute;
    public float answerDecimalMinute;  
    public float answerSecond;
}

public class DegreeToDMSGame : MonoBehaviour
{
    [Header("Questions")]
    public DegreeToDMSQuestion[] questions;

    [Header("UI")]
    public TextMeshProUGUI questionText;
    public TMP_InputField degreeInput;
    public TMP_InputField decimalDegreeInput;
    public TMP_InputField minuteInput;
    public TMP_InputField decimalMinuteInput;
    public TMP_InputField secondInput;
    public KeyBoardManager keyBoardManager;
    public GameObject calculatorPanel;
    public Button checkButton;

    [Header("Tolerance")]
    public float decimalTolerance = 0.01f;
    public float secondsTolerance = 0.5f;

    private int currentQuestionIndex = 0;
    private int currentStep = 1;

    private TMP_InputField[] order;
    private HashSet<TMP_InputField> lockedFields = new HashSet<TMP_InputField>();

    [Header("ResultUI")]
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    public GameObject infoPanel;
    public GameObject mainMenu;
    public GameObject resultUI;
    public GameObject ansNextButton_02;

    [Header("Timer")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI resultTimerText;
    private bool timerRunning = false;
    private float startTime;

    [Header("Answer Symbols Prefabs")]
    public GameObject correctSymbolPrefab;
    public GameObject wrongSymbolPrefab;

    void Start()
    {
        order = new TMP_InputField[]
        {
            degreeInput,
            decimalDegreeInput,
            minuteInput,
            decimalMinuteInput,
            secondInput
        };
       
        checkButton.onClick.AddListener(CheckAnswer);
        LoadQuestion();
    }

    void Update()
    {
        if (!timerRunning)
        {
            return;
        }
        float elapsed = Time.time - startTime;
        int minutes = Mathf.FloorToInt(elapsed / 60f);
        int seconds = Mathf.FloorToInt(elapsed % 60f);

        timerText.text = $"{minutes:00}:{seconds:00}";
        resultTimerText.text = $"\n{minutes} minutes {seconds} seconds";

    }

    void LoadQuestion()
    {

        if (currentQuestionIndex == 0 && !timerRunning)
        {
            startTime = Time.time;
            timerRunning = true;
        }
        ClearInputs();
        currentStep = 1;
        foreach (var f in order)
            f.interactable = false;
        /*degreeInput.interactable = true;
        decimalDegreeInput.interactable = true;
        minuteInput.interactable = true;
        decimalMinuteInput.interactable = true;
        secondInput.interactable = true;*/

        order[0].interactable = true;
        questionText.text = questions[currentQuestionIndex].questionText;
        Focus(order[0]);
    }

    /* void RefocusField(TMP_InputField f)
     {
         if (f == null || !f.interactable) return;

         EventSystem.current.SetSelectedGameObject(null);
         EventSystem.current.SetSelectedGameObject(f.gameObject);
         f.ActivateInputField();

         f.caretPosition = f.text != null ? f.text.Length : 0;

         if (keyBoardManager != null) keyBoardManager.ShowKeyboard();
     }
 */
    public void CheckAnswer()
    {
        var q = questions[currentQuestionIndex];
        //TMP_InputField currentField = order[currentStep - 1];
        switch (currentStep)
        {
            case 1:
                if (TryInt(degreeInput.text, out int d) && d == q.answerDegree)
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
                if (TryFloat(decimalDegreeInput.text, out float dd) &&
                    Mathf.Abs(dd - q.decimalDegreeInput) <= decimalTolerance)
                {
                    /*decimalDegreeInput.interactable = false;
                    currentStep = 3;*/
                    ShowSymbol(decimalDegreeInput, true);
                    Next();

                }
                else
                {
                    ShowSymbol(decimalDegreeInput, false);
                }

                break;

            case 3:
                if (TryInt(minuteInput.text, out int m) && m == q.answerMinute)
                {
                    /* minuteInput.interactable = false;
                     currentStep = 4;*/
                    ShowSymbol(minuteInput, true);
                    Next();

                }
                else
                {
                    ShowSymbol(minuteInput, false);
                }

                break;

            case 4:
                if (TryFloat(decimalMinuteInput.text, out float dm) &&
                    Mathf.Abs(dm - q.answerDecimalMinute) <= decimalTolerance)
                {
                    /* decimalMinuteInput.interactable = false;
                     currentStep = 5;*/
                    ShowSymbol(decimalMinuteInput, true);

                    Next();
                }
                else
                {
                    ShowSymbol(decimalMinuteInput, false);
                }

                break;

            case 5:
                if (TryFloat(secondInput.text, out float s) &&
                    Mathf.Abs(s - q.answerSecond) <= secondsTolerance)
                {
                    ShowSymbol(secondInput, true);
                    secondInput.interactable = false;
                    timerRunning = false;
                    ShowResult(q);
                }
                else
                {
                    ShowSymbol(secondInput, false);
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
    void ShowResult(DegreeToDMSQuestion q)
    {
        foreach (var f in order)
            f.interactable = false;

        resultText.text =
            $"{q.answerDegree + q.decimalDegreeInput:F2}° = " +
            $"{q.answerDegree}° {q.answerMinute}’ {Mathf.RoundToInt(q.answerSecond)}”";

        resultPanel.SetActive(true);
        ansNextButton_02.SetActive(false);
        StartCoroutine(ResultScreenn());
    }

    IEnumerator ResultScreenn()
    {
        yield return new WaitForSeconds(0.5f);
        resultUI.SetActive(true);

    }
    public void OnResultClose()
    {
        resultPanel.SetActive(false);
        StartCoroutine(NextQuestion());
    }

    public void OnInputSelected()
    {
        if (keyBoardManager != null)
            keyBoardManager.ShowKeyboard();
    }

    void MoveNext()
    {
        order[currentStep].interactable = false;
        currentStep++;

        if (currentStep < order.Length)
        {
            order[currentStep].interactable = true;
            Focus(order[currentStep]);
        }
        
    }

    IEnumerator NextQuestion()
    {
        yield return new WaitForSeconds(0.4f);
        keyBoardManager.OnCloseButtonClick();
        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Length)
        {
            LoadQuestion();
        }
        else
        {
            Debug.Log("✅ DEGREE → DMS COMPLETED");
        }
    }

    void ClearInputs()
    {
        decimalDegreeInput.text = "";
        degreeInput.text = "";
        decimalMinuteInput.text = "";
        minuteInput.text = "";
        secondInput.text = "";
    }

    void Focus(TMP_InputField f)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(f.gameObject);
        f.ActivateInputField();
        f.caretPosition = f.text.Length;
        if (keyBoardManager != null)
            keyBoardManager.ShowKeyboard();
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

    public void OnCalculatorCloseButtonClick()
    {
        calculatorPanel.SetActive(false);
    }

    public void OnInformationButtonClick()
    {
        infoPanel.SetActive(true);
        mainMenu.SetActive(false);
    }

    public void OnInformationCloseButtonClick()
    {
        infoPanel.SetActive(false);
        mainMenu.SetActive(true);
    }
    public void HomeButtonClick()
    {
        SceneManager.LoadScene("SelectionPage");
    }
    void ShowSymbol(TMP_InputField field, bool isCorrect)
    {
        GameObject prefab = isCorrect ? correctSymbolPrefab : wrongSymbolPrefab;

        GameObject symbol = Instantiate(prefab, field.transform);

        symbol.transform.localPosition = new Vector3(128f, -14f, 0f);
        symbol.transform.localRotation = Quaternion.identity;
        symbol.transform.localScale = Vector3.one;

        symbol.SetActive(true);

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
