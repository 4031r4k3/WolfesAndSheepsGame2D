using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool GameIsOn = true;
    public void Pause()
    {
        GameIsOn = false;
        Time.timeScale = 0f;
    }
    public void Play()
    {
        GameIsOn = true;
        Time.timeScale = 2f;
    }
}
