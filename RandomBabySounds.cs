using UnityEngine;

public class RandomBabySounds : MonoBehaviour
{

    [SerializeField] private AudioClip[] babyChirps;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        gameObject.GetComponent<AudioSource>().clip = babyChirps[Random.Range(0, babyChirps.Length-1)];
        gameObject.GetComponent<AudioSource>().Play();
    }

}
