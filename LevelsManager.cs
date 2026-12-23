using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(20)]
public class LevelsManager : MonoBehaviour
{
    private List<Level> m_Levels = new List<Level>();
    private Transform player;
    [SerializeField] private Transform end;
    [SerializeField] private Transform tilesParents; // parent of the ui // Inventory
    [SerializeField] private Transform rotatorsParent; // parent of the ui // Inventory
    private Camera mainCam;
    [SerializeField] private string rotatorTag = "Rotator";
    public int currentLevel = 0;
    
    // Camera lerp
    [SerializeField] private float camLerpDuration;
    private bool shouldLerp;
    // babies fox
    [SerializeField] private GameObject foxBabyPrefab;

    //SFX
    private bool shouldSFX = true;
    [SerializeField] private GameObject wooshPlayer;
    [SerializeField] private GameObject clickPlayer;
    private Transform SFXParent;
    [SerializeField] private GameObject m_music;
    [SerializeField] private GameObject m_endMusic;

    private void Start()
    {
        SFXParent = GameObject.FindGameObjectWithTag("SFX").GetComponent<Transform>();
        mainCam = Camera.main;
        player = FindAnyObjectByType<PlayerController>().transform;
        int i = 0;
        // adding each level to the m_Levels list
        foreach(Transform child in transform)
        {
            i++;
            Level level = child.gameObject.GetComponent<Level>();
            level.id = i;
            m_Levels.Add(level);
        }
        mainCam.transform.position = new Vector3(m_Levels[currentLevel].cameraPos.position.x, m_Levels[currentLevel].cameraPos.position.y, mainCam.transform.position.z);
    }

    private void Update() // Used to lerp camera on LevelLoad !
    {
        if (shouldLerp)
        {   
            if(shouldSFX)
            {
                Instantiate(wooshPlayer, SFXParent);
                shouldSFX = false;
            }
            mainCam.transform.position = Vector3.Lerp(mainCam.transform.position,
            new Vector3(m_Levels[currentLevel].cameraPos.position.x, m_Levels[currentLevel].cameraPos.position.y, mainCam.transform.position.z), camLerpDuration * Time.deltaTime);
            if(mainCam.transform.position.x == m_Levels[currentLevel].cameraPos.position.x && mainCam.transform.position.y == m_Levels[currentLevel].cameraPos.position.y)
            {
                shouldLerp = false;
            }
        }
    }
    public void LoadLevel(int index)
    {
        GameObject[] rotators = GameObject.FindGameObjectsWithTag(rotatorTag);
        foreach(GameObject rotator in rotators)
        {
            Destroy(rotator);
        }
        foreach (Transform child in tilesParents)
        {
            Destroy(child.gameObject);
        }
        // Return if there is no more levels
        if(currentLevel == m_Levels.Count - 1)
        {
            PlayEndMusic();
        }
        foreach(GameObject obj in m_Levels[index].tiles)
        {
            Debug.Log("instantiate : " +  obj.name);
            Instantiate(obj, tilesParents);
        }
        // Changing the positions of the elements 
        PlayerController pc = player.gameObject.GetComponent<PlayerController>();
        pc.Stop();
        player.position = m_Levels[index].playerPos.position;
        player.rotation = m_Levels[index].playerPos.rotation;
        pc.CheckOrientation();
        foreach (GameObject baby in pc.DefiniteBabies)
        {
            baby.GetComponent<BabyFox>().history = new();
            baby.transform.position = m_Levels[index].playerPos.position;
        }
        end.position = m_Levels[index].endPos.position;


        // Change to lerp camera !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        shouldLerp = true;
        shouldSFX = true;
        // Old tp to new position
        // mainCam.transform.position = new Vector3(m_Levels[index].cameraPos.position.x, m_Levels[index].cameraPos.position.y, mainCam.transform.position.z);



        // instantiating baby foxes
        foreach (Transform foxPos in m_Levels[index].babiesPos)
        {
            GameObject foxy = Instantiate(foxBabyPrefab, m_Levels[index].babiesParent);
            foxy.transform.position = foxPos.position;
        }
    }

    public void Reset()
    {
        Instantiate(clickPlayer, SFXParent);
        PlayerController pc = player.gameObject.GetComponent<PlayerController>();
        foreach(GameObject blinker in GameObject.FindGameObjectsWithTag("Blinker"))
        {
            blinker.GetComponent<RotatorX>().ResetRotation();
        }
        foreach(GameObject baby in pc.babies)
        {
            Destroy(baby);
        }
        for(int i=0; i< m_Levels[currentLevel].babiesParent.childCount; i++)
        {
            GameObject child = m_Levels[currentLevel].babiesParent.GetChild(i).gameObject;
            if (child.CompareTag("Fox"))
            {
                Destroy(child);
            }
        }
        pc.rotations = 0;
        pc.babies.Clear();
        player.rotation = m_Levels[currentLevel].playerPos.rotation;
        pc.Stop();
        Debug.Log(player.rotation.eulerAngles.z);
        pc.isDead = false;
        LoadLevel(currentLevel);
    }

    public void PlayEndMusic()
    {
        Instantiate(m_endMusic);
        Destroy(m_music);
    }
}
