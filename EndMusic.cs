using UnityEngine;

public class EndMusic : MonoBehaviour
{
    [SerializeField] private GameObject m_music;
    [SerializeField] private GameObject m_endMusic;

    public void PlayEndMusic()
    {
        Instantiate(m_endMusic);
        Destroy(m_music);
    }
}
