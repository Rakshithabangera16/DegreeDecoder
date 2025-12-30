// DegreeConverter.cs
// Utility functions for conversion

using UnityEngine;

public static class DegreeConverter
{
  
    public static (int deg, int min, float sec) DecimalToDMS(float decimalDegrees)
    {
        int sign = decimalDegrees < 0 ? -1 : 1;
        float absVal = Mathf.Abs(decimalDegrees);

        int deg = Mathf.FloorToInt(absVal); 
        float minutesFull = (absVal - deg) * 60f;
        int min = Mathf.FloorToInt(minutesFull);
        float sec = (minutesFull - min) * 60f;

        deg *= sign;
        return (deg, min, sec);
    }

    public static float DMSToDecimal(int degrees, int minutes, float seconds)
    {
        int sign = degrees < 0 ? -1 : 1;
        float absDegrees = Mathf.Abs(degrees);
        float decimalDegree = absDegrees + (minutes / 60f) + (seconds / 3600f);
        return decimalDegree * sign;
    }

    public static string FormatDMS(int d, int m, float s)
    {
        return $"{d}° {m}′ {s:F2}″";
    }
}
