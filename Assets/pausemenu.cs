using UnityEngine;
using TMPro;
using System;

class Pausemenu : MonoBehaviour
{
    public TextMeshProUGUI pausetext;
    void Pausescreen()
    {
        if (Pausemanager.pausecheck == false)
        {
           pausetext.alpha = 0f;
        }
        else
        {
            pausetext.text = "MAIN MENU\n\n Resume(P)\n Reset(R)\n Exit(X)";
            pausetext.alpha = 1f;
        }
    }
    void Update()
    {
        Pausescreen();
    }
}