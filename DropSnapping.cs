using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class DropSnapping : MonoBehaviour
{
    [HideInInspector] public GameObject currentDraggedItem;
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap placableTilemap;
    [SerializeField] private Tilemap walls;
    [SerializeField] private Tilemap holes;


    [SerializeField] private GameObject rotatorPrefab;
    [SerializeField] private GameObject rotatorParent;

    public bool CheckPlacement()
    {
        // reading mouse position, then the world position of that value
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);

        // convert the world position of the mouse into a cell position for the grid
        Vector3Int mouseCell = grid.WorldToCell(mouseWorldPos);

        // Check if any rotator is already at the position of the mouse.
        if (!CheckForRotators(mouseCell))
        {
            // can't place a rotator here, there is already one.
            return false;
        }


        // checking if the cell position is over a tile in the placable tilemap
        // then, checking if the cell position is NOT over a tile in the wall tilemap
        if (placableTilemap.HasTile(mouseCell) && !walls.HasTile(mouseCell) && !holes.HasTile(mouseCell))
        {
            // Getting cell world position
            Vector3 worldPos = grid.GetCellCenterWorld(mouseCell);

            // spawning the rotator prefab at the cell position
            GameObject instance = Instantiate(rotatorPrefab, new Vector3(worldPos.x, worldPos.y, 0f), currentDraggedItem.GetComponent<Draggable>().desiredRotation);
            instance.transform.SetParent(rotatorParent.transform);

            // destroy the ui element that was being dragged.
            Destroy(currentDraggedItem);
            return true;
        }
        else
        {
            // not over a tile, reset the ui position.
            return false;
        }
    }

    private bool CheckForRotators(Vector3Int mouseCell) // returns false if the mouseposition is over a rotator.
    {
        Vector3 worldPos = grid.GetCellCenterWorld(mouseCell);
        foreach (Transform t in rotatorParent.transform)
        {
            if(worldPos == t.position)
            {
                return false;
            }
        }
        return true;
    }
}
