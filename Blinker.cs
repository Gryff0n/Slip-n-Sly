using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightBlinker : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float maxintensity = 2f;
    private Light2D light2D;

    private void Start()
    {
        light2D = GetComponent<Light2D>();
    }

    private void Update()
    {
        light2D.intensity = Mathf.PingPong(Time.time * speed, maxintensity);
    }
}