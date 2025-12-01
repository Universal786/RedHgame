using UnityEngine;
using TMPro;

class Dashtimer : MonoBehaviour
{
    public TextMeshProUGUI dtimertext;
    public move player;
    void Tickdowntimer()
    {
        dtimertext.text = "Dash Cooldown: " + player.dashcooldown.ToString("F1");
    }
    void FixedUpdate()
    {
        if (player.alivecheck == true && Pausemanager.pausecheck == false)
        {
            Tickdowntimer();
        }
        else if (player.alivecheck == false && Pausemanager.pausecheck == false)
        {
            dtimertext.text = "GAME OVER\n (Press R to reset)";
            dtimertext.fontStyle = FontStyles.Italic;
        }
        else
        {
           Tickdowntimer(); 
        }
    }
}