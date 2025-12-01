using NUnit.Framework.Constraints;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
public class Blockspawn : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer[] sr;
    private Rigidbody2D[] rbarr;
    private Scorechecker scr;
    public move player;
    float timer = 0;
    float cooldown = 2;
    public GameObject blockobj;
    public bool blockchecker = false;
    public void Spawnrandom(GameObject blockobj, move player)
    {
        GameObject blocker = Instantiate(blockobj, new Vector3(UnityEngine.Random.Range(player.transform.position.x + 8, player.transform.position.x + 25), 0, 0), Quaternion.Euler(0, 0, 0));
        Rigidbody2D blockrb = blocker.GetComponent<Rigidbody2D>();
        blockrb.linearVelocity = new Vector2(-6, 0);
    }
    void StopBlockOnCollision(GameObject blockobj)
    {
        Rigidbody2D blockrb = blockobj.GetComponent<Rigidbody2D>();
        blockrb.bodyType = RigidbodyType2D.Static;

    }
    void Moveblockagain(GameObject blockobj)
    {
        rbarr = blockobj.GetComponentsInChildren<Rigidbody2D>();
        foreach(Rigidbody2D i in rbarr)
        {
            i.bodyType = RigidbodyType2D.Kinematic;
            i.linearVelocity = new Vector2(-6,0);
        }
        foreach(SpriteRenderer i in sr){
            if(i.CompareTag("Scorec") == false){
                 i.color = new Color(1f,1f,1f,1f);
                }
            }
        
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentsInChildren<SpriteRenderer>();
        rb.gravityScale = 0f;
    }
    void Stopobj()
    {
        Destroy(blockobj);
    }
    void FixedUpdate()
    {

        if (player.alivecheck == true && Pausemanager.pausecheck == false)
        {
            if(blockchecker == true)
            {
                Moveblockagain(blockobj);
                blockchecker = false;
            }
            if (cooldown >= 0)
            {
                cooldown -= 0.02f;
            }
            if (cooldown <= 0)
            {
                this.Spawnrandom(blockobj, player);
                cooldown = 2;
            }
            timer += 0.02f;
            if (timer > 2)
            {
                Invoke("Stopobj", 2f);
                timer = 0;
            }
        }
        else if(player.alivecheck == false && Pausemanager.pausecheck == false)
        {
            StopBlockOnCollision(blockobj);
            CancelInvoke("Stopobj");
        }
        else
        {
            StopBlockOnCollision(blockobj);
            CancelInvoke("Stopobj");
            blockchecker = true;
            foreach(SpriteRenderer i in sr){
                if(i.CompareTag("Scorec") == false){
                 i.color = new Color(1f,1f,1f,0.1f);
                }
            }
        }
    }
}