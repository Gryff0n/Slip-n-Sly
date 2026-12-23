using UnityEngine;

public class AnimationHandler : MonoBehaviour
{
    [SerializeField] private Animator m_animPlayer_Animator;
    private PlayerController m_PlayerController;

    private void Start()
    {
        m_PlayerController = FindAnyObjectByType<PlayerController>();
        m_animPlayer_Animator.SetBool("StartEnd", false);
    }

    public void StartSpinning()
    {
        m_animPlayer_Animator.SetBool("isSliding", true);
    }

    public void StopSpinning()
    {
        m_animPlayer_Animator.SetBool("isSliding", false);
    }

    public void LookLeft()
    {
        m_animPlayer_Animator.SetTrigger("lookLeft");
    }

    public void LookRight()
    {
        m_animPlayer_Animator.SetTrigger("lookRight");
    }

    public void LookUp()
    {
        m_animPlayer_Animator.SetTrigger("lookUp");
    }

    public void LookDown()
    {
        m_animPlayer_Animator.SetTrigger("lookDown");
    }

    public void BabiesSpin(Animator targetAnimator)
    {
        targetAnimator.SetBool("isSpinning", true);
    }
    public void BabiesStopSpin(Animator targetAnimator)
    {
        targetAnimator.SetBool("isSpinning", false);
    }
    public void BabiesIdle(Animator targetAnimator)
    {
        targetAnimator.SetTrigger("idle");
    }

    public void PlayerSpawn()
    {
        m_animPlayer_Animator.SetTrigger("Start");
    }

    public void StartEnd()
    {
        m_animPlayer_Animator.SetBool("StartEnd", true);
    }

    public void FallHole()
    {
        m_animPlayer_Animator.SetTrigger("FallHole");
    }
}
