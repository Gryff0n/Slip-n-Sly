using System.Collections;
using UnityEngine;

public class SelfDestruct : MonoBehaviour
{
    [SerializeField] private float life_duration = 5f;
    private void Start()
    {
        StartCoroutine(Kys());
    }

    IEnumerator Kys()
    {
        yield return new WaitForSeconds(life_duration);
        Destroy(gameObject);
    }
}
