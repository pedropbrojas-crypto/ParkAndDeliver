using UnityEngine;
using TMPro;

public class PackageCollector : MonoBehaviour
{
    public TMP_Text packagesText;
    public int totalPackages = 3;

    private int packagesCollected = 0;

    public bool HasAllPackages
    {
        get { return packagesCollected >= totalPackages; }
    }

    void Start()
    {
        UpdateText();
    }

    public void CollectPackage()
    {
        if (packagesCollected >= totalPackages)
            return;

        packagesCollected++;
        UpdateText();
    }

    void UpdateText()
    {
        if (packagesText != null)
            packagesText.text = "PACKAGES: " + packagesCollected + "/" + totalPackages;
    }
}