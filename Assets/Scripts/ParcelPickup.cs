using UnityEngine;

public class ParcelPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PackageCollector collector = other.GetComponent<PackageCollector>();

        if (collector == null)
            return;

        GameSounds sounds = collector.GetComponent<GameSounds>();
        if (sounds != null)
            sounds.PlayPackagePickup();

        collector.CollectPackage();
        Destroy(gameObject);
    }
}
