using UnityEngine;
using TMPro;

public class DeliveryBay : MonoBehaviour
{
    public TMP_Text statusText;
    private bool levelCompleted;

    void OnTriggerEnter2D(Collider2D other)
    {
        PackageCollector collector = other.GetComponent<PackageCollector>();

        if (collector == null)
            return;

        if (collector.HasAllPackages)
        {
            if (statusText != null)
                statusText.text = "LEVEL COMPLETE!";

            if (!levelCompleted)
            {
                levelCompleted = true;
                GameSounds sounds = collector.GetComponent<GameSounds>();
                if (sounds != null)
                    sounds.PlayLevelComplete();
            }
        }
        else
        {
            if (statusText != null)
                statusText.text = "COLLECT ALL PACKAGES FIRST!";
        }
    }
}
