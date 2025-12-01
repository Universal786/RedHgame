using UnityEngine;
public class Scorechecker : MonoBehaviour
{
    private SpriteRenderer sr;
    public static int score = 0;
    public static int highscore = 0;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.color = new Color(1f, 1f, 1f, 0f);
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            score++;
            //Debug.Log(score);
        }
    }
}