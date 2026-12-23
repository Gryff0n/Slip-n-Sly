using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class BabyFox : MonoBehaviour
{

    [SerializeField] public Transform leader;
    [SerializeField] private float delay = 0.1f;
    [SerializeField] private Transform player;
    private AnimationHandler animHandler;

    public List<(Vector3 pos, Quaternion rot, float time)> history = new();

    //Sfx
    [SerializeField] private GameObject ChirpPlayer;
    private Transform SFXParent;

    private bool isIdle = false;
    private void Start()
    {
        SFXParent = GameObject.FindGameObjectWithTag("SFX").GetComponent<Transform>();
        animHandler = FindAnyObjectByType<AnimationHandler>();
        player = FindAnyObjectByType<PlayerController>().transform;
    }

    private void Update()
    {
        if (leader != null)
        {
            // animate depending on the position, if on the player -> idle, else -> spin
            if (transform.position == leader.position && !isIdle)
            {
                isIdle = true;
                animHandler.BabiesStopSpin(gameObject.GetComponent<Animator>());
                animHandler.BabiesIdle(gameObject.GetComponent<Animator>());
            }
            else
            {
                isIdle = false;
                animHandler.BabiesSpin(gameObject.GetComponent<Animator>());
            }

            history.Add((leader.position, leader.rotation, Time.time));

            while (history.Count > 0 && history[0].time < Time.time - delay - 0.1f)
                history.RemoveAt(0);

            float targetTime = Time.time - delay;
            // Ne pas bouger tant que l'historique n'est pas assez rempli
            if (history[0].time > targetTime)
                return;
            for (int i = 0; i < history.Count - 1; i++)
            {
                if (history[i].time <= targetTime && history[i + 1].time >= targetTime)
                {
                    float t = Mathf.InverseLerp(history[i].time, history[i + 1].time, targetTime);
                    transform.position = Vector3.Lerp(history[i].pos, history[i + 1].pos, t);
                    break;
                }
            }
        }
        else
        {
            if (!isIdle)
            {
                animHandler.BabiesIdle(gameObject.GetComponent<Animator>());
            }
            Vector2 diff = transform.position - player.position;
            if ((Mathf.Abs(diff.x) < 0.1f && Mathf.Abs(diff.y) < 0.1f) && leader==null)
            {
                Instantiate(ChirpPlayer, SFXParent);
                leader = player;
                player.gameObject.GetComponent<PlayerController>().babies.Add(gameObject);
                delay = 0.2f * (player.gameObject.GetComponent<PlayerController>().babies.Count+ player.gameObject.GetComponent<PlayerController>().DefiniteBabies.Count);
                Debug.Log(delay);
            }
        }
    }
}

