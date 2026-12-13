using UnityEngine;
using TMPro;

public class CarHealth : MonoBehaviour
{
    public int maxCondition = 3;
    public TMP_Text conditionText;
    public TMP_Text statusText;

    private int currentCondition;
    private bool gameOver = false;

    void Start()
    {
        currentCondition = maxCondition;
        UpdateConditionText();

        if (statusText != null)
            statusText.text = "";
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Choques normales, por ejemplo contra conos o aceras.
        TakeDamage(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Solo los triggers cuyo objeto tenga "oil" en el nombre
        // hacen daño. Así los paquetes no quitan vida.
        if (other.gameObject.name.ToLower().Contains("oil"))
            TakeDamage(true);
    }

    void TakeDamage(bool isOil)
    {
        if (gameOver)
            return;

        GameSounds sounds = GetComponent<GameSounds>();
        if (sounds != null)
        {
            if (isOil)
                sounds.PlayOilSkid();
            else
                sounds.PlayCrash();
        }

        currentCondition = Mathf.Max(0, currentCondition - 1);
        UpdateConditionText();

        if (currentCondition <= 0)
        {
            gameOver = true;

            if (statusText != null)
                statusText.text = "GAME OVER!";

            if (sounds != null)
                sounds.PlayGameOver();

            CarController controller = GetComponent<CarController>();
            if (controller != null)
                controller.enabled = false;
        }
    }

    void UpdateConditionText()
    {
        if (conditionText != null)
            conditionText.text = "CAR CONDITION: " + currentCondition + "/" + maxCondition;
    }
}
