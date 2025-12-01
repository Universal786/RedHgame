using UnityEngine;
class Pausemanager : MonoBehaviour
{
    public static bool pausecheck = true;
    void Pause()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pausecheck = true;
        }
    }
    void Resume()
    {
        if(pausecheck == true && Input.GetKeyDown(KeyCode.P))
        {
            pausecheck = false;
        }
        if(pausecheck == true && Input.GetKeyDown(KeyCode.R))
        {
            Levelreset.Restartlevel();
        }
        if(pausecheck == true && Input.GetKeyDown(KeyCode.X))
        {
            Application.Quit();
        }
    }
    void Update()
    {
        Pause();
        Resume();
    }
}