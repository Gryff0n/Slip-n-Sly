using System.Collections;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(14)]
public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    [Header("Parameters")]
    [SerializeField] private float moveSpeed;
    public bool canMove = true;
    public bool isMoving = false;
    [Header("References")]
    [SerializeField] private LevelsManager levelManager;
    private AnimationHandler animHandler;
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap holeTilemap;
    public bool isDead = false;
    public List<GameObject> babies;
    public List<GameObject> DefiniteBabies;
    public List<Draggable> draggables = new List<Draggable>();
    [SerializeField] private GameObject slidePlayer;
    [SerializeField] private GameObject bouncePlayer;
    private GameObject slideInstance;
    private Transform SFXParent;
    [SerializeField] private GameObject clickPlayer;
    [SerializeField] private GameObject victoryPlayer;
    [SerializeField] private AudioSource xyloPlayer;
    public int rotations=0;
    private float basePitch= 1;
    [SerializeField] private float pitchStep= 0.2f;

    private void Start()
    {
        levelManager = FindAnyObjectByType<LevelsManager>();
        animHandler = FindAnyObjectByType<AnimationHandler>();
        rb = GetComponent<Rigidbody2D>();
        SFXParent = GameObject.FindGameObjectWithTag("SFX").GetComponent<Transform>();
    }

    public void MoveForward()
    {
        Instantiate(clickPlayer, SFXParent);
        if (canMove && !isMoving)
        {
            foreach(Draggable drag in draggables)
            {
                drag.canDrag = false;
            }
            slideInstance = Instantiate(slidePlayer, SFXParent);
            isMoving = true;
            rb.linearVelocity = new Vector2(transform.right.x * moveSpeed, transform.right.y * moveSpeed);
            animHandler.StartSpinning();
        }
    }

    public void ChangeOrientation() // Used to change the moving orientation after taking a rotator.
    {
        xyloPlayer.pitch = basePitch + pitchStep * rotations;
        Instantiate(xyloPlayer, SFXParent);
        rotations++;
        isMoving = true;
        rb.linearVelocity = new Vector2(transform.right.x * moveSpeed, transform.right.y * moveSpeed);
    }

    public void Stop()
    {
        foreach (Draggable drag in draggables)
        {
            drag.canDrag = true;
        }
        Destroy(slideInstance);
        isMoving = false;
        rb.linearVelocity = Vector2.zero;
        animHandler.StopSpinning();
    }

    public void CheckOrientation()
    {
        if(transform.rotation.eulerAngles.z == 270 || transform.rotation.eulerAngles.z == -90)
        {
            animHandler.LookDown();
        }
        else if(transform.rotation.eulerAngles.z == 90 || transform.rotation.eulerAngles.z == -270)
        {
            animHandler.LookUp();
        }
        else if (transform.rotation.eulerAngles.z == 0 || transform.rotation.eulerAngles.z == -360)
        {
            animHandler.LookRight();
        }
        else if (transform.rotation.eulerAngles.z == 180 || transform.rotation.eulerAngles.z == -180)
        {
            animHandler.LookLeft();
        }
        else
        {
            Debug.Log("Can't figure out which direction to face, look right by default");
            animHandler.LookRight();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "End")
        {
            Stop();
            rotations = 0;
            Instantiate(victoryPlayer, SFXParent);
            levelManager.currentLevel++;
            levelManager.LoadLevel(levelManager.currentLevel);
            foreach(GameObject baby in babies)
            {
                DefiniteBabies.Add(baby);
            }
            babies.Clear();
        }
        else if (collision.gameObject.tag == "Wall")
        {
            {
                Instantiate(bouncePlayer, SFXParent);
                Vector2 vel = rb.linearVelocity;
                float currentAngle = transform.eulerAngles.z;
                if (Mathf.Abs(vel.x) > Mathf.Abs(vel.y))
                {
                    transform.rotation = Quaternion.Euler(0, 0, 180 - currentAngle);
                }
                else
                {
                    transform.rotation = Quaternion.Euler(0, 0, -currentAngle);
                }
                rb.linearVelocity = new Vector2(transform.right.x * moveSpeed, transform.right.y * moveSpeed);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            Stop();
        }
        else if (collision.gameObject.tag == "Hole" && !isDead)
        {
            Vector3Int playerCell = grid.WorldToCell(transform.position);
            Vector3 cellCenter = grid.CellToWorld(playerCell) + grid.cellSize / 2f;
            Vector2 diff = transform.position - cellCenter;

            if (holeTilemap.HasTile(playerCell) && Mathf.Abs(diff.x) < 0.1f && Mathf.Abs(diff.y) < 0.1f)
            {
                isDead = true;
                transform.position = cellCenter;
                Stop();
                StartCoroutine(Dead());
            }
        }
    }

    IEnumerator Dead()
    {
        Debug.Log("Player fell in hole");
        animHandler.FallHole();
        yield return new WaitForSecondsRealtime(2f);
        levelManager.Reset();
    }
}
