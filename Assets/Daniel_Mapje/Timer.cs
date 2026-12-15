using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [Tooltip("Starting time in minutes")]
    public float startMinutes = 10f;

    [Tooltip("Additional starting time in seconds")]
    public float startSeconds = 0f;

    public TextMeshProUGUI timerText;

    private float remainingTime;
    private bool isFinished;

    private void Start()
    {
        remainingTime = Mathf.Max(0f, (startMinutes * 60f) + startSeconds);
        UpdateTimerDisplay(remainingTime);
    }

    private void Update()
    {
        if (isFinished || timerText == null)
            return;

        if (remainingTime > 0f)
        {
            remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
            UpdateTimerDisplay(remainingTime);
        }

        if (remainingTime <= 0f)
        {
            isFinished = true;
            timerText.text = "00:00";
            OnTimerFinished();
        }
    }

    private void UpdateTimerDisplay(float timeToDisplay)
    {
        // CeilToInt ensures a timer starting at 01:00 shows "01:00" on frame 1 rather than "00:59"
        int totalSeconds = Mathf.CeilToInt(timeToDisplay);
        int displayMinutes = totalSeconds / 60;
        int displaySeconds = totalSeconds % 60;

        timerText.text = $"{displayMinutes:00}:{displaySeconds:00}";
    }

    private void OnTimerFinished()
    {
        // Trigger game-over, round end, or an event here
    }
}