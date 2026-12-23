using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(15)]
public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    private DropSnapping dropSnapping;
    
    
    [Header("Parameters")]
    [SerializeField] private float lerpDuration = 5f;
    private float startTime = 0f;

    [HideInInspector] public Transform parentAfterDrag;
    private PlayerController playerController;
    private Vector3 basePos;
    private bool shouldLerp = false;
    [HideInInspector] public bool canDrag = true;
    public Quaternion desiredRotation;
    private GameObject dragVisual;
    private Grid grid;
    [SerializeField] private Tilemap placableTilemap;
    private Vector3 lerpStartPos;

    //SFX
    private Transform SFXParent;
    [SerializeField] private GameObject pickUpPlayer;
    [SerializeField] private GameObject putDownPlayer;

    private void Start()
    {
        SFXParent = GameObject.FindGameObjectWithTag("SFX").GetComponent<Transform>();
        playerController = FindAnyObjectByType<PlayerController>();
        playerController.draggables.Add(this);
        grid = FindAnyObjectByType<Grid>();
        placableTilemap = GameObject.FindGameObjectWithTag("Placable").GetComponent<Tilemap>();
        dropSnapping = FindAnyObjectByType<DropSnapping>();
        dragVisual = gameObject;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!shouldLerp && canDrag)
        {
            Instantiate(pickUpPlayer, SFXParent);
            dropSnapping.currentDraggedItem = gameObject;
            basePos = transform.position;
            parentAfterDrag = transform.parent;

            // Créer une copie visuelle qu'on va dragger
            dragVisual = Instantiate(gameObject, transform.root);
            dragVisual.GetComponent<Draggable>().enabled = false; // Éviter la récursion
            dragVisual.transform.position = transform.position;

            // Rendre l'original invisible mais il reste dans le layout
            GetComponent<CanvasGroup>().alpha = 0.5f;
            GetComponent<CanvasGroup>().blocksRaycasts = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!shouldLerp && canDrag)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
            mouseWorldPos.z = 0f;

            Vector3Int mouseCell = grid.WorldToCell(mouseWorldPos);

            if (placableTilemap.HasTile(mouseCell))
            {
                // Snap au centre de la case
                dragVisual.transform.position = placableTilemap.GetCellCenterWorld(mouseCell);
            }
            else
            {
                // Suivre la souris en coordonnées monde
                dragVisual.transform.position = mouseWorldPos;
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!shouldLerp && canDrag)
        {
            if (!dropSnapping.CheckPlacement())
            {
                shouldLerp = true;
                startTime = Time.time;
                lerpStartPos = dragVisual.transform.position;
            }
            else
            {
                //on detruit l'original dans le layout
                Destroy(dragVisual);
                Destroy(gameObject);
                Instantiate(putDownPlayer, SFXParent);
            }
        }
    }

    private void Update()
    {
        if(shouldLerp)
        {
            float t = (Time.time - startTime) / lerpDuration;
            dragVisual.transform.position = Vector3.Lerp(lerpStartPos, basePos, t);
            if (t >= 1f)
            {
                    //on remet l'original visible
                    Destroy(dragVisual);
                    GetComponent<CanvasGroup>().alpha = 1f;
                    GetComponent<CanvasGroup>().blocksRaycasts = true;
                    dropSnapping.currentDraggedItem = null;
                    shouldLerp = false;
                    Instantiate(putDownPlayer, SFXParent);
            }
        }
    }
}
