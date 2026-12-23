using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    private Transform player;
    private AnimationHandler animationHandler;

    private bool shouldFollow = false;
    private void Start()
    {
        animationHandler = FindAnyObjectByType<AnimationHandler>();
        player = FindAnyObjectByType<PlayerController>().transform;
    }
    void LateUpdate()
    {
        if (shouldFollow)
        {
            Debug.Log("Should Follow");
            transform.position = player.position;
        }
    }

    public void FallingAnimEnd()
    {
        shouldFollow = true;
        animationHandler.StartEnd();
    }
}
