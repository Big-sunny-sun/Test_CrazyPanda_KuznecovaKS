using UnityEngine;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    [Header("Настройки таймера")]
    [Tooltip("Начальное значение таймера в днях")]
    [Min(0)] public int startDays;

    [Tooltip("Начальное значение таймера в часах")]
    [Range(0, 23)] public int startHours;

    [Tooltip("Начальное значение таймера в минутах")]
    [Range(0, 59)] public int startMinutes;

    [Tooltip("Начальное значение таймера в секундах")]
    [Range(0, 59)] public int startSeconds;

    [Header("Ссылка на TMP текст")]
    public TextMeshProUGUI timerText;

    private double _remainingSeconds;

    void Start()
    {
        _remainingSeconds =
            (startDays * 86400) +
            (startHours * 3600) +
            (startMinutes * 60) +
            startSeconds;

        UpdateTimerDisplay();
    }

    void Update()
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds -= Time.deltaTime;

            if (_remainingSeconds < 0)
                _remainingSeconds = 0;

            UpdateTimerDisplay();
        }
    }

    void UpdateTimerDisplay()
    {
        int totalSeconds = Mathf.FloorToInt((float)_remainingSeconds);

        int days = totalSeconds / 86400;
        int hours = (totalSeconds % 86400) / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        if (days > 0)
        {
            timerText.text = $"{days}д. {hours}ч.";
        }
        else if (hours > 0)
        {
            timerText.text = $"{hours}ч. {minutes}мин.";
        }
        else if (minutes > 0)
        {
            timerText.text = $"{minutes}мин. {seconds}с.";
        }
        else
        {
            timerText.text = $"{seconds}с.";
        }
    }
}