using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

class Levelreset : MonoBehaviour
{
    public move player;
    public static void Restartlevel()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);
        Scorechecker.highscore = Mathf.Max(Scorechecker.score, Scorechecker.highscore);
        Scorechecker.score = 0;
    }
    public void Update()
    {
        if (player.alivecheck == false && Input.GetKeyDown(KeyCode.R))
        {
            Restartlevel();
        }
    }
}