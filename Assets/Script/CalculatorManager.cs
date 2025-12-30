using UnityEngine;
using TMPro;

public class CalculatorManager : MonoBehaviour
{
    public TextMeshProUGUI display;
    public TextMeshProUGUI expressionDisplay;
    private string currentInput = "0";
    private float storedValue = 0f;
    private string currentOperation = "";
    private bool waitingForNewInput = false;

    private void Start()
    {
        if (display == null)
        {
            return;
        }

        UpdateDisplay("0");
        UpdateExpression("");
    }


    public void OnNumberClick(string num)
    {
        if (waitingForNewInput)
        {
            currentInput = "";
            waitingForNewInput = false;
        }

        if (currentInput == "0")
            currentInput = num;
        else
            currentInput += num;

        UpdateDisplay(currentInput);
    }


    public void OnDecimalPoint()
    {
        if (waitingForNewInput)
        {
            currentInput = "0";
            waitingForNewInput = false;
        }

        if (!currentInput.Contains("."))
            currentInput += ".";

        UpdateDisplay(currentInput);
    }


    public void OnOperationClick(string op)
    {
        float inputNumber = float.Parse(currentInput);

        if (currentOperation != "")
            storedValue = Calculate(storedValue, inputNumber, currentOperation);
        else
            storedValue = inputNumber;

        currentOperation = op;
        waitingForNewInput = true;

        UpdateDisplay(storedValue.ToString());
        UpdateExpression(storedValue + " " + currentOperation);
    }


    public void OnEquals()
    {
        float inputNumber = float.Parse(currentInput);

        float result = Calculate(storedValue, inputNumber, currentOperation);
        UpdateExpression(storedValue + " " + currentOperation + " " + inputNumber + " =");
        storedValue = result;
        currentInput = result.ToString();
        currentOperation = "";
        waitingForNewInput = true;

        UpdateDisplay(result.ToString());
    }


    private float Calculate(float a, float b, string op)
    {
        switch (op)
        {
            case "+": return a + b;
            case "-": return a - b;
            case "x": return a * b;
            case "/": return (b == 0) ? 0 : a / b;
            case "%": return a * (b / 100f);
        }
        return b;
    }

    public void OnClear()
    {
        currentInput = "0";
        UpdateDisplay("0");
    }

    public void OnAllClear()
    {
        currentInput = "0";
        storedValue = 0;
        currentOperation = "";
        waitingForNewInput = false;
        UpdateDisplay("0");
        UpdateExpression("");
    }


    private void UpdateDisplay(string txt)
    {
        display.text = txt;
    }
     
    private void UpdateExpression(string txt)
    {
        if (expressionDisplay != null)
            expressionDisplay.text = txt;
    }
}
