using UnityEngine;

public class Rotator : MonoBehaviour
{
    private Transform player;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerController>().transform;
    }
    private void Update()
    {
        float dot = Quaternion.Dot(player.transform.rotation, transform.rotation);
        if (!(Mathf.Abs(dot) > 0.9999f))
        {
            Vector2 diff = transform.position - player.position;

            if (Mathf.Abs(diff.x) < 0.1f && Mathf.Abs(diff.y) < 0.1f)
            {
                PlayerController playerController = player.GetComponent<PlayerController>();
                player.rotation = transform.rotation;
                player.transform.position = transform.position;
                playerController.ChangeOrientation();
            }
        }
    }
}
