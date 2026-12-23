using System.Collections;
using UnityEngine;

public class MenuHandler : MonoBehaviour
{
    [SerializeField] private GameObject gameUICanvas;
    [SerializeField] private GameObject menuCanvas;
    private LevelsManager levelManager;
    private AnimationHandler animationHandler;
    [SerializeField] private Animator playButtonAnimator;
    [SerializeField] private Animator titleAnimator;
    [Header("Durations values")]
    [SerializeField] private float moveTitleWaitTime;
    private void Start()
    {
        levelManager = FindAnyObjectByType<LevelsManager>();
        animationHandler = FindAnyObjectByType<AnimationHandler>();
        gameUICanvas.SetActive(false);
        menuCanvas.SetActive(true);
    }

    public void PlayButton()
    {
        Debug.Log("play button pressed");
        StartCoroutine(PlayButton_CR());
    }

    private IEnumerator PlayButton_CR()
    {
        playButtonAnimator.SetTrigger("Pressed");
        yield return new WaitForSeconds(moveTitleWaitTime);
        titleAnimator.SetTrigger("MoveTitle");
        animationHandler.PlayerSpawn();
        yield return new WaitForSeconds(2.5f);
        menuCanvas.SetActive(false);
        gameUICanvas.SetActive(true);
        levelManager.LoadLevel(levelManager.currentLevel);
    }
}
