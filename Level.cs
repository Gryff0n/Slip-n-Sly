using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[DefaultExecutionOrder(10)]
public class Level : MonoBehaviour
{
    [Header("Level variables")]
    public int id;
    [Tooltip("The tiles available for the selected level")] public List<GameObject> tiles;
    [Header("Transforms")]
    public Transform playerPos;
    public Quaternion playerRot;
    public Transform endPos;
    public Transform cameraPos;
    public List<Transform> babiesPos = new List<Transform>();
    public Transform babiesParent;

    private void Start()
    {
        // checking if any Transform is empty, getting it if so.
        if(playerPos == null)
        {
            playerPos = transform.GetChild(0);
            Debug.LogError("No playerPos in : " + gameObject.name);
        }
        if( endPos == null)
        {
            endPos = transform.GetChild(1);
            Debug.LogError("No endPos in : " + gameObject.name);
        }
        if (cameraPos == null)
        {
            cameraPos = transform.GetChild(2);
            Debug.LogError("No cameraPos in : " + gameObject.name);
        }
        if (babiesParent == null)
        {
            babiesParent = transform.GetChild(3);   
            Debug.LogError("No BabiesParent in : " + gameObject.name);
        }
        foreach (Transform t in babiesParent)
        {
            babiesPos.Add(t);
        }
    }
}
