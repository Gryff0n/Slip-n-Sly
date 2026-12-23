using UnityEngine;
public class RotatorX : MonoBehaviour
{
    private Transform player;
    private bool triggered = false;
    private float rotation;

    private void Start()
    {
        rotation = transform.rotation.eulerAngles.z;
        player = FindAnyObjectByType<PlayerController>().transform;
    }
    private void Update()
    {
        Vector2 diff = transform.position - player.position;
        if (Mathf.Abs(diff.x) < 0.1f && Mathf.Abs(diff.y) < 0.1f)
        {
            if (!triggered)
            {
                triggered = true;
                PlayerController playerController = player.GetComponent<PlayerController>();
                player.rotation = transform.rotation;
                player.transform.position = transform.position;
                playerController.ChangeOrientation();
            }
        }
        else
        {
            if (triggered)
            {
                transform.rotation *= Quaternion.Euler(0, 0, -90f);
                triggered = false;
            }
        }
    }

    public void ResetRotation()
    {
        transform.rotation= Quaternion.Euler(0,0,rotation);
    }
}