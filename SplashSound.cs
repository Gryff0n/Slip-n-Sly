using UnityEngine;

public class SplashSound : MonoBehaviour
{
    [SerializeField] private GameObject splashSound;
    private Transform SFXParent;
    private void Start()
    {
        SFXParent = GameObject.FindGameObjectWithTag("SFX").transform;
    }

    public void SpawnSplashSound()
    {
        Instantiate(splashSound, SFXParent);
    }
}
