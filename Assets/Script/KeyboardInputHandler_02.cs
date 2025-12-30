using TMPro;

using UnityEngine;

public class KeyboardInputHandler_02 : MonoBehaviour
{
    [Header("Input Fields")]
    public TMP_InputField degreeField;
    public TMP_InputField minuteField;
    public TMP_InputField secondField;
    public TMP_InputField decimalField;
    public TMP_InputField minuteToDegreeField;
    public TMP_InputField secondToMinuteField;
    public TMP_InputField secondToDegreeField;
    
    private TMP_InputField currentField;

    void Start()
    {
        SetNumeric(degreeField);
        SetNumeric(minuteField);
        SetNumeric(secondField);
        SetNumeric(decimalField);
        SetNumeric(minuteToDegreeField);
        SetNumeric(secondToMinuteField);
        SetNumeric(secondToDegreeField);
       
    }

    void SetNumeric(TMP_InputField field)
    {
        if (field == null) return;

        field.contentType = TMP_InputField.ContentType.DecimalNumber;
        field.characterValidation = TMP_InputField.CharacterValidation.Decimal;
        field.lineType = TMP_InputField.LineType.SingleLine;
        field.richText = false;
    }

    public void SetCurrentField(TMP_InputField field)
    {
        currentField = field;
    }

    public void PressKey(string key)
    {
        if (currentField == null) return;

        if (!IsAllowed(key)) return;

        if (key == "." && currentField.text.Contains(".")) return;

        currentField.text += key;
        currentField.caretPosition = currentField.text.Length;
    }

    bool IsAllowed(string key)
    {
        if (key.Length == 1 && char.IsDigit(key[0]))
            return true;

        if (key == ".")
            return true;

        return false;
    }

    public void Backspace()
    {
        if (currentField == null || currentField.text.Length == 0) return;

        currentField.text =
            currentField.text.Substring(0, currentField.text.Length - 1);
    }

    public void Clear()
    {
        if (currentField != null)
            currentField.text = "";
    }
}
