using TMPro;
using UnityEngine;

public class Level2Countdown : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text statusText;
    public GameObject playerCar;
    public float timeLimit = 300f;

    private float timeLeft;
    private bool finished;

    void Start()
    {
        timeLeft = timeLimit;
        UpdateTimerText();
    }

    void Update()
    {
        if (finished) return;

        if (statusText != null &&
            (statusText.text.Contains("LEVEL COMPLETE") ||
             statusText.text.Contains("GAME OVER")))
        {
            finished = true;
            return;
        }

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            finished = true;
            UpdateTimerText();

            if (statusText != null)
                statusText.text = "TIME UP!";

            if (playerCar != null)
            {
                CarController controller =
                    playerCar.GetComponent<CarController>();

                if (controller != null)
                    controller.enabled = false;
            }

            return;
        }

        UpdateTimerText();
    }

    void UpdateTimerText()
    {
        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        timerText.text = $"TIME: {minutes:00}:{seconds:00}";
    }
}