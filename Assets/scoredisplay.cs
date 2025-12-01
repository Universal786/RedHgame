using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
public class Scoredisplay : MonoBehaviour
{
    public TextMeshProUGUI scrdisplay;
    void Updatescore()
    {
        scrdisplay.text = "Score: " + Scorechecker.score.ToString() + "           High Score: " + Scorechecker.highscore.ToString();
    }
    void FixedUpdate()
    {
        Updatescore();
    }
}