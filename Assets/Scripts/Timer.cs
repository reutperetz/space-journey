using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    float elapsedTime;

    public float ElapsedTime => elapsedTime;

    void Update()
    {
        elapsedTime += Time.deltaTime;
        timerText.text = FormatTime(elapsedTime);
    }

    public static string FormatTime(float t)
    {
        int minutes = Mathf.FloorToInt(t / 60);
        int seconds = Mathf.FloorToInt(t % 60);
        int millis = Mathf.FloorToInt((t - Mathf.Floor(t)) * 100f);

        return $"{minutes:00}:{seconds:00}.{millis:00}";
    }
}
