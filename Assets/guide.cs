using UnityEngine;
using TMPro;
using System;
class Guide : MonoBehaviour
{
    public TextMeshProUGUI guidance;
    void ShowGuide()
    {
        guidance.text = "<size=150%>Controls Guide:</size>\n\n W / ↑- Jump\n A / ← - Rotate left\n D / → - Rotate Right\n S / ↓ - Dash\n Escape - Open menu";
        if(Pausemanager.pausecheck == false)
        {
            guidance.alpha = 0f;
        }
        else
        {
            guidance.alpha = 1f;
        }
    }
    void Update()
    {
        ShowGuide();
    }
}